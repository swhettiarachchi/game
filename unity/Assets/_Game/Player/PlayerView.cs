using UnityEngine;

namespace Game.Player
{
    /// <summary>First-person camera: looking up and down, eye height, step bob, slide tilt and landing dip.</summary>
    public sealed class PlayerView : MonoBehaviour
    {
        [SerializeField] PlayerMotor motor;
        [SerializeField] MonoBehaviour inputSource;
        [SerializeField] Camera view;

        IPlayerInput input;
        float pitch;
        float stepPhase;
        float bobAmount;
        float dip;
        float roll;
        float baseFieldOfView;
        Vector2 kickWanted;
        Vector2 kick;
        float sinceKick;
        Vector2Int screenSize;

        /// <summary>1 is no zoom. Set by the weapon while aiming.</summary>
        public float Zoom { get; set; } = 1f;

        /// <summary>Recoil in degrees: right, up. It comes back by itself; pulling down uses it up first.</summary>
        public void Kick(Vector2 degrees)
        {
            kickWanted += degrees;
            sinceKick = 0f;
        }

        void Awake() => input = (IPlayerInput)inputSource;

        void OnEnable() => motor.Landed += OnLanded;
        void OnDisable() => motor.Landed -= OnLanded;

        void OnLanded(float speed) => dip = Mathf.Min(speed * motor.Settings.landingDip, 0.18f);

        void LateUpdate()
        {
            MovementSettings s = motor.Settings;
            float dt = Time.deltaTime;
            if (screenSize != ScreenInfo.Size)
            {
                screenSize = ScreenInfo.Size;
                baseFieldOfView = ViewMath.VerticalFieldOfView(screenSize, s.verticalFieldOfView, s.landscapeHorizontalFieldOfView);
            }
            view.fieldOfView = 2f * Mathf.Atan(Mathf.Tan(baseFieldOfView * 0.5f * Mathf.Deg2Rad) / Zoom) * Mathf.Rad2Deg;

            float lookUp = input.LookDegrees.y;
            if (lookUp < 0f && kickWanted.y > 0f)
            {
                float used = Mathf.Min(-lookUp, kickWanted.y);
                kickWanted.y -= used;
                kick.y -= used;
                lookUp += used;
            }
            pitch = Mathf.Clamp(pitch - lookUp, -s.pitchLimit, s.pitchLimit);
            sinceKick += dt;
            if (sinceKick > 0.12f) kickWanted = Vector2.Lerp(kickWanted, Vector2.zero, 1f - Mathf.Exp(-7f * dt));
            kick = Vector2.Lerp(kick, kickWanted, 1f - Mathf.Exp(-32f * dt));

            bool stepping = motor.IsGrounded && motor.Current != PlayerMotor.Stance.Slide && motor.Current != PlayerMotor.Stance.Vault;
            stepPhase += motor.PlanarSpeed * s.bobStepsPerMetre * Mathf.PI * dt;
            float targetBob = stepping ? Mathf.Clamp01(motor.PlanarSpeed / s.sprintSpeed) : 0f;
            bobAmount = Mathf.MoveTowards(bobAmount, targetBob, dt * 5f);
            dip = Mathf.Lerp(dip, 0f, 1f - Mathf.Exp(-s.landingRecover * dt));
            roll = Mathf.Lerp(roll, motor.Current == PlayerMotor.Stance.Slide ? 4f : 0f, 1f - Mathf.Exp(-10f * dt));

            float up = Mathf.Sin(stepPhase * 2f) * s.bobHeight * bobAmount;
            float side = Mathf.Sin(stepPhase) * s.bobHeight * 0.7f * bobAmount;
            transform.localPosition = new Vector3(side, motor.BodyHeight - s.eyeBelowTop + up - dip, 0f);
            transform.localRotation = Quaternion.Euler(Mathf.Max(pitch - kick.y, -88f), kick.x, roll);
        }
    }
}
