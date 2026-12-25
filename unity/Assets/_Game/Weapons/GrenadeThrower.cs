using Game.Player;
using UnityEngine;

namespace Game.Weapons
{
    /// <summary>One hand grenade at a time. It flies in an arc, bounces, and bursts after its fuse. A new one is ready after the recharge.</summary>
    public sealed class GrenadeThrower : MonoBehaviour
    {
        [SerializeField] MonoBehaviour inputSource;
        [SerializeField] Transform eye;
        [SerializeField] Rifle rifle;
        [SerializeField] ShotEffects effects;
        [SerializeField, Tooltip("The one grenade, switched off until it is thrown")] Transform body;
        [SerializeField] float speed = 13.5f, lift = 3.2f, gravity = 13f, fuse = 2.3f, recharge = 14f;
        [SerializeField, Tooltip("Metres")] float radius = 6.5f;
        [SerializeField, Tooltip("In the middle. Falls to a fifth at the edge")] float damage = 170f;
        [SerializeField] float noiseRadius = 90f, size = 0.045f;

        readonly Collider[] near = new Collider[64];
        readonly IDamageable[] hurt = new IDamageable[32];
        IWeaponInput input;
        Vector3 velocity;
        float left = -1f, clock = 1000f;

        /// <summary>0 just thrown, 1 ready.</summary>
        public float Ready => Mathf.Clamp01(clock / recharge);
        public bool Flying => left > 0f;
        public Vector3 Place => body.position;

        void Awake() => input = (IWeaponInput)inputSource;
        public void UseInput(IWeaponInput source) => input = source;

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            clock += dt;
            if (input.ThrowPressed && clock >= recharge && !rifle.Swapping) Throw();
            if (left > 0f) Fly(dt);
        }

        void Throw()
        {
            clock = 0f;
            left = fuse;
            Vector3 from = eye.position + eye.right * -0.12f + eye.up * -0.08f;
            // Never through a wall the player stands against
            body.position = Physics.Raycast(eye.position, eye.forward, 0.5f, GameLayers.WorldMask, QueryTriggerInteraction.Ignore) ? eye.position : from + eye.forward * 0.35f;
            velocity = eye.forward * speed + Vector3.up * lift;
            body.gameObject.SetActive(true);
        }

        void Fly(float dt)
        {
            left -= dt;
            for (float rest = dt; rest > 0f; rest -= 0.02f)
            {
                float t = Mathf.Min(rest, 0.02f);
                velocity += Vector3.down * gravity * t;
                Vector3 step = velocity * t;
                if (Physics.SphereCast(body.position, size, step.normalized, out RaycastHit hit, step.magnitude + 0.01f, GameLayers.WorldMask, QueryTriggerInteraction.Ignore))
                {
                    body.position += step.normalized * Mathf.Max(0f, hit.distance - 0.01f);
                    Vector3 into = Vector3.Project(velocity, hit.normal);
                    velocity = (velocity - into) * 0.62f - into * 0.34f;
                    if (velocity.sqrMagnitude < 0.3f) velocity = Vector3.zero;
                }
                else body.position += step;
            }
            body.Rotate(new Vector3(620f, 90f, 0f) * (dt * Mathf.Clamp01(velocity.magnitude * 0.2f)), Space.Self);
            if (left <= 0f) Burst();
        }

        void Burst()
        {
            body.gameObject.SetActive(false);
            Vector3 at = body.position + Vector3.up * 0.15f;
            effects.Explosion(body.position);
            Noise.Make(at, noiseRadius);
            Haptics.Tick(true);
            int count = Physics.OverlapSphereNonAlloc(at, radius, near, GameLayers.SoldierMask, QueryTriggerInteraction.Ignore), known = 0;
            for (int i = 0; i < count; i++)
            {
                if (!near[i].TryGetComponent(out HitArea area) || area.Owner == null || !area.Owner.Alive || System.Array.IndexOf(hurt, area.Owner, 0, known) >= 0 || known == hurt.Length) continue;
                Vector3 middle = near[i].bounds.center;
                if (Physics.Linecast(at, middle, GameLayers.WorldMask, QueryTriggerInteraction.Ignore)) continue; // cover works
                hurt[known++] = area.Owner;
                area.Owner.TakeHit(new Hit(DamageAt(Vector3.Distance(at, middle)), middle, (middle - at).normalized, false));
            }
            var player = rifle.GetComponent<PlayerHealth>();
            float far = Vector3.Distance(at, eye.position);
            if (far < radius && !Physics.Linecast(at, eye.position, GameLayers.WorldMask, QueryTriggerInteraction.Ignore)) player.TakeHit(new Hit(DamageAt(far) * 0.6f, eye.position, (eye.position - at).normalized, false));
        }

        float DamageAt(float distance) => damage * Mathf.Lerp(1f, 0.2f, Mathf.InverseLerp(1.5f, radius, distance));
    }
}
