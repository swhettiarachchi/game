using Game.Player;
using UnityEngine;

namespace Game.Weapons
{
    /// <summary>
    /// Pulls the trigger when a living enemy is in the crosshair. The ray is the way of the bullet, so a wall, a friend or a body in between stops it.
    /// It only pulls the trigger: damage, spread and recoil are the same as with a finger.
    /// </summary>
    [DefaultExecutionOrder(-80)]
    public sealed class AutoShoot : MonoBehaviour
    {
        const float SteadyDegrees = 6f, SteadySpeed = 0.5f;

        [SerializeField] Rifle rifle;
        [SerializeField] PlayerMotor motor;

        readonly AutoTrigger trigger = new AutoTrigger();
        Vector3 lastForward;
        float distance;

        public float Ready => trigger.Ready;

        void OnEnable()
        {
            rifle.Fired += OnFired;
            lastForward = transform.forward;
        }

        void OnDisable()
        {
            rifle.Fired -= OnFired;
            rifle.AutoPull = false;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            WeaponSettings gun = rifle.Settings;
            bool steady = Vector3.Angle(lastForward, transform.forward) < SteadyDegrees * dt && motor.PlanarSpeed < SteadySpeed;
            lastForward = transform.forward;
            bool may = AutoTrigger.Allowed(ShootingChoice.Shoot, gun.style, rifle.Aim > 0.95f, steady, FightState.Alert || FightState.Active, ShootingChoice.WhileHidden)
                && !rifle.Reloading && !rifle.Swapping && rifle.Ammo.InGun > 0 && motor.Current != PlayerMotor.Stance.Vault && !motor.Sprinting;
            trigger.Step(dt, gun, ShootingChoice.SecondsFor(gun), may && EnemyInCrosshair(gun.autoRange), distance);
            rifle.AutoPull = trigger.Pull;
        }

        void OnFired() => trigger.Shot(rifle.Settings, distance);

        bool EnemyInCrosshair(float range)
        {
            if (!Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, range, GameLayers.WorldMask | GameLayers.SoldierMask, QueryTriggerInteraction.Ignore)) return false;
            distance = hit.distance;
            return hit.collider.gameObject.layer == GameLayers.Soldier && hit.collider.TryGetComponent(out HitArea area) && area.Owner is ITarget target && target.Alive && target.Hostile;
        }
    }
}
