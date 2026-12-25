using System;
using UnityEngine;

namespace Game.Weapons
{
    /// <summary>Health that comes back after a few seconds without a hit.</summary>
    public sealed class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] float full = 100f;
        [SerializeField, Tooltip("Seconds without a hit")] float recoverDelay = 4f;
        [SerializeField, Tooltip("Points each second")] float recoverRate = 35f;

        float sinceHit = 100f;

        public float Part => Health / full;
        public float Health { get; private set; }
        public bool Alive => Health > 0f;

        /// <summary>Raised with the direction the bullet flew.</summary>
        public event Action<Vector3> Hurt;
        public event Action Died;

        void Awake() => Health = full;

        void Update()
        {
            sinceHit += Time.deltaTime;
            if (Alive && sinceHit > recoverDelay) Health = Mathf.Min(full, Health + recoverRate * Time.deltaTime);
        }

        public void TakeHit(in Hit hit)
        {
            if (!Alive) return;
            sinceHit = 0f;
            Health = Mathf.Max(0f, Health - hit.Damage);
            Hurt?.Invoke(hit.Direction);
            Haptics.Tick(true);
            if (Alive) return;
            Haptics.Long();
            Died?.Invoke();
        }
    }
}
