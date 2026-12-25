using Game.Player;
using Game.Weapons;
using UnityEngine;

namespace Game.AI
{
    /// <summary>One enemy bullet at a time, always a real ray: walls and friends stop it.</summary>
    public sealed class EnemyGun : MonoBehaviour
    {
        const int Mask = GameLayers.WorldMask | GameLayers.SoldierMask | GameLayers.PlayerMask;

        [SerializeField] EnemySettings settings;
        [SerializeField] Transform muzzle;
        [SerializeField] ShotEffects effects;

        public int Rounds { get; private set; }
        public bool Empty => Rounds <= 0;

        void Awake() => Refill();
        public ShotEffects Effects => effects;
        public void Refill() => Rounds = settings.magazine;

        /// <param name="eye">The ray starts here, so a gun held behind cover never shoots through it.</param>
        /// <returns>True when the player was hit.</returns>
        public bool Shoot(Vector3 eye, Vector3 target, bool meantToHit)
        {
            Rounds--;
            Vector3 aim = meantToHit ? target : EnemyAim.MissPoint(eye, target, Random.value, Random.value);
            Vector3 direction = (aim - eye).normalized, end = eye + direction * settings.range;
            bool hurt = false;
            if (Physics.Raycast(eye, direction, out RaycastHit hit, settings.range, Mask, QueryTriggerInteraction.Ignore))
            {
                end = hit.point;
                if (hit.collider.gameObject.layer == GameLayers.World) effects.Impact(hit);
                else if (hit.collider.TryGetComponent(out PlayerHealth player))
                {
                    player.TakeHit(new Hit(settings.damage, hit.point, direction, false));
                    hurt = true;
                }
            }
            effects.Muzzle(muzzle.position, direction, 1.5f);
            effects.Tracer(muzzle.position, end);
            effects.EnemyShot(muzzle.position);
            if (!hurt) effects.Pass(eye, end, target);

            return hurt;
        }
    }
}
