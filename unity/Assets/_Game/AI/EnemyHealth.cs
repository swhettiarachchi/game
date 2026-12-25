using System;
using Game.Weapons;
using UnityEngine;

namespace Game.AI
{
    public sealed class EnemyHealth : MonoBehaviour, IDamageable, ITarget
    {
        [SerializeField] EnemySettings settings;
        [SerializeField] EnemyBody body;
        [SerializeField] Collider[] solids;

        float health;

        public bool Alive => health > 0f;
        public bool Fighting { get; set; }
        public bool Hostile { get; set; } = true;
        public float Notice { get; set; }
        public Vector3 AimPoint => transform.position + Vector3.up * (body.Low ? 0.75f : 1.2f);

        public event Action<Hit> Hurt;
        public event Action<Hit> Died;

        void Awake() => health = settings.health;
        void OnEnable() => Targets.All.Add(this);
        void OnDisable() => Targets.All.Remove(this);

        public void TakeHit(in Hit hit)
        {
            if (!Alive) return;
            health -= hit.Damage;
            if (Alive) { Hurt?.Invoke(hit); return; }
            Fighting = false;
            Notice = 0f;
            foreach (Collider solid in solids) solid.enabled = false;
            Died?.Invoke(hit);
            Targets.Fall("Guard");
        }
    }
}
