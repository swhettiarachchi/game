using Game.Player;
using UnityEngine;

namespace Game.Weapons
{
    /// <summary>
    /// Slows the camera near an enemy and pulls gently towards it, only while the player moves a thumb.
    /// Everything is measured in degrees, so portrait and landscape feel the same.
    /// </summary>
    [DefaultExecutionOrder(-90)]
    public sealed class AimAssist : MonoBehaviour
    {
        const string Key = "aim.help";
        const float Range = 60f;

        [SerializeField] TouchControls controls;
        [SerializeField] Rifle rifle;
        [SerializeField, Tooltip("Metres around the target in which help begins")] float radius = 1.5f;
        [SerializeField] float slowest = 0.5f;
        [SerializeField, Tooltip("Share of the remaining angle closed each second")] float pull = 2.4f;
        [SerializeField] float pullMax = 14f;

        ITarget seen;
        float nextLook;

        /// <summary>0 off, 1 low, 2 full.</summary>
        public static int Level
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(Key, 2), 0, 2);
            set { PlayerPrefs.SetInt(Key, value); PlayerPrefs.Save(); level = value; }
        }

        static int level = 2;

        /// <summary>How strongly the camera is slowed now, 1 is not at all.</summary>
        public float Scale { get; private set; } = 1f;

        void Awake() => level = Level;

        void OnDisable()
        {
            Scale = 1f;
            controls.HelpLookScale = 1f;
        }

        void Update()
        {
            Scale = 1f;
            float strength = level * 0.5f;
            if (strength > 0f)
            {
                if (Time.time >= nextLook)
                {
                    nextLook = Time.time + 0.08f;
                    seen = Find();
                }
                if (seen != null && seen.Alive) Help(strength);
            }
            controls.HelpLookScale = Scale;
        }

        void Help(float strength)
        {
            Vector3 to = seen.AimPoint - transform.position;
            float distance = to.magnitude, angle = Vector3.Angle(transform.forward, to), cone = Cone(distance);
            if (angle > cone) return;
            float near = 1f - angle / cone;
            Scale = Mathf.Lerp(1f, slowest, Mathf.Clamp01(near * 1.6f) * strength);
            bool active = controls.LookDegrees != Vector2.zero || controls.Move != Vector2.zero;
            if (!active || angle < 0.05f) return;
            Vector3 local = transform.InverseTransformDirection(to / distance);
            var error = new Vector2(Mathf.Atan2(local.x, local.z), Mathf.Asin(Mathf.Clamp(local.y, -1f, 1f))) * Mathf.Rad2Deg;
            Vector2 step = Vector2.ClampMagnitude(error * pull, pullMax) * (strength * near * Mathf.Lerp(0.5f, 1f, rifle.Aim) * Time.deltaTime);
            controls.AddLook(step);
        }

        float Cone(float distance) => Mathf.Clamp(Mathf.Atan2(radius, distance) * Mathf.Rad2Deg, 1.6f, 9f);

        ITarget Find()
        {
            ITarget best = null;
            float bestShare = 1f;
            for (int i = 0; i < Targets.All.Count; i++)
            {
                ITarget target = Targets.All[i];
                if (!target.Alive) continue;
                Vector3 to = target.AimPoint - transform.position;
                float distance = to.magnitude;
                if (distance > Range || distance < 0.5f) continue;
                float share = Vector3.Angle(transform.forward, to) / Cone(distance);
                if (share >= bestShare || Physics.Linecast(transform.position, target.AimPoint, GameLayers.WorldMask, QueryTriggerInteraction.Ignore)) continue;
                bestShare = share;
                best = target;
            }
            return best;
        }
    }
}
