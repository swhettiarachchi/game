using Game.Player;
using UnityEngine;

namespace Game.Weapons
{
    /// <summary>Reloads an empty gun, or one below 30% when no enemy was in view for two seconds, as the player chose.</summary>
    public sealed class AutoReload : MonoBehaviour
    {
        const float LookEvery = 0.1f, SafeSeconds = 2f, LowPart = 0.3f, Range = 60f;

        [SerializeField] Rifle rifle;
        [SerializeField] Camera eye;

        float nextLook, unseen;

        void Update()
        {
            if (Time.time < nextLook) return;
            nextLook = Time.time + LookEvery;
            ShootingChoice.Reload choice = ShootingChoice.Reloading;
            if (choice == ShootingChoice.Reload.Off) return;
            if (rifle.Ammo.InGun == 0) { rifle.ReloadByItself(); return; }
            if (choice != ShootingChoice.Reload.WhenSafe || rifle.Ammo.InGun >= rifle.Ammo.Magazine * LowPart) { unseen = 0f; return; }
            unseen = EnemyInView() ? 0f : unseen + LookEvery;
            if (unseen >= SafeSeconds) rifle.ReloadByItself();
        }

        bool EnemyInView()
        {
            Vector3 from = eye.transform.position;
            for (int i = 0; i < Targets.All.Count; i++)
            {
                ITarget target = Targets.All[i];
                if (!target.Alive || !target.Hostile || Vector3.Distance(from, target.AimPoint) > Range) continue;
                Vector3 place = eye.WorldToViewportPoint(target.AimPoint);
                if (place.z <= 0f || place.x < 0f || place.x > 1f || place.y < 0f || place.y > 1f) continue;
                if (!Physics.Linecast(from, target.AimPoint, GameLayers.WorldMask, QueryTriggerInteraction.Ignore)) return true;
            }
            return false;
        }
    }
}
