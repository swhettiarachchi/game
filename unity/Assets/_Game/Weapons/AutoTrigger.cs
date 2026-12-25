using UnityEngine;

namespace Game.Weapons
{
    /// <summary>The rules of auto shoot, without a scene: when the trigger is pulled, for how long, and the rest between bursts.</summary>
    public sealed class AutoTrigger
    {
        float on, rest;
        int shots;
        bool seen;

        public bool Pull { get; private set; }
        /// <summary>0 with nobody in the crosshair, 1 when it fires.</summary>
        public float Ready { get; private set; }

        /// <summary>Does the setting allow it now? Aimed: the sight is at the eye. Noticed: a guard knows about the player.</summary>
        public static bool Allowed(ShootingChoice.Auto choice, FireStyle style, bool aimed, bool steady, bool noticed, bool whileHidden)
        {
            if (choice == ShootingChoice.Auto.Off || !noticed && !whileHidden) return false;
            if (style == FireStyle.Sniper) return aimed && steady;
            return aimed || choice == ShootingChoice.Auto.Always;
        }

        /// <summary>Call once a frame. Target: allowed, and a living enemy is in the crosshair in clear view.</summary>
        public void Step(float dt, WeaponSettings gun, float delay, bool target, float distance)
        {
            rest = Mathf.Max(0f, rest - dt);
            if (!target || distance > gun.autoRange)
            {
                seen = Pull = false;
                on = Ready = 0f;
                shots = 0;
                return;
            }
            on = seen ? on + dt : 0f;
            seen = true;
            Ready = delay <= 0f ? 1f : Mathf.Clamp01(on / delay);
            Pull = on >= delay && rest <= 0f;
        }

        /// <summary>A round left the gun. After a full burst the trigger rests.</summary>
        public void Shot(WeaponSettings gun, float distance)
        {
            int burst = gun.AutoBurst(distance);
            if (burst == 0 || ++shots < burst) return;
            shots = 0;
            rest = gun.autoPause;
            Pull = false;
        }
    }
}
