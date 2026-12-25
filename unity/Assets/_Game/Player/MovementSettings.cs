using UnityEngine;

namespace Game.Player
{
    [CreateAssetMenu(menuName = "Silent Radar/Movement Settings")]
    public sealed class MovementSettings : ScriptableObject
    {
        [Header("Speed, metres per second")]
        public float walkSpeed = 4.2f;
        public float sprintSpeed = 6.6f;
        public float crouchSpeed = 2.2f;
        public float acceleration = 32f;
        public float braking = 40f;

        [Header("Slide")]
        public float slideStartSpeed = 8.5f;
        public float slideDuration = 0.75f;

        [Header("Body")]
        public float standHeight = 1.8f;
        public float crouchHeight = 1.05f;
        public float eyeBelowTop = 0.14f;
        public float crouchChangeSpeed = 5f;
        public float gravity = -20f;
        [Tooltip("Metres")] public float jumpHeight = 0.85f;

        [Header("Vault")]
        public float vaultMinHeight = 0.5f;
        public float vaultMaxHeight = 1.3f;
        public float vaultReach = 0.75f;
        public float vaultDuration = 0.42f;

        [Header("Camera")]
        [Tooltip("Portrait: vertical angle")] public float verticalFieldOfView = 78f;
        [Tooltip("Landscape: horizontal angle, the vertical one follows from the screen shape")] public float landscapeHorizontalFieldOfView = 85f;
        public float pitchLimit = 80f;
        public float bobHeight = 0.028f;
        public float bobStepsPerMetre = 0.62f;
        public float landingDip = 0.012f;
        public float landingRecover = 9f;
    }
}
