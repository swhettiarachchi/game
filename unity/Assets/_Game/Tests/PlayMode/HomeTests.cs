using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Home;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Game.Tests
{
    /// <summary>My Base from the player's side: walk, add, answer, read, change, delete, in both directions.</summary>
    public sealed class HomeTests
    {
        string folder;
        Phone phone;
        HomeScreen screen;

        [UnitySetUp] public IEnumerator Load()
        {
            foreach (string key in new[] { "screen.direction", "graphics.level" }) PlayerPrefs.DeleteKey(key);
            AudioListener.volume = 0f;
            HomeScreen.FolderForTests = folder = Path.Combine(Path.GetTempPath(), "silent-radar-home-" + Guid.NewGuid().ToString("N"));
            yield return SceneManager.LoadSceneAsync("MyBase");
            screen = UnityEngine.Object.FindFirstObjectByType<HomeScreen>();
            var light = UnityEngine.Object.FindFirstObjectByType<HomeLight>();
            yield return null;
            light.Hold = true;
            light.Show(new DateTime(2026, 3, 4, 10, 0, 0));
            phone = new Phone(new Vector2Int(1080, 2400), 400f);
            yield return Wait(0.4f);
        }

        [TearDown] public void Restore()
        {
            phone.PutAway();
            HomeScreen.FolderForTests = null;
            Directory.Delete(folder, true);
        }

        static IEnumerator Wait(float seconds) { yield return new WaitForSecondsRealtime(seconds); yield return null; }
        Button Find(string name) => screen.GetComponentsInChildren<Button>().First(b => b.name == name);
        void Tap(string name) { Button b = Find(name); Assert.IsTrue(b.interactable, name + " cannot be pressed"); b.onClick.Invoke(); }

        [UnityTest] public IEnumerator WritingAnUpdateGivesAnAnswerAndKeepsIt()
        {
            Tap("Add update");
            Assert.IsFalse(Find("Save").interactable, "an empty update can be saved");
            Tap("Win");
            screen.GetComponentInChildren<InputField>().text = "Fixed the old radio";
            Tap("Save");
            Assert.AreEqual(HomeScreen.Page.Answer, screen.Current);
            Tap("Close");
            Tap("My Log");
            yield return null;
            Assert.AreEqual(1, screen.Rows);
            Tap("Change");
            screen.GetComponentInChildren<InputField>().text = "Fixed the radio";
            Tap("Save");
            Assert.AreEqual("Fixed the radio", screen.Log.List().Single().words);
            Tap("Delete");
            Assert.AreEqual(1, screen.Log.Count, "one tap must not delete");
            Tap("Delete");
            Assert.AreEqual(0, screen.Log.Count);
        }

        [UnityTest] public IEnumerator PhotosHangOnTheWall()
        {
            var wall = UnityEngine.Object.FindFirstObjectByType<PhotoWall>();
            Assert.AreEqual(0, wall.Hanging);
            Tap("Add update");
            screen.Attach(Make(3));
            Tap("Save");
            yield return null;
            Assert.AreEqual(3, wall.Hanging);
            screen.Log.DeleteAll();
            wall.Show(screen.Log);
            Assert.AreEqual(0, wall.Hanging);
        }

        [UnityTest] public IEnumerator WalkingReachesEveryPlace()
        {
            var walk = UnityEngine.Object.FindFirstObjectByType<HomeCamera>();
            var names = new HashSet<string>();
            for (int i = 0; i < walk.Places; i++)
            {
                names.Add(walk.PlaceName);
                Tap("After");
                yield return Wait(1.6f);
                Assert.IsFalse(walk.Walking);
            }
            Assert.AreEqual(4, names.Count);
            Assert.AreEqual(0, walk.Place);
        }

        [UnityTest] public IEnumerator EveryPageFitsBothDirections()
        {
            screen.Log.Add(UpdateType.Kindness, Feeling.Good, "Helped a neighbour carry the shopping up four floors. We talked for a while.", Make(4), DateTime.Now.AddDays(-1));
            screen.Log.Add(UpdateType.Training, Feeling.Tired, "Three minutes of stretching.", null, DateTime.Now);
            UnityEngine.Object.FindFirstObjectByType<PhotoWall>().Show(screen.Log);
            string pictures = Path.Combine(Application.dataPath, "../../Screenshots/base");
            Directory.CreateDirectory(pictures);
            foreach (var size in new[] { new Vector2Int(1080, 2400), new Vector2Int(1080, 1920), new Vector2Int(1200, 2000), new Vector2Int(2400, 1080), new Vector2Int(1920, 1080), new Vector2Int(2000, 1200) })
            {
                phone.Turn(size, size.x == 1200 || size.y == 1200 ? 320f : 400f);
                yield return Wait(0.35f);
                if (Find("What now")) Tap("What now");
                yield return Check("home", size);
                Tap("Add update"); screen.Attach(Make(4)); yield return Check("add", size);
                Tap("Save"); yield return Check("answer", size);
                Tap("Close"); Tap("My Log"); yield return Check("log", size);
                Tap("Back");
            }
            if (Directory.Exists(pictures)) // the four places, upright
            {
                phone.Turn(new Vector2Int(1080, 2400), 400f);
                for (int i = 0; i < 4; i++) { Tap("After"); yield return Wait(1.7f); Save($"place_{i}", new Vector2Int(1080, 2400)); }
            }

            IEnumerator Check(string page, Vector2Int size)
            {
                yield return Wait(0.3f);
                Canvas.ForceUpdateCanvases();
                Rect safe = Game.Player.ScreenInfo.SafeArea;
                float dp = Game.Player.ScreenInfo.Dpi / 160f;
                Button[] buttons = screen.GetComponentsInChildren<Button>().Where(b => b.GetComponentInParent<ScrollRect>() == null).ToArray();
                Rect[] places = buttons.Select(b => OnScreen((RectTransform)b.transform)).ToArray();
                for (int i = 0; i < buttons.Length; i++)
                {
                    string where = $"{page} {size.x}x{size.y}: {buttons[i].name}";
                    Assert.IsTrue(places[i].xMin >= safe.xMin - 1f && places[i].xMax <= safe.xMax + 1f && places[i].yMin >= safe.yMin - 1f && places[i].yMax <= safe.yMax + 1f, where + " leaves the safe area " + places[i]);
                    if (!buttons[i].name.StartsWith("Photo")) Assert.GreaterOrEqual(Mathf.Min(places[i].width, places[i].height) / dp, 43f, where + " is too small");
                    for (int j = 0; j < i; j++) Assert.IsFalse(places[i].Overlaps(places[j]), where + " covers " + buttons[j].name);
                }
                Save($"{size.x}x{size.y}_{page}", size);
            }
            void Save(string name, Vector2Int size)
            {
                RenderTexture.active = phone.Picture;
                var picture = new Texture2D(size.x, size.y, TextureFormat.RGB24, false);
                picture.ReadPixels(new Rect(0f, 0f, size.x, size.y), 0, 0);
                RenderTexture.active = null;
                File.WriteAllBytes($"{pictures}/{name}.jpg", picture.EncodeToJPG(85));
                UnityEngine.Object.Destroy(picture);
            }
        }

        static Rect OnScreen(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            Vector2 a = Camera.main.WorldToScreenPoint(corners[0]), b = Camera.main.WorldToScreenPoint(corners[2]);
            return Rect.MinMaxRect(a.x + 0.5f, a.y + 0.5f, b.x - 0.5f, b.y - 0.5f);
        }

        /// <summary>Pretend photos: plain colour fields in the folder of this test.</summary>
        List<string> Make(int count)
        {
            var names = new List<string>();
            for (int i = 0; i < count; i++)
            {
                var picture = new Texture2D(64, 48);
                var top = new Color(0.35f + i * 0.1f, 0.45f, 0.55f); var low = new Color(0.75f, 0.7f - i * 0.1f, 0.6f);
                for (int y = 0; y < 48; y++) for (int x = 0; x < 64; x++) picture.SetPixel(x, y, Color.Lerp(low, top, y / 47f));
                string name = Guid.NewGuid().ToString("N") + ".jpg";
                File.WriteAllBytes(screen.Log.PathOf(name), picture.EncodeToJPG());
                UnityEngine.Object.Destroy(picture);
                names.Add(name);
            }
            return names;
        }
    }
}
