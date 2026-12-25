using Game.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Pause screen with the screen direction setting, and "Tap to continue" after a turn during a fight.</summary>
    public sealed class PauseMenu : MonoBehaviour
    {
        public enum State { Playing, Menu, TapToContinue }

        [SerializeField] ScreenDirection direction;
        [SerializeField] TouchControls controls;
        [SerializeField] GameObject hud;
        [SerializeField] GameObject menu;
        [SerializeField] GameObject tapPrompt;
        [SerializeField] Button pauseButton;
        [SerializeField] Button continueButton;
        [SerializeField] Button tapButton;
        [SerializeField, Tooltip("Auto, portrait only, landscape only")] Button[] choices;
        [SerializeField] Color chosenFill = Color.white;
        [SerializeField] Color normalFill = new Color(1f, 1f, 1f, 0.14f);
        [SerializeField] Color chosenText = new Color(0.07f, 0.09f, 0.13f);

        public State Current { get; private set; }

        void Awake()
        {
            pauseButton.onClick.AddListener(() => Enter(State.Menu));
            continueButton.onClick.AddListener(() => Enter(State.Playing));
            tapButton.onClick.AddListener(() => Enter(State.Playing));
            for (int i = 0; i < choices.Length; i++)
            {
                var mode = (ScreenChoice.Mode)i;
                choices[i].onClick.AddListener(() => { ScreenChoice.Save(mode); ShowChoice(); });
            }
            ShowChoice();
            Enter(State.Playing);
        }

        void OnEnable() => direction.Turned += OnTurned;
        void OnDisable() => direction.Turned -= OnTurned;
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
            hud.SetActive(playing);
            menu.SetActive(next == State.Menu);
            tapPrompt.SetActive(next == State.TapToContinue);
        }

        void ShowChoice()
        {
            for (int i = 0; i < choices.Length; i++)
            {
                bool chosen = i == (int)ScreenChoice.Current;
                choices[i].image.color = chosen ? chosenFill : normalFill;
                choices[i].GetComponentInChildren<Text>(true).color = chosen ? chosenText : Color.white;
            }
        }
    }
}
