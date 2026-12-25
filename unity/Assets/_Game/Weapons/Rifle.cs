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
        [SerializeField, Tooltip("The second gun")] WeaponSettings second;
        [SerializeField] Transform secondMuzzle, secondEjector;
        [SerializeField, Tooltip("Seconds to put one gun away and take the other")] float swapTime = 0.5f;

        IWeaponInput input;
        float wait, bloom, sinceShot = 10f, reloadLength, reloadClock;
        int burst;
        Ammo[] ammo;
        float swapClock = 100f;
        bool triggerHeld, fireHeld, sprintAtStart, waitForSprintEnd;

        public WeaponSettings Settings => Slot == 0 ? settings : second;
        public Ammo Ammo => ammo[Slot];
        public Ammo AmmoOf(int slot) => ammo[slot];
        /// <summary>0 is the main gun, 1 the second one.</summary>
        public int Slot { get; private set; }
        /// <summary>The gun that is seen now. It changes in the middle of a swap.</summary>
        public int Shown => Swapping && swapClock < swapTime * 0.5f ? 1 - Slot : Slot;
        public bool Swapping => swapClock < swapTime;
        /// <summary>0 to 1 during a swap.</summary>
        public float SwapPart => Mathf.Clamp01(swapClock / swapTime);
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
        public float Spread => Mathf.Lerp(Settings.hipSpread + Settings.moveSpread * Mathf.Clamp01(motor.PlanarSpeed / motor.Settings.walkSpeed), Settings.aimSpread, Aim) + bloom * Mathf.Lerp(1f, 0.25f, Aim);

        public event Action Fired;
        public event Action Swapped;
        public event Action DryFired;
        public event Action Collected;
        public event Action<bool> ReloadStarted;
        /// <summary>Head, killed.</summary>
        public event Action<bool, bool> TargetHit;

        void Awake()
        {
            input = (IWeaponInput)inputSource;
            ammo = new[] { new Ammo(settings.magazine, settings.spare), new Ammo(second.magazine, second.spare) };
        }

        /// <summary>Replaces the touch controls, for tests.</summary>
        public void UseInput(IWeaponInput source) => input = source;

        /// <summary>Takes the other gun. Stops a reload.</summary>
        public void SwapTo(int slot)
        {
            if (slot < 0 || slot > 1 || slot == Slot || Swapping) return;
            Slot = slot;
            swapClock = 0f;
            reloadLength = 0f;
            Aiming = false;
            burst = 0;
            Swapped?.Invoke();
        }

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
            swapClock += dt;
            if (input.SwapTo >= 0) SwapTo(input.SwapTo);
            bloom = Mathf.MoveTowards(bloom, 0f, Settings.spreadRecover * dt);
            if (sinceShot > Settings.patternReset) burst = 0;

            UpdateReload(dt);
            MayCancelReload();
            if (input.AimPressed && !Swapping) Aiming = !Aiming;
            if (input.ReloadPressed) TryReload();
            UpdateTrigger(dt);

            Aim = Mathf.MoveTowards(Aim, Aiming && !Reloading && !Swapping && motor.Current != PlayerMotor.Stance.Vault ? 1f : 0f, dt / Settings.aimTime);
            motor.HoldSprint = Aiming || sinceShot < 0.3f;
            motor.SpeedScale = Mathf.Lerp(1f, Settings.aimWalkScale, Aim);
            view.Zoom = Mathf.Lerp(1f, Settings.aimZoom, Aim * Aim * (3f - 2f * Aim));
            controls.WeaponLookScale = Mathf.Lerp(1f, Settings.aimLookScale, Aim);
        }

        void UpdateTrigger(float dt)
        {
            bool pull = (input.Fire || AutoPull) && !Swapping && motor.Current != PlayerMotor.Stance.Vault;
            wait -= dt;
            if (!pull || Reloading)
            {
                triggerHeld = pull && triggerHeld;
                wait = Mathf.Max(wait, 0f);
                return;
            }
            if (Settings.style != FireStyle.Automatic && triggerHeld && !AutoPull) { wait = Mathf.Max(wait, 0f); return; } // one shot for each press
            if (!triggerHeld) wait = Mathf.Max(wait, 0f); // time before the press does not count, or a slow frame gives two shots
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
                wait += 60f / Settings.roundsPerMinute;
                Shoot();
                if (Settings.style != FireStyle.Automatic) break;
            }
            triggerHeld = true;
        }

        void Shoot()
        {
            Transform eye = view.transform;
            Vector2 off = UnityEngine.Random.insideUnitCircle * Spread;
            Vector3 direction = eye.rotation * Quaternion.Euler(-off.y, off.x, 0f) * Vector3.forward;
            Vector3 end = eye.position + direction * Settings.range;
            if (Physics.Raycast(eye.position, direction, out RaycastHit hit, Settings.range, GameLayers.WorldMask | GameLayers.SoldierMask, QueryTriggerInteraction.Ignore))
            {
                end = hit.point;
                if (hit.collider.gameObject.layer != GameLayers.Soldier) effects.Impact(hit);
                else
                {
                    effects.BodyHit(hit.point, direction);
                    if (hit.collider.TryGetComponent(out HitArea area) && area.Owner.Alive)
                    {
                        area.Owner.TakeHit(new Hit(Settings.DamageAt(hit.distance) * (area.Head ? Settings.headMultiplier : 1f), hit.point, direction, area.Head));
                        TargetHit?.Invoke(area.Head, !area.Owner.Alive);
                        Haptics.Tick(!area.Owner.Alive);
                    }
                }
            }
            Transform muzzle = Slot == 0 ? this.muzzle : secondMuzzle, ejector = Slot == 0 ? this.ejector : secondEjector;
            effects.Muzzle(muzzle.position, muzzle.forward, 1f);
            effects.Tracer(muzzle.position, end);
            effects.Shell(ejector.position, eye.right * UnityEngine.Random.Range(1.6f, 2.4f) + eye.up * UnityEngine.Random.Range(0.8f, 1.5f));
            Noise.Make(eye.position, Settings.noiseRadius);

            view.Kick(Settings.Recoil(burst) * Mathf.Lerp(Settings.hipRecoil, 1f, Aim));
            burst++;
            bloom = Mathf.Min(bloom + Settings.spreadPerShot, Settings.spreadMax);
            sinceShot = 0f;
            Fired?.Invoke();
        }

        /// <summary>Takes rounds from a fallen enemy.</summary>
        public void Collect(int rounds)
        {
            ammo[0].Collect(rounds); // guards carry rounds for the main gun
            Collected?.Invoke();
        }

        void TryReload()
        {
            if (Reloading || Swapping || !Ammo.CanReload) return;
            EmptyReload = Ammo.InGun == 0;
            reloadLength = EmptyReload ? Settings.emptyReloadTime : Settings.reloadTime;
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
