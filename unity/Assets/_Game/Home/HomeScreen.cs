using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Home
{
    /// <summary>The screens of My Base: home, add an update, the answer, and the log.</summary>
    public sealed class HomeScreen : MonoBehaviour
    {
        public enum Page { Home, Add, Answer, Log }
        const int RowsAtOnce = 20;
        const float ConfirmSeconds = 3f;

        [SerializeField] HomeCamera walk;
        [SerializeField] PhotoWall wall;
        [SerializeField] PhotoPicker picker;
        [SerializeField, Tooltip("Home, add, answer, log")] GameObject[] pages;

        [Header("Home")]
        [SerializeField] Button before, after, whatNow, addUpdate, openLog, mission, training;
        [SerializeField] Text placeName, stepWords;
        [SerializeField] GameObject card;
        [SerializeField] Button stepDone;

        [Header("Add")]
        [SerializeField] Text addTitle;
        [SerializeField] Button[] types, feelings, photoSlots;
        [SerializeField] InputField words;
        [SerializeField] Button addPhotos, save, cancel;

        [Header("Answer")]
        [SerializeField] Text speaker, answerWords, nextTitle, nextWords;
        [SerializeField] Button answerDone, answerClose;

        [Header("Log")]
        [SerializeField] RectTransform list;
        [SerializeField] GameObject row;
        [SerializeField] Text empty;
        [SerializeField] Button filter, more, deleteAll, logBack;
        [SerializeField] Color chosenFill = Color.white, normalFill = new Color(1f, 1f, 1f, 0.14f), chosenText = new Color(0.07f, 0.09f, 0.13f);

        public static readonly string[] TypeNames = { "Morning", "Food", "Training", "Study or work", "Kindness", "Win", "Hard day" };
        public static readonly string[] FeelingNames = { "Great", "Good", "Okay", "Tired", "Low" };
        /// <summary>Tests write into their own folder.</summary>
        public static string FolderForTests;

        readonly List<string> photos = new List<string>();
        readonly List<Texture2D> pictures = new List<Texture2D>();
        readonly List<GameObject> rows = new List<GameObject>();
        UpdateType type; Feeling feeling;
        string editing;
        int shownRows = RowsAtOnce, step = -1;
        UpdateType? only;
        Button armed; string armedWords; float armedUntil;

        public PlayerLog Log { get; private set; }
        public Page Current { get; private set; }
        public int Rows => rows.Count;

        void Awake()
        {
            Time.timeScale = 1f;
            Log = new PlayerLog(FolderForTests ?? Path.Combine(Application.persistentDataPath, "mylog"));
            Log.Tidy();
            before.onClick.AddListener(() => Walk(-1));
            after.onClick.AddListener(() => Walk(1));
            whatNow.onClick.AddListener(ShowStep);
            stepDone.onClick.AddListener(() => { Log.Finish(step, DateTime.Now); ShowStep(); });
            addUpdate.onClick.AddListener(() => Compose(null));
            openLog.onClick.AddListener(() => { shownRows = RowsAtOnce; only = null; Show(Page.Log); });
            mission.onClick.AddListener(() => SceneManager.LoadSceneAsync("LastSignal"));
            training.onClick.AddListener(() => SceneManager.LoadSceneAsync("FeelRoom"));
            for (int i = 0; i < types.Length; i++) { var t = (UpdateType)i; types[i].onClick.AddListener(() => { type = t; Mark(); }); }
            for (int i = 0; i < feelings.Length; i++) { var f = (Feeling)i; feelings[i].onClick.AddListener(() => { feeling = f; Mark(); }); }
            for (int i = 0; i < photoSlots.Length; i++) { int n = i; photoSlots[i].onClick.AddListener(() => { photos.RemoveAt(n); Mark(); }); }
            words.characterLimit = PlayerLog.MostWords;
            words.onValueChanged.AddListener(_ => save.interactable = CanSave);
            addPhotos.onClick.AddListener(() => picker.Open(Log.Photos, PlayerLog.MostPhotos - photos.Count, Attach));
            save.onClick.AddListener(Save);
            cancel.onClick.AddListener(() => { Log.Tidy(); Show(editing == null ? Page.Home : Page.Log); });
            answerDone.onClick.AddListener(() => { Log.Finish(step, DateTime.Now); Show(Page.Home); });
            answerClose.onClick.AddListener(() => Show(Page.Home));
            filter.onClick.AddListener(() => { only = only == null ? UpdateType.Morning : only == UpdateType.HardDay ? (UpdateType?)null : only + 1; shownRows = RowsAtOnce; FillLog(); });
            more.onClick.AddListener(() => { shownRows += RowsAtOnce; FillLog(); });
            deleteAll.onClick.AddListener(() => Twice(deleteAll, () => { Log.DeleteAll(); wall.Show(Log); FillLog(); }));
            logBack.onClick.AddListener(() => Show(Page.Home));
            row.SetActive(false);
            card.SetActive(false);
        }

        void Start() { wall.Show(Log); placeName.text = walk.PlaceName; Show(Page.Home); }
        void OnDestroy() => DropPictures();

        void Update()
        {
            if (armed != null && Time.unscaledTime > armedUntil) Disarm();
            if (Current != Page.Home && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Show(Page.Home); // the phone's back button
        }

        void Walk(int by) { walk.Go(walk.Place + by); placeName.text = walk.PlaceName; }

        void Show(Page page)
        {
            Current = page;
            Disarm();
            DropPictures();
            for (int i = 0; i < pages.Length; i++) pages[i].SetActive(i == (int)page);
            if (page == Page.Log) FillLog(); else ClearRows();
        }

        void ShowStep()
        {
            var next = DayPlan.Now(DateTime.Now, i => Log.IsDone(i, DateTime.Now));
            step = next.step;
            card.SetActive(true);
            stepWords.text = next.words;
            stepDone.gameObject.SetActive(step >= 0);
        }

        /// <summary>Null starts a new update.</summary>
        public void Compose(LogUpdate old)
        {
            editing = old?.id;
            addTitle.text = old == null ? "ADD UPDATE" : "CHANGE UPDATE";
            type = old?.type ?? (DateTime.Now.Hour < 11 ? UpdateType.Morning : UpdateType.Food);
            feeling = old?.feeling ?? Feeling.Good;
            photos.Clear();
            if (old != null) photos.AddRange(old.photos);
            words.text = old?.words ?? "";
            Show(Page.Add);
            Mark();
        }

        public void Attach(List<string> names) { photos.AddRange(names.Take(PlayerLog.MostPhotos - photos.Count)); Mark(); }

        bool CanSave => photos.Count > 0 || !string.IsNullOrWhiteSpace(words.text);

        void Mark()
        {
            for (int i = 0; i < types.Length; i++) Paint(types[i], i == (int)type);
            for (int i = 0; i < feelings.Length; i++) Paint(feelings[i], i == (int)feeling);
            DropPictures();
            for (int i = 0; i < photoSlots.Length; i++)
            {
                photoSlots[i].gameObject.SetActive(i < photos.Count);
                if (i < photos.Count) Picture(photoSlots[i].GetComponent<RawImage>(), photos[i]);
            }
            addPhotos.gameObject.SetActive(PhotoPicker.Available && photos.Count < PlayerLog.MostPhotos);
            save.interactable = CanSave;
        }

        void Save()
        {
            if (editing != null)
            {
                Log.Edit(editing, type, feeling, words.text, photos);
                wall.Show(Log);
                Show(Page.Log);
                return;
            }
            Log.Add(type, feeling, words.text, photos, DateTime.Now);
            wall.Show(Log);
            LogReplies.Answer answer = LogReplies.To(type, feeling, words.text, Log, DateTime.Now, n => UnityEngine.Random.Range(0, n));
            step = answer.Step;
            speaker.text = answer.Speaker;
            answerWords.text = answer.Words;
            nextTitle.text = answer.Rest ? "FOR NOW" : "WHAT TO DO NOW";
            nextWords.text = answer.Next;
            card.SetActive(false);
            Show(Page.Answer);
            answerDone.gameObject.SetActive(step >= 0);
        }

        void FillLog()
        {
            ClearRows();
            DropPictures();
            Name(filter, only == null ? "Show: all" : "Show: " + TypeNames[(int)only].ToLowerInvariant());
            List<LogUpdate> all = Log.List(only);
            empty.gameObject.SetActive(all.Count == 0);
            string day = null;
            foreach (LogUpdate update in all.Take(shownRows))
            {
                GameObject item = Instantiate(row, list);
                item.SetActive(true);
                rows.Add(item);
                var words = item.GetComponentsInChildren<Text>(true);
                string date = update.When.ToString("dddd, d MMMM yyyy", CultureInfo.InvariantCulture);
                words[0].text = date; words[0].gameObject.SetActive(date != day); day = date;
                words[1].text = $"{update.When.ToString("HH:mm", CultureInfo.InvariantCulture)}   {TypeNames[(int)update.type]}   {FeelingNames[(int)update.feeling]}";
                words[2].text = update.words; words[2].gameObject.SetActive(update.words.Length > 0);
                RawImage[] frames = item.GetComponentsInChildren<RawImage>(true);
                frames[0].transform.parent.gameObject.SetActive(update.photos.Count > 0);
                for (int i = 0; i < frames.Length; i++)
                {
                    frames[i].gameObject.SetActive(i < update.photos.Count);
                    if (i < update.photos.Count) Picture(frames[i], update.photos[i]);
                }
                Button[] buttons = item.GetComponentsInChildren<Button>(true);
                buttons[0].onClick.AddListener(() => Compose(update));
                buttons[1].onClick.AddListener(() => Twice(buttons[1], () => { Log.Delete(update.id); wall.Show(Log); FillLog(); }));
            }
            more.gameObject.SetActive(all.Count > shownRows);
            more.transform.SetAsLastSibling();
            deleteAll.gameObject.SetActive(Log.Count > 0);
        }

        /// <summary>The first tap asks, the second tap within three seconds does it.</summary>
        void Twice(Button button, Action act)
        {
            if (armed == button) { Disarm(); act(); return; }
            Disarm();
            armed = button;
            armedWords = button.GetComponentInChildren<Text>().text;
            armedUntil = Time.unscaledTime + ConfirmSeconds;
            Name(button, "Tap again to delete");
        }

        void Disarm()
        {
            if (armed != null) Name(armed, armedWords);
            armed = null;
        }

        void ClearRows() { foreach (GameObject item in rows) { item.SetActive(false); Destroy(item); } rows.Clear(); }
        static void Name(Button button, string words) => button.GetComponentInChildren<Text>(true).text = words;

        void Paint(Button button, bool chosen)
        {
            button.image.color = chosen ? chosenFill : normalFill;
            button.GetComponentInChildren<Text>(true).color = chosen ? chosenText : Color.white;
        }

        void Picture(RawImage frame, string photo)
        {
            string path = Log.PathOf(PlayerLog.Small(photo));
            if (!File.Exists(path)) path = Log.PathOf(photo);
            if (!File.Exists(path)) { frame.texture = null; return; }
            Texture2D picture = PhotoWall.Read(path);
            pictures.Add(picture);
            frame.texture = picture;
            float wide = picture.width / (float)picture.height; // fills the square, nothing is stretched
            frame.uvRect = wide > 1f ? new Rect(0.5f - 0.5f / wide, 0f, 1f / wide, 1f) : new Rect(0f, 0.5f - 0.5f * wide, 1f, wide);
        }

        void DropPictures() { foreach (Texture2D t in pictures) Destroy(t); pictures.Clear(); }
    }
}
