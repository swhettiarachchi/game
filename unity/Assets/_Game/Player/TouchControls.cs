using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Finger = UnityEngine.InputSystem.EnhancedTouch.Touch;
using Phase = UnityEngine.InputSystem.TouchPhase;

namespace Game.Player
{
    /// <summary>
    /// Touch input for portrait and landscape. Left half: floating stick. Right half: drag to look. Keyboard and mouse work on a PC.
    /// Runs before other scripts, so movement always uses this frame's input.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class TouchControls : MonoBehaviour, IPlayerInput, IWeaponInput
    {
        const int None = -1;

        [SerializeField] Canvas canvas;
        [SerializeField] RectTransform crouchButton;
        [SerializeField, Tooltip("Fire buttons. A finger on one also turns the camera")] RectTransform[] fireButtons;
        [SerializeField] RectTransform aimButton;
        [SerializeField] RectTransform reloadButton;
        [SerializeField] RectTransform jumpButton, throwButton;
        [SerializeField, Tooltip("Tap: keep running without a thumb. A new push on the stick ends it")] RectTransform sprintButton;
        [SerializeField, Tooltip("One for each weapon")] RectTransform[] weaponCards;
        [SerializeField, Tooltip("Menu buttons: a touch that starts here never moves or turns the player")] RectTransform[] menuButtons;
        [SerializeField, Tooltip("Stick radius in centimetres on the glass")] float stickRadiusCm = 0.8f;
        [SerializeField] float stickDeadZone = 0.12f;
        [SerializeField, Tooltip("Degrees turned per centimetre of thumb travel")] float degreesPerCm = 42f;
        [SerializeField, Tooltip("Vertical look compared with horizontal")] float verticalScale = 0.7f;
        [SerializeField, Tooltip("The stick starts only in this lower part of the screen")] float portraitStickZone = 0.5f;
        [SerializeField] float landscapeStickZone = 0.8f;
        [SerializeField, Tooltip("Seconds after a turn in which touch positions are still settling")] float turnSettleTime = 0.12f;

        int stickId = None;
        int lookId = None;
        int fireId = None;
        readonly RectTransform[] heldArea = new RectTransform[10]; // which button each finger went down on
        readonly int[] heldBy = new int[10];
        Vector2 stickThumb;
        Vector2Int screenSize;
        float settleUntil;

        public Vector2 Move { get; private set; }
        public Vector2 LookDegrees { get; private set; }
        public bool Sprint { get; private set; }
        public bool CrouchPressed { get; private set; }
        public bool Fire { get; private set; }
        public bool AimPressed { get; private set; }
        public bool ReloadPressed { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool ThrowPressed { get; private set; }
        public int SwapTo { get; private set; } = -1;
        /// <summary>The player runs by himself until the stick is pushed again.</summary>
        public bool SprintLocked { get; private set; }
        /// <summary>A finger went down on a button in this frame.</summary>
        public event System.Action ButtonDown;

        /// <summary>True while a finger that began on this button is still down.</summary>
        public bool Held(RectTransform area)
        {
            for (int i = 0; i < heldArea.Length; i++) if (heldArea[i] == area) return true;
            return false;
        }
        /// <summary>Slower look while aiming, and near an enemy. 1 is normal.</summary>
        public float WeaponLookScale { get; set; } = 1f;
        public float HelpLookScale { get; set; } = 1f;
        public bool StickActive => stickId != None;
        public Vector2 StickOrigin { get; private set; }
        public Vector2 StickThumb => stickThumb;
        public float StickRadiusPixels => stickRadiusCm * ScreenInfo.PixelsPerCm;

        /// <summary>Just after a turn the same thumb has new coordinates. Movement is held and look ignores the jump.</summary>
        bool Settling => Time.unscaledTime < settleUntil;

        /// <summary>Aim help turns the camera a little more in this frame.</summary>
        public void AddLook(Vector2 degrees) => LookDegrees += degrees;

        void OnEnable() => EnhancedTouchSupport.Enable();

        void OnDisable()
        {
            EnhancedTouchSupport.Disable();
            stickId = lookId = fireId = None;
            Move = LookDegrees = Vector2.zero;
            Sprint = CrouchPressed = Fire = AimPressed = ReloadPressed = JumpPressed = ThrowPressed = SprintLocked = false;
            SwapTo = -1;
            System.Array.Clear(heldArea, 0, heldArea.Length);
        }

        void Update()
        {
            NoticeTurn();
            Move = LookDegrees = Vector2.zero;
            Sprint = CrouchPressed = Fire = AimPressed = ReloadPressed = JumpPressed = ThrowPressed = false;
            SwapTo = -1;
            bool stickSeen = false, lookSeen = false, fireSeen = false;

            var touches = Finger.activeTouches;
            for (int i = 0; i < touches.Count; i++)
            {
                Finger touch = touches[i];
                if (touch.phase == Phase.Began) Assign(touch);
                bool ended = touch.phase == Phase.Ended || touch.phase == Phase.Canceled;
                if (ended) LetGo(touch.touchId);
                if (touch.touchId == stickId && !ended) { ReadStick(touch); stickSeen = true; }
                else if (touch.touchId == lookId && !ended) { ReadLook(touch); lookSeen = true; }
                else if (touch.touchId == fireId && !ended) { ReadLook(touch); Fire = fireSeen = true; }
            }
            if (touches.Count == 0) System.Array.Clear(heldArea, 0, heldArea.Length);
            if (SprintLocked && !stickSeen) { Move = Vector2.up; Sprint = true; }
            if (!stickSeen) stickId = None;
            if (!lookSeen) lookId = None;
            if (!fireSeen) fireId = None;
#if UNITY_EDITOR || UNITY_STANDALONE
            ReadKeyboardAndMouse();
#endif
        }

        void NoticeTurn()
        {
            if (screenSize == ScreenInfo.Size) return;
            if (screenSize != Vector2Int.zero) settleUntil = Time.unscaledTime + turnSettleTime;
            screenSize = ScreenInfo.Size;
        }

        void Hold(RectTransform area, int id)
        {
            for (int i = 0; i < heldArea.Length; i++)
                if (heldArea[i] == null) { heldArea[i] = area; heldBy[i] = id; break; }
            ButtonDown?.Invoke();
        }

        void LetGo(int id)
        {
            for (int i = 0; i < heldArea.Length; i++) if (heldArea[i] != null && heldBy[i] == id) heldArea[i] = null;
        }

        bool Hits(RectTransform button, Vector2 position) => button != null && button.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(
            button, position, canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera);

        void Assign(Finger touch)
        {
            Vector2 position = touch.screenPosition;
            if (Hits(crouchButton, position)) { CrouchPressed = true; Hold(crouchButton, touch.touchId); return; }
            if (Hits(aimButton, position)) { AimPressed = true; Hold(aimButton, touch.touchId); return; }
            if (Hits(reloadButton, position)) { ReloadPressed = true; Hold(reloadButton, touch.touchId); return; }
            if (Hits(jumpButton, position)) { JumpPressed = true; Hold(jumpButton, touch.touchId); return; }
            if (Hits(throwButton, position)) { ThrowPressed = true; Hold(throwButton, touch.touchId); return; }
            if (Hits(sprintButton, position)) { SprintLocked = !SprintLocked; Hold(sprintButton, touch.touchId); return; }
            for (int i = 0; i < weaponCards.Length; i++) if (Hits(weaponCards[i], position)) { SwapTo = i; Hold(weaponCards[i], touch.touchId); return; }
            for (int i = 0; i < fireButtons.Length; i++)
                if (Hits(fireButtons[i], position))
                {
                    if (fireId == None) fireId = touch.touchId;
                    Hold(fireButtons[i], touch.touchId);
                    return;
                }
            for (int i = 0; i < menuButtons.Length; i++) if (Hits(menuButtons[i], position)) { Hold(menuButtons[i], touch.touchId); return; }
            bool left = position.x < screenSize.x * 0.5f;
            float stickZone = screenSize.y * (ScreenInfo.IsLandscape ? landscapeStickZone : portraitStickZone);
            if (left && stickId == None && position.y < stickZone)
            {
                stickId = touch.touchId;
                SprintLocked = false;
                StickOrigin = stickThumb = position;
            }
            else if (!left && lookId == None) lookId = touch.touchId;
        }

        void ReadStick(Finger touch)
        {
            if (Settling) StickOrigin += touch.screenPosition - stickThumb; // same push, new coordinates
            stickThumb = touch.screenPosition;
            StickOrigin = StickMath.FollowOrigin(StickOrigin, stickThumb, StickRadiusPixels);
            Move = StickMath.Evaluate(stickThumb - StickOrigin, StickRadiusPixels, stickDeadZone);
            Sprint = StickMath.IsSprint(Move);
        }

        void ReadLook(Finger touch)
        {
            if (Settling) return;
            Vector2 degrees = touch.delta / ScreenInfo.PixelsPerCm * degreesPerCm;
            // Two fingers may turn the camera together: one looks, one holds fire
            LookDegrees += new Vector2(degrees.x, degrees.y * verticalScale) * (WeaponLookScale * HelpLookScale);
        }

#if UNITY_EDITOR || UNITY_STANDALONE
        void ReadKeyboardAndMouse()
        {
            Keyboard keys = Keyboard.current;
            if (keys != null)
            {
                var move = new Vector2(
                    (keys.dKey.isPressed ? 1f : 0f) - (keys.aKey.isPressed ? 1f : 0f),
                    (keys.wKey.isPressed ? 1f : 0f) - (keys.sKey.isPressed ? 1f : 0f));
                if (move != Vector2.zero)
                {
                    Move = Vector2.ClampMagnitude(move, 1f);
                    Sprint = keys.leftShiftKey.isPressed && move.y > 0f;
                }
                CrouchPressed |= keys.cKey.wasPressedThisFrame;
                ReloadPressed |= keys.rKey.wasPressedThisFrame;
                AimPressed |= keys.qKey.wasPressedThisFrame;
                Fire |= keys.fKey.isPressed;
                JumpPressed |= keys.spaceKey.wasPressedThisFrame;
                ThrowPressed |= keys.gKey.wasPressedThisFrame;
                if (keys.digit1Key.wasPressedThisFrame) SwapTo = 0;
                if (keys.digit2Key.wasPressedThisFrame) SwapTo = 1;
            }
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed) LookDegrees = mouse.delta.ReadValue() * 0.12f;
        }
#endif
    }
}
