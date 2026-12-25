using UnityEngine;

namespace Game.Weapons
{
    /// <summary>A collider that belongs to somebody who can be hurt.</summary>
    public sealed class HitArea : MonoBehaviour
    {
        [SerializeField] MonoBehaviour owner;
        [SerializeField] bool head;

        public IDamageable Owner => owner as IDamageable;
        public bool Head => head;
    }
}
