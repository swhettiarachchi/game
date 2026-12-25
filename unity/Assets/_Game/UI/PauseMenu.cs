using Game.Art;
using Game.Player;
using Game.Sound;
using Game.Weapons;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Pause screen with the screen direction setting, "Tap to continue" after a turn during a fight, and "Tap to try again" when the player is down.</summary>
    public sealed class PauseMenu : MonoBehaviour
    {
        public enum State { Playing, Menu, TapToContinue, Down, Layout }

        [SerializeField] ScreenDirection direction;
        [SerializeField] TouchControls controls;
        [SerializeField] GameObject hud;
        [SerializeField] GameObject menu;
        [SerializeField] GameObject tapPrompt;
        [SerializeField] Button pauseButton;
        [SerializeField] Button continueButton;
        [SerializeField] Button tapButton;
        [SerializeField, Tooltip("Back to My Base")] Button home;
        [SerializeField, Tooltip("Auto, portrait only, landscape only")] Button[] choices;
        [SerializeField] PlayerHealth health;
        [SerializeField] GameObject downPrompt;
        [SerializeField] Button downButton;
        [SerializeField, Tooltip("Second page of the menu")] GameObject shootingPage;
        [SerializeField, Tooltip("Moves and resizes the buttons")] GameObject layoutPage;
        [SerializeField] Button layout, layoutDone;
        [SerializeField] Button shooting;
        [SerializeField] Button back;
        [SerializeField] Button autoShoot;
        [SerializeField] Button autoHidden;
        [SerializeField] Button autoDelay;
        [SerializeField] Button autoReload;
        [SerializeField] Button aimHelp;
        [SerializeField] Button secondFire;
        [SerializeField] Button hideFire;
        [SerializeField] Button graphicsLevel;
        [SerializeField] Button music;
        [SerializeField] TwoWayRect secondFireButton;
        [SerializeField] Color chosenFill = Color.white;
        [SerializeField] Color normalFill = new Color(1f, 1f, 1f, 0.14f);
        [SerializeField] Color chosenText = new Color(0.07f, 0.09f, 0.13f);

        const string SecondFireKey = "second.fire";
        static readonly string[] HelpWords = { "Aim help: off", "Aim help: low", "Aim help: full" };

        static readonly string[] AutoWords = { "Auto shoot: off", "Auto shoot: when aiming", "Auto shoot: always" };
        static readonly string[] DelayWords = { "Auto shoot delay: normal", "Auto shoot delay: none", "Auto shoot delay: 0.1 s", "Auto shoot delay: 0.2 s", "Auto shoot delay: 0.3 s", "Auto shoot delay: 0.4 s" };
        static readonly string[] ReloadWords = { "Auto reload: off", "Auto reload: when empty", "Auto reload: when safe" };
        static readonly string[] MusicWords = { "Music: off", "Music: low", "Music: full" };
        static readonly string[] LevelWords = { "low", "medium", "high" };

        public State Current { get; private set; }

        void Awake()
        {
            pauseButton.onClick.AddListener(() => Enter(State.Menu));
            continueButton.onClick.AddListener(() => Enter(State.Playing));
            home.onClick.AddListener(() => { Time.timeScale = 1f; SceneManager.LoadScene("MyBase"); });
            tapButton.onClick.AddListener(() => Enter(State.Playing));
            for (int i = 0; i < choices.Length; i++)
            {
                var mode = (ScreenChoice.Mode)i;
                choices[i].onClick.AddListener(() => { ScreenChoice.Save(mode); ShowChoice(); });
            }
            shooting.onClick.AddListener(() => { ShowChoice(); Turn(true); });
            layout.onClick.AddListener(() => Enter(State.Layout));
            layoutDone.onClick.AddListener(() => Enter(State.Menu));
            back.onClick.AddListener(() => Turn(false));
            autoShoot.onClick.AddListener(() => { ShootingChoice.Shoot = (ShootingChoice.Auto)(((int)ShootingChoice.Shoot + 1) % 3); ShowChoice(); });
            autoHidden.onClick.AddListener(() => { ShootingChoice.WhileHidden = !ShootingChoice.WhileHidden; ShowChoice(); });
            autoDelay.onClick.AddListener(() => { ShootingChoice.Delay = ShootingChoice.Delay == ShootingChoice.LongestDelay ? ShootingChoice.NormalDelay : ShootingChoice.Delay + 1; ShowChoice(); });
            autoReload.onClick.AddListener(() => { ShootingChoice.Reloading = (ShootingChoice.Reload)(((int)ShootingChoice.Reloading + 1) % 3); ShowChoice(); });
            hideFire.onClick.AddListener(() => { ShootingChoice.HideFire = !ShootingChoice.HideFire; ShowChoice(); });
            aimHelp.onClick.AddListener(() => { AimAssist.Level = (AimAssist.Level + 1) % 3; ShowChoice(); });
            graphicsLevel.onClick.AddListener(() => { GraphicsLevel.Save((GraphicsLevel.Choice)(((int)GraphicsLevel.Current + 1) % 4)); ShowChoice(); });
            music.onClick.AddListener(() => { MusicChoice.Level = (MusicChoice.Level + 1) % 3; ShowChoice(); });
            secondFire.onClick.AddListener(() =>
            {
                PlayerPrefs.SetInt(SecondFireKey, secondFireButton.Off ? 1 : 0);
                PlayerPrefs.Save();
                ShowChoice();
            });
            downButton.onClick.AddListener(() => { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); });
            ShowChoice();
            Enter(State.Playing);
        }

        void OnEnable()
        {
            direction.Turned += OnTurned;
            health.Died += OnDied;
        }

        void OnDisable()
        {
            direction.Turned -= OnTurned;
            health.Died -= OnDied;
        }

        void OnDied() => Enter(State.Down);
        void OnDestroy() => Time.timeScale = 1f;

        void OnTurned(bool landscape)
        {
            if (Current == State.Playing && FightState.Active) Enter(State.TapToContinue);
        }

        void Enter(State next)
        {
            Current = next;
            bool playing = next == State.Playing;
            Time.timeScale = playing ? 1f : 0f;
            controls.enabled = playing; // switching off lets go of every finger, so nothing stays pressed
            hud.SetActive(playing || next == State.Layout);
            layoutPage.SetActive(next == State.Layout);
            menu.SetActive(next == State.Menu);
            shootingPage.SetActive(false);
            tapPrompt.SetActive(next == State.TapToContinue);
            downPrompt.SetActive(next == State.Down);
        }

        void Turn(bool toShooting)
        {
            menu.SetActive(!toShooting);
            shootingPage.SetActive(toShooting);
        }

        void ShowChoice()
        {
            Write(autoShoot, AutoWords[(int)ShootingChoice.Shoot]);
            Write(autoHidden, ShootingChoice.WhileHidden ? "Auto shoot while hidden: on" : "Auto shoot while hidden: off");
            Write(autoDelay, DelayWords[ShootingChoice.Delay + 1]);
            Write(autoReload, ReloadWords[(int)ShootingChoice.Reloading]);
            Write(hideFire, ShootingChoice.HideFire ? "Hide fire with auto shoot: on" : "Hide fire with auto shoot: off");
            aimHelp.GetComponentInChildren<Text>(true).text = HelpWords[AimAssist.Level];
            string level = LevelWords[Mathf.Clamp(GraphicsLevel.Level, 0, 2)];
            graphicsLevel.GetComponentInChildren<Text>(true).text = GraphicsLevel.Current == GraphicsLevel.Choice.Auto ? $"Graphics: auto ({level})" : $"Graphics: {level}";
            music.GetComponentInChildren<Text>(true).text = MusicWords[MusicChoice.Level];
            secondFireButton.Off = PlayerPrefs.GetInt(SecondFireKey, 1) == 0;
            secondFireButton.Apply(ScreenInfo.IsLandscape);
            secondFire.GetComponentInChildren<Text>(true).text = secondFireButton.Off ? "Second fire button: off" : "Second fire button: on";
            for (int i = 0; i < choices.Length; i++)
            {
                bool chosen = i == (int)ScreenChoice.Current;
                choices[i].image.color = chosen ? chosenFill : normalFill;
                choices[i].GetComponentInChildren<Text>(true).color = chosen ? chosenText : Color.white;
            }
        }

        static void Write(Button button, string words) => button.GetComponentInChildren<Text>(true).text = words;
    }
}
