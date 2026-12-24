using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Finger = UnityEngine.InputSystem.EnhancedTouch.Touch;
using Phase = UnityEngine.InputSystem.TouchPhase;

namespace Game.Player
{
    /// <summary>
    /// Portrait touch input. Left half: floating stick. Right half: drag to look. Keyboard and mouse work on a PC.
    /// Runs before other scripts, so movement always uses this frame's input.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class TouchControls : MonoBehaviour, IPlayerInput
    {
        const int None = -1;

        [SerializeField] RectTransform crouchButton;
        [SerializeField, Tooltip("Stick radius in centimetres on the glass")] float stickRadiusCm = 0.95f;
        [SerializeField] float stickDeadZone = 0.12f;
        [SerializeField, Tooltip("Degrees turned per centimetre of thumb travel")] float degreesPerCm = 42f;
        [SerializeField, Tooltip("Vertical look compared with horizontal")] float verticalScale = 0.7f;
        [SerializeField, Tooltip("The stick starts only in this lower part of the screen")] float stickZoneHeight = 0.5f;

        int stickId = None;
        int lookId = None;
        Vector2 stickThumb;

        public Vector2 Move { get; private set; }
        public Vector2 LookDegrees { get; private set; }
        public bool Sprint { get; private set; }
        public bool CrouchPressed { get; private set; }
        public bool StickActive => stickId != None;
        public Vector2 StickOrigin { get; private set; }
        public Vector2 StickThumb => stickThumb;
        public float StickRadiusPixels => stickRadiusCm * PixelsPerCm;

        static float PixelsPerCm => (Screen.dpi > 0f ? Screen.dpi : 400f) / 2.54f;

        void OnEnable() => EnhancedTouchSupport.Enable();

        void OnDisable()
        {
            EnhancedTouchSupport.Disable();
            stickId = lookId = None;
            Move = LookDegrees = Vector2.zero;
            Sprint = CrouchPressed = false;
        }

        void Update()
        {
            Move = LookDegrees = Vector2.zero;
            Sprint = CrouchPressed = false;
            bool stickSeen = false, lookSeen = false;

            var touches = Finger.activeTouches;
            for (int i = 0; i < touches.Count; i++)
            {
                Finger touch = touches[i];
                if (touch.phase == Phase.Began) Assign(touch);
                bool ended = touch.phase == Phase.Ended || touch.phase == Phase.Canceled;
                if (touch.touchId == stickId && !ended) { ReadStick(touch); stickSeen = true; }
                else if (touch.touchId == lookId && !ended) { ReadLook(touch); lookSeen = true; }
            }
            if (!stickSeen) stickId = None;
            if (!lookSeen) lookId = None;
#if UNITY_EDITOR || UNITY_STANDALONE
            ReadKeyboardAndMouse();
#endif
        }

        void Assign(Finger touch)
        {
            Vector2 position = touch.screenPosition;
            if (RectTransformUtility.RectangleContainsScreenPoint(crouchButton, position)) { CrouchPressed = true; return; }
            bool left = position.x < Screen.width * 0.5f;
            if (left && stickId == None && position.y < Screen.height * stickZoneHeight)
            {
                stickId = touch.touchId;
                StickOrigin = position;
            }
            else if (!left && lookId == None) lookId = touch.touchId;
        }

        void ReadStick(Finger touch)
        {
            stickThumb = touch.screenPosition;
            StickOrigin = StickMath.FollowOrigin(StickOrigin, stickThumb, StickRadiusPixels);
            Move = StickMath.Evaluate(stickThumb - StickOrigin, StickRadiusPixels, stickDeadZone);
            Sprint = StickMath.IsSprint(Move);
        }

        void ReadLook(Finger touch)
        {
            Vector2 degrees = touch.delta / PixelsPerCm * degreesPerCm;
            LookDegrees = new Vector2(degrees.x, degrees.y * verticalScale);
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
            }
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed) LookDegrees = mouse.delta.ReadValue() * 0.12f;
        }
#endif
    }
}
