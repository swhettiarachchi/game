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
        [SerializeField, Tooltip("Menu buttons: a touch that starts here never moves or turns the player")] RectTransform[] menuButtons;
        [SerializeField, Tooltip("Stick radius in centimetres on the glass")] float stickRadiusCm = 0.95f;
        [SerializeField] float stickDeadZone = 0.12f;
        [SerializeField, Tooltip("Degrees turned per centimetre of thumb travel")] float degreesPerCm = 42f;
        [SerializeField, Tooltip("Vertical look compared with horizontal")] float verticalScale = 0.7f;
        [SerializeField, Tooltip("The stick starts only in this lower part of the screen")] float portraitStickZone = 0.5f;
        [SerializeField] float landscapeStickZone = 0.8f;
        [SerializeField, Tooltip("Seconds after a turn in which touch positions are still settling")] float turnSettleTime = 0.12f;

        int stickId = None;
        int lookId = None;
        int fireId = None;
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
            Sprint = CrouchPressed = Fire = AimPressed = ReloadPressed = false;
        }

        void Update()
        {
            NoticeTurn();
            Move = LookDegrees = Vector2.zero;
            Sprint = CrouchPressed = Fire = AimPressed = ReloadPressed = false;
            bool stickSeen = false, lookSeen = false, fireSeen = false;

            var touches = Finger.activeTouches;
            for (int i = 0; i < touches.Count; i++)
            {
                Finger touch = touches[i];
                if (touch.phase == Phase.Began) Assign(touch);
                bool ended = touch.phase == Phase.Ended || touch.phase == Phase.Canceled;
                if (touch.touchId == stickId && !ended) { ReadStick(touch); stickSeen = true; }
                else if (touch.touchId == lookId && !ended) { ReadLook(touch); lookSeen = true; }
                else if (touch.touchId == fireId && !ended) { ReadLook(touch); Fire = fireSeen = true; }
            }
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

        bool Hits(RectTransform button, Vector2 position) => RectTransformUtility.RectangleContainsScreenPoint(
            button, position, canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera);

        void Assign(Finger touch)
        {
            Vector2 position = touch.screenPosition;
            if (Hits(crouchButton, position)) { CrouchPressed = true; return; }
            if (Hits(aimButton, position)) { AimPressed = true; return; }
            if (Hits(reloadButton, position)) { ReloadPressed = true; return; }
            for (int i = 0; i < fireButtons.Length; i++)
                if (fireButtons[i].gameObject.activeInHierarchy && Hits(fireButtons[i], position))
                {
                    if (fireId == None) fireId = touch.touchId;
                    return;
                }
            for (int i = 0; i < menuButtons.Length; i++) if (Hits(menuButtons[i], position)) return;
            bool left = position.x < screenSize.x * 0.5f;
            float stickZone = screenSize.y * (ScreenInfo.IsLandscape ? landscapeStickZone : portraitStickZone);
            if (left && stickId == None && position.y < stickZone)
            {
                stickId = touch.touchId;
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
            }
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed) LookDegrees = mouse.delta.ReadValue() * 0.12f;
        }
#endif
    }
}
