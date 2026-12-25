using System;
using UnityEngine;

namespace Game.AI
{
    /// <summary>Chooses the animation for what the enemy does. The clips are motion captured.</summary>
    public sealed class EnemyBody : MonoBehaviour
    {
        [Serializable]
        public struct Stride { public string move; public float speed; }

        [SerializeField] Animator animator;
        [SerializeField] CapsuleCollider solid;
        [SerializeField, Tooltip("Starts crouched")] bool low;
        [SerializeField, Tooltip("Eight directions, clockwise from forward")] Stride[] runs;
        [SerializeField, Tooltip("Eight directions, clockwise from forward")] Stride[] walks;

        static readonly int StandAim = Animator.StringToHash("idle aiming"), LowAim = Animator.StringToHash("idle crouching aiming"), 
            FireStand = Animator.StringToHash("fire standing"), ReloadLow = Animator.StringToHash("reload crouching"), ReloadStand = Animator.StringToHash("reload standing"),
            HitStand = Animator.StringToHash("hit standing"), HitLow = Animator.StringToHash("hit crouching"),
            DeathFront = Animator.StringToHash("death from the front"), DeathBack = Animator.StringToHash("death from the back"), DeathRight = Animator.StringToHash("death from right"),
            DeathFrontHead = Animator.StringToHash("death from front headshot"), DeathBackHead = Animator.StringToHash("death from back headshot"), DeathLowHead = Animator.StringToHash("death crouching headshot front");

        const float ReloadStandClip = 3.3f, ReloadLowClip = 6.87f;

        int[] runHash, walkHash;
        int current;
        float busyUntil;

        public bool Low { get => low; private set => low = value; }
        public float RunSpeed => runs[0].speed;
        public float WalkSpeed => walks[0].speed;
        public bool Busy => Time.time < busyUntil;

        void Awake()
        {
            runHash = Array.ConvertAll(runs, r => Animator.StringToHash(r.move));
            walkHash = Array.ConvertAll(walks, r => Animator.StringToHash(r.move));
        }

        public void Crouch(bool down)
        {
            if (Low == down) return;
            Low = down;
            solid.height = down ? 0.95f : 1.42f;
            solid.center = Vector3.up * solid.height * 0.5f;
        }

        /// <summary>Aims, standing or crouched.</summary>
        public void Hold()
        {
            if (!Busy) Go(Low ? LowAim : StandAim, 0.18f);
        }

        /// <summary>Velocity in world space. The clip plays at the speed at which the feet do not slide.</summary>
        public void Walk(Vector3 velocity, bool run)
        {
            if (Busy) return;
            Crouch(false);
            Vector3 local = transform.InverseTransformDirection(velocity);
            int way = Mathf.RoundToInt(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg / 45f + 8f) % 8;
            Stride stride = run ? runs[way] : walks[way];
            Go((run ? runHash : walkHash)[way], 0.14f);
            animator.speed = Mathf.Clamp(velocity.magnitude / Mathf.Max(0.3f, stride.speed), 0.6f, 1.5f);
        }

        public void Fire()
        {
            if (Busy || Low) return;
            current = FireStand;
            animator.speed = 1f;
            animator.CrossFadeInFixedTime(FireStand, 0.03f, 0, 0f);
        }

        public void Reload(float seconds)
        {
            busyUntil = 0f;
            Go(Low ? ReloadLow : ReloadStand, 0.15f);
            animator.speed = (Low ? ReloadLowClip : ReloadStandClip) / seconds;
            busyUntil = Time.time + seconds;
        }

        public void Flinch()
        {
            busyUntil = Time.time + 0.42f;
            current = Low ? HitLow : HitStand;
            animator.speed = 1.3f;
            animator.CrossFadeInFixedTime(current, 0.06f, 0, 0.05f);
        }

        public void Die(Vector3 bullet, bool head)
        {
            Vector3 local = transform.InverseTransformDirection(bullet);
            bool front = local.z < 0f;
            int fall = Low ? DeathLowHead : head ? front ? DeathFrontHead : DeathBackHead : local.x < -0.8f ? DeathRight : front ? DeathFront : DeathBack;
            busyUntil = float.MaxValue;
            animator.speed = 1.15f;
            animator.CrossFadeInFixedTime(fall, 0.08f);
        }

        /// <summary>He lies still. A stopped animator costs nothing.</summary>
        public void Rest() => animator.enabled = false;

        void Go(int state, float fade)
        {
            if (state == current) return;
            current = state;
            animator.speed = 1f;
            animator.CrossFadeInFixedTime(state, fade);
        }
    }
}
