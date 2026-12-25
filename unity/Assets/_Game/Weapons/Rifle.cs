using System;
using Game.Player;
using UnityEngine;

namespace Game.Weapons
{
    /// <summary>Fires, aims and reloads. Knows nothing about how the gun looks: RifleView and the HUD listen.</summary>
    public sealed class Rifle : MonoBehaviour
    {
        [SerializeField] WeaponSettings settings;
        [SerializeField] MonoBehaviour inputSource;
        [SerializeField] PlayerMotor motor;
        [SerializeField] PlayerView view;
        [SerializeField] TouchControls controls;
        [SerializeField] ShotEffects effects;
        [SerializeField] Transform muzzle;
        [SerializeField] Transform ejector;

        IWeaponInput input;
        float wait, bloom, sinceShot = 10f, reloadLength, reloadClock;
        int burst;
        bool triggerHeld, fireHeld, sprintAtStart, waitForSprintEnd;

        public WeaponSettings Settings => settings;
        public Ammo Ammo { get; private set; }
        public bool Aiming { get; private set; }
        /// <summary>0 at the hip, 1 with the sight at the eye.</summary>
        public float Aim { get; private set; }
        public bool Reloading => reloadLength > 0f;
        /// <summary>0 to 1 during a reload.</summary>
        public float ReloadPart => Reloading ? reloadClock / reloadLength : 0f;
        public bool EmptyReload { get; private set; }
        /// <summary>Auto shoot holds the trigger. The fire button always works too.</summary>
        public bool AutoPull { get; set; }
        public float SinceShot => sinceShot;
        public float Spread => Mathf.Lerp(settings.hipSpread + settings.moveSpread * Mathf.Clamp01(motor.PlanarSpeed / motor.Settings.walkSpeed), settings.aimSpread, Aim) + bloom * Mathf.Lerp(1f, 0.25f, Aim);

        public event Action Fired;
        public event Action DryFired;
        public event Action Collected;
        public event Action<bool> ReloadStarted;
        /// <summary>Head, killed.</summary>
        public event Action<bool, bool> TargetHit;

        void Awake()
        {
            input = (IWeaponInput)inputSource;
            Ammo = new Ammo(settings.magazine, settings.spare);
        }

        /// <summary>Replaces the touch controls, for tests.</summary>
        public void UseInput(IWeaponInput source) => input = source;

        void OnDisable()
        {
            motor.HoldSprint = false;
            motor.SpeedScale = 1f;
            controls.WeaponLookScale = 1f;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            sinceShot += dt;
            bloom = Mathf.MoveTowards(bloom, 0f, settings.spreadRecover * dt);
            if (sinceShot > settings.patternReset) burst = 0;

            UpdateReload(dt);
            MayCancelReload();
            if (input.AimPressed) Aiming = !Aiming;
            if (input.ReloadPressed) TryReload();
            UpdateTrigger(dt);

            Aim = Mathf.MoveTowards(Aim, Aiming && !Reloading && motor.Current != PlayerMotor.Stance.Vault ? 1f : 0f, dt / settings.aimTime);
            motor.HoldSprint = Aiming || sinceShot < 0.3f;
            motor.SpeedScale = Mathf.Lerp(1f, settings.aimWalkScale, Aim);
            view.Zoom = Mathf.Lerp(1f, settings.aimZoom, Aim * Aim * (3f - 2f * Aim));
            controls.WeaponLookScale = Mathf.Lerp(1f, settings.aimLookScale, Aim);
        }

        void UpdateTrigger(float dt)
        {
            bool pull = (input.Fire || AutoPull) && motor.Current != PlayerMotor.Stance.Vault;
            wait -= dt;
            if (!pull || Reloading)
            {
                triggerHeld = pull && triggerHeld;
                wait = Mathf.Max(wait, 0f);
                return;
            }
            // More than one round can be due in a slow frame, so the rate is the same at 30 and 60 frames per second.
            for (int i = 0; i < 4 && wait <= 0f; i++)
            {
                if (!Ammo.TryFire())
                {
                    wait = 0f;
                    if (!triggerHeld) DryFired?.Invoke();
                    if (ShootingChoice.Reloading != ShootingChoice.Reload.Off) TryReload();
                    break;
                }
                wait += 60f / settings.roundsPerMinute;
                Shoot();
            }
            triggerHeld = true;
        }

        void Shoot()
        {
            Transform eye = view.transform;
            Vector2 off = UnityEngine.Random.insideUnitCircle * Spread;
            Vector3 direction = eye.rotation * Quaternion.Euler(-off.y, off.x, 0f) * Vector3.forward;
            Vector3 end = eye.position + direction * settings.range;
            if (Physics.Raycast(eye.position, direction, out RaycastHit hit, settings.range, GameLayers.WorldMask | GameLayers.SoldierMask, QueryTriggerInteraction.Ignore))
            {
                end = hit.point;
                if (hit.collider.gameObject.layer != GameLayers.Soldier) effects.Impact(hit);
                else
                {
                    effects.BodyHit(hit.point, direction);
                    if (hit.collider.TryGetComponent(out HitArea area) && area.Owner.Alive)
                    {
                        area.Owner.TakeHit(new Hit(settings.DamageAt(hit.distance) * (area.Head ? settings.headMultiplier : 1f), hit.point, direction, area.Head));
                        TargetHit?.Invoke(area.Head, !area.Owner.Alive);
                        Haptics.Tick(!area.Owner.Alive);
                    }
                }
            }
            effects.Muzzle(muzzle.position, muzzle.forward, 1f);
            effects.Tracer(muzzle.position, end);
            effects.Shell(ejector.position, eye.right * UnityEngine.Random.Range(1.6f, 2.4f) + eye.up * UnityEngine.Random.Range(0.8f, 1.5f));
            Noise.Make(eye.position, settings.noiseRadius);

            view.Kick(settings.Recoil(burst) * Mathf.Lerp(settings.hipRecoil, 1f, Aim));
            burst++;
            bloom = Mathf.Min(bloom + settings.spreadPerShot, settings.spreadMax);
            sinceShot = 0f;
            Fired?.Invoke();
        }

        /// <summary>Takes rounds from a fallen enemy.</summary>
        public void Collect(int rounds)
        {
            Ammo.Collect(rounds);
            Collected?.Invoke();
        }

        void TryReload()
        {
            if (Reloading || !Ammo.CanReload) return;
            EmptyReload = Ammo.InGun == 0;
            reloadLength = EmptyReload ? settings.emptyReloadTime : settings.reloadTime;
            reloadClock = 0f;
            sprintAtStart = motor.Sprinting;
            ReloadStarted?.Invoke(EmptyReload);
        }

        /// <summary>From auto reload. Not right after a shot, and not when the player has just stopped a reload by running.</summary>
        public void ReloadByItself()
        {
            if (!waitForSprintEnd && (Ammo.InGun == 0 || sinceShot > 1f)) TryReload();
        }

        /// <summary>A new press of the fire button or a new sprint stops a reload while there are rounds in the gun. An empty gun goes on reloading.</summary>
        void MayCancelReload()
        {
            bool pressed = input.Fire && !fireHeld, sprinting = motor.Sprinting;
            fireHeld = input.Fire;
            sprintAtStart &= sprinting;
            waitForSprintEnd &= sprinting;
            if (!Reloading || Ammo.InGun == 0 || !pressed && (!sprinting || sprintAtStart)) return;
            reloadLength = 0f;
            waitForSprintEnd = sprinting;
        }

        void UpdateReload(float dt)
        {
            if (!Reloading) return;
            reloadClock += dt;
            if (reloadClock < reloadLength) return;
            Ammo.Reload();
            reloadLength = 0f;
        }
    }
}
