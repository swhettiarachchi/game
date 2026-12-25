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
        Vector2Int screenSize;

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
                view.fieldOfView = ViewMath.VerticalFieldOfView(screenSize, s.verticalFieldOfView, s.landscapeHorizontalFieldOfView);
            }
            pitch = Mathf.Clamp(pitch - input.LookDegrees.y, -s.pitchLimit, s.pitchLimit);

            bool stepping = motor.IsGrounded && motor.Current != PlayerMotor.Stance.Slide && motor.Current != PlayerMotor.Stance.Vault;
            stepPhase += motor.PlanarSpeed * s.bobStepsPerMetre * Mathf.PI * dt;
            float targetBob = stepping ? Mathf.Clamp01(motor.PlanarSpeed / s.sprintSpeed) : 0f;
            bobAmount = Mathf.MoveTowards(bobAmount, targetBob, dt * 5f);
            dip = Mathf.Lerp(dip, 0f, 1f - Mathf.Exp(-s.landingRecover * dt));
            roll = Mathf.Lerp(roll, motor.Current == PlayerMotor.Stance.Slide ? 4f : 0f, 1f - Mathf.Exp(-10f * dt));

            float up = Mathf.Sin(stepPhase * 2f) * s.bobHeight * bobAmount;
            float side = Mathf.Sin(stepPhase) * s.bobHeight * 0.7f * bobAmount;
            transform.localPosition = new Vector3(side, motor.BodyHeight - s.eyeBelowTop + up - dip, 0f);
            transform.localRotation = Quaternion.Euler(pitch, 0f, roll);
        }
    }
}
