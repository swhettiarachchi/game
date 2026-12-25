using UnityEngine;

namespace Game.Weapons
{
    /// <summary>A board in the shooting range. Falls when it has taken enough, and stands up again.</summary>
    public sealed class PracticeTarget : MonoBehaviour, IDamageable, ITarget
    {
        [SerializeField, Tooltip("The same as a guard, so the number of shots is honest")] float full = 100f;
        [SerializeField] float downFor = 2.5f;
        [SerializeField] float fallSpeed = 420f, riseSpeed = 160f;

        float health, upAt, tilt;

        public bool Alive => health > 0f;
        public bool Fighting => false;
        public bool Hostile => true;
        public float Notice => 0f;
        public Vector3 AimPoint => transform.position + Vector3.up * 1.05f;

        void Awake() => health = full;
        void OnEnable() => Targets.All.Add(this);
        void OnDisable() => Targets.All.Remove(this);

        public void TakeHit(in Hit hit)
        {
            if (!Alive) return;
            health -= hit.Damage;
            if (Alive) return;
            upAt = Time.time + downFor;
            Targets.Fall("Target");
        }

        void Update()
        {
            bool down = !Alive && Time.time < upAt;
            float wanted = down ? 86f : 0f;
            if (Mathf.Approximately(tilt, wanted)) { if (!down) health = Alive ? health : full; return; }
            tilt = Mathf.MoveTowards(tilt, wanted, (down ? fallSpeed : riseSpeed) * Time.deltaTime);
            transform.localRotation = Quaternion.Euler(tilt, 0f, 0f);
        }
    }
}
