using System;
using UnityEngine;

namespace Game.Player
{
    /// <summary>Walk, sprint, crouch, slide and vault, driven by a CharacterController.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        public enum Stance { Stand, Crouch, Slide, Vault }

        [SerializeField] MovementSettings settings;
        [SerializeField] MonoBehaviour inputSource;
        [SerializeField] LayerMask solidLayers = 1;

        CharacterController body;
        IPlayerInput input;
        Vector3 planarVelocity;
        Vector3 slideDirection;
        Vector3 vaultFrom;
        Vector3 vaultTo;
        float vaultPeak;
        float stanceTime;
        float verticalSpeed;
        bool wasGrounded = true;

        public Stance Current { get; private set; }
        public float PlanarSpeed => planarVelocity.magnitude;
        public bool IsGrounded => body.isGrounded;
        public float BodyHeight => body.height;
        public MovementSettings Settings => settings;
        /// <summary>The weapon asks for this while it is aimed or firing.</summary>
        public bool HoldSprint { get; set; }
        public bool Sprinting => Current == Stance.Stand && WantsSprint;
        public float SpeedScale { get; set; } = 1f;
        bool WantsSprint => input.Sprint && !HoldSprint;

        /// <summary>Raised on landing with the downward speed in metres per second.</summary>
        public event Action<float> Landed;

        void Awake()
        {
            body = GetComponent<CharacterController>();
            input = (IPlayerInput)inputSource;
            SetHeight(settings.standHeight);
        }

        /// <summary>Replaces the touch controls, for cutscenes and tests.</summary>
        public void UseInput(IPlayerInput source) => input = source;

        void Update()
        {
            stanceTime += Time.deltaTime;
            transform.Rotate(0f, input.LookDegrees.x, 0f);
            if (Current == Stance.Vault) { UpdateVault(); return; }
            if (input.CrouchPressed) ToggleCrouch();
            if (input.JumpPressed && Jump()) return;
            if (WantsVault() && TryStartVault()) return;
            UpdatePlanarVelocity();
            UpdateHeight();
            ApplyMove();
        }

        /// <summary>Over low cover when there is some, up in the air when not. Stands up first from a crouch. True when a vault began.</summary>
        bool Jump()
        {
            if (!body.isGrounded) return false;
            if (Current != Stance.Stand)
            {
                if (HasHeadroom()) Enter(Stance.Stand);
                return false;
            }
            if (TryStartVault()) return true;
            verticalSpeed = Mathf.Sqrt(-2f * settings.gravity * settings.jumpHeight);
            return false;
        }

        void ToggleCrouch()
        {
            if (Current == Stance.Stand && input.Sprint && body.isGrounded)
            {
                slideDirection = transform.forward;
                Enter(Stance.Slide);
            }
            else if (Current == Stance.Stand) Enter(Stance.Crouch);
            else if (HasHeadroom()) Enter(Stance.Stand);
        }

        void UpdatePlanarVelocity()
        {
            if (Current == Stance.Slide)
            {
                float t = stanceTime / settings.slideDuration;
                planarVelocity = slideDirection * Mathf.Lerp(settings.slideStartSpeed, settings.crouchSpeed, t * t);
                if (t >= 1f) Enter(Stance.Crouch);
                return;
            }
            // Pushing the stick to sprint also stands the player up, so no second button is needed.
            if (Current == Stance.Crouch && WantsSprint && HasHeadroom()) Enter(Stance.Stand);

            float speed = Current == Stance.Crouch ? settings.crouchSpeed : WantsSprint ? settings.sprintSpeed : settings.walkSpeed;
            Vector2 move = input.Move;
            Vector3 target = (transform.right * move.x + transform.forward * move.y) * (speed * SpeedScale);
            float rate = target.sqrMagnitude < planarVelocity.sqrMagnitude ? settings.braking : settings.acceleration;
            planarVelocity = Vector3.MoveTowards(planarVelocity, target, rate * Time.deltaTime);
        }

        void UpdateHeight()
        {
            float target = Current == Stance.Stand ? settings.standHeight : settings.crouchHeight;
            if (!Mathf.Approximately(body.height, target))
                SetHeight(Mathf.MoveTowards(body.height, target, settings.crouchChangeSpeed * Time.deltaTime));
        }

        void ApplyMove()
        {
            verticalSpeed = body.isGrounded && verticalSpeed < 0f ? -2f : verticalSpeed + settings.gravity * Time.deltaTime;
            float fallSpeed = -verticalSpeed;
            body.Move((planarVelocity + Vector3.up * verticalSpeed) * Time.deltaTime);
            if (body.isGrounded && !wasGrounded && fallSpeed > 2.5f) Landed?.Invoke(fallSpeed);
            wasGrounded = body.isGrounded;
        }

        bool WantsVault() => Current == Stance.Stand && body.isGrounded && input.Move.y > 0.7f;

        bool TryStartVault()
        {
            Vector3 feet = transform.position;
            Vector3 forward = transform.forward;
            float reach = body.radius + settings.vaultReach;
            if (!Physics.Raycast(feet + Vector3.up * settings.vaultMinHeight, forward, out RaycastHit wall, reach, solidLayers, QueryTriggerInteraction.Ignore)) return false;
            if (Vector3.Dot(-wall.normal, forward) < 0.7f) return false;
            Vector3 above = wall.point + forward * 0.15f;
            above.y = feet.y + settings.vaultMaxHeight + 0.5f;
            if (Physics.CheckSphere(above, 0.2f, solidLayers, QueryTriggerInteraction.Ignore)) return false;
            if (!Physics.Raycast(above, Vector3.down, out RaycastHit top, settings.vaultMaxHeight + 0.5f, solidLayers, QueryTriggerInteraction.Ignore)) return false;
            float height = top.point.y - feet.y;
            if (height < settings.vaultMinHeight || height > settings.vaultMaxHeight) return false;

            // Prefer landing beyond the cover. If that is blocked or has no floor, do not vault.
            Vector3 landing = wall.point + forward * (1.2f + body.radius * 2f);
            landing.y = top.point.y + 0.3f;
            if (!Physics.Raycast(landing, Vector3.down, out RaycastHit floor, settings.vaultMaxHeight + 1f, solidLayers, QueryTriggerInteraction.Ignore)) return false;
            if (Mathf.Abs(floor.point.y - feet.y) > 0.4f || !CapsuleFits(floor.point, settings.standHeight)) return false;

            vaultFrom = feet;
            vaultTo = floor.point + Vector3.up * body.skinWidth;
            vaultPeak = height + 0.15f;
            body.enabled = false;
            Enter(Stance.Vault);
            return true;
        }

        void UpdateVault()
        {
            float t = Mathf.Clamp01(stanceTime / settings.vaultDuration);
            Vector3 position = Vector3.Lerp(vaultFrom, vaultTo, t);
            position.y += Mathf.Sin(t * Mathf.PI) * vaultPeak;
            transform.position = position;
            if (t < 1f) return;
            body.enabled = true;
            verticalSpeed = -2f;
            planarVelocity = transform.forward * settings.walkSpeed;
            Enter(Stance.Stand);
        }

        bool HasHeadroom() => CapsuleFits(transform.position, settings.standHeight);

        bool CapsuleFits(Vector3 feet, float height)
        {
            float radius = body.radius * 0.95f;
            Vector3 low = feet + Vector3.up * (radius + 0.08f);
            Vector3 high = feet + Vector3.up * (height - radius);
            int own = gameObject.layer;
            return !Physics.CheckCapsule(low, high, radius, solidLayers & ~(1 << own), QueryTriggerInteraction.Ignore);
        }

        void SetHeight(float height)
        {
            body.height = height;
            body.center = Vector3.up * (height * 0.5f);
        }

        void Enter(Stance next)
        {
            Current = next;
            stanceTime = 0f;
        }
    }
}
