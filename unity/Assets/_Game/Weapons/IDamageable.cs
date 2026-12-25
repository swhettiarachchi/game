using UnityEngine;

namespace Game.Weapons
{
    public readonly struct Hit
    {
        public readonly float Damage;
        public readonly Vector3 Point, Direction;
        public readonly bool Head;

        public Hit(float damage, Vector3 point, Vector3 direction, bool head)
        {
            Damage = damage; Point = point; Direction = direction; Head = head;
        }
    }

    public interface IDamageable
    {
        bool Alive { get; }
        void TakeHit(in Hit hit);
    }
}
