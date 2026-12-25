using Game.Player;
using UnityEngine;

namespace Game.Weapons
{
    /// <summary>
    /// Moves the gun: one place for portrait and one for landscape, then aim, sway, bob, sprint, kick, reload and walls on top.
    /// Runs after PlayerView, so the gun never lags behind the camera.
    /// </summary>
    [DefaultExecutionOrder(50)]
    public sealed class RifleView : MonoBehaviour
    {

        [SerializeField, Tooltip("Middle of the sight, in the space of the gun")] Vector3 sightPoint = new Vector3(0f, 0.037f, 0.052f);
        [SerializeField, Tooltip("0 main gun, 1 second gun")] int slot;
        [SerializeField] float voicePitch = 1f, voiceVolume = 0.8f;
        [SerializeField, Tooltip("Slides back with every shot. May be empty")] Transform slide;
        [SerializeField] Renderer[] parts;
        [SerializeField] Vector3 portraitPosition;
        [SerializeField] Vector3 portraitAngles;
        [SerializeField] Vector3 landscapePosition;
        [SerializeField] Vector3 landscapeAngles;
        [SerializeField, Tooltip("Metres from the eye to the sight window")] float sightDistance = 0.26f;
        [SerializeField] Rifle rifle;
        [SerializeField] PlayerMotor motor;
        [SerializeField] TouchControls controls;
        [SerializeField] Transform magazine;
        [SerializeField] Transform leftArm;
        [SerializeField] AudioSource voice;
        [SerializeField, Tooltip("The ring of the place after a shot. Each new shot starts it again")] AudioSource ring;
        [SerializeField] AudioClip[] shots;
        [SerializeField] AudioClip ringOutside, ringInside;
        [SerializeField] AudioClip dry, magazineOut, magazineIn, bolt;

        Vector3 hipPosition;
        Quaternion hipTurn;
        Vector2Int applied;
        Vector2 sway;
        float kick, kickSpeed, twist, sprint, wall, step, breath;
        int reloadSound, lastShot;

        float reloadTilt;
        bool shown = true;

        void OnEnable()
        {
            rifle.Fired += OnFired;
            rifle.DryFired += OnDry;
            rifle.ReloadStarted += OnReload;
        }

        void OnDisable()
        {
            rifle.Fired -= OnFired;
            rifle.DryFired -= OnDry;
            rifle.ReloadStarted -= OnReload;
        }

        public void Apply(bool landscape)
        {
            hipPosition = landscape ? landscapePosition : portraitPosition;
            hipTurn = Quaternion.Euler(landscape ? landscapeAngles : portraitAngles);
            transform.SetLocalPositionAndRotation(hipPosition, hipTurn);
        }

        void OnFired()
        {
            if (rifle.Slot != slot) return;
            kickSpeed += 26f;
            twist = Random.Range(-1f, 1f);
            voice.pitch = Random.Range(0.97f, 1.03f) * voicePitch;
            lastShot = (lastShot + Random.Range(1, shots.Length)) % shots.Length;
            voice.PlayOneShot(shots[lastShot], voiceVolume);
            ring.clip = Shelter.Inside ? ringInside : ringOutside;
            ring.pitch = voice.pitch;
            ring.Play();
        }

        void OnDry() { if (rifle.Slot == slot) voice.PlayOneShot(dry, 0.7f); }
        void OnReload(bool empty) => reloadSound = 0;

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            bool seen = rifle.Shown == slot;
            if (seen != shown)
            {
                shown = seen;
                foreach (Renderer part in parts) part.enabled = seen;
                if (seen) voice.PlayOneShot(magazineIn, 0.35f);
            }
            if (applied != ScreenInfo.Size)
            {
                applied = ScreenInfo.Size;
                Apply(ScreenInfo.IsLandscape);
            }
            if (dt <= 0f) return;

            float aim = Mathf.SmoothStep(0f, 1f, rifle.Aim), loose = 1f - aim * 0.85f;
            // Kick: a stiff spring, solved in small steps so it is the same at any frame rate
            for (float left = Mathf.Min(dt, 0.1f); left > 0f; left -= 0.005f)
            {
                float t = Mathf.Min(left, 0.005f);
                kickSpeed += (-420f * kick - 30f * kickSpeed) * t;
                kick += kickSpeed * t;
            }
            sway = Vector2.Lerp(sway, Vector2.ClampMagnitude(controls.LookDegrees / Mathf.Max(dt, 0.004f) * 0.012f, 3f), 1f - Mathf.Exp(-9f * dt));
            float speed = motor.IsGrounded ? motor.PlanarSpeed : 0f;
            step += speed * motor.Settings.bobStepsPerMetre * Mathf.PI * dt;
            breath += dt;
            bool running = speed > motor.Settings.walkSpeed + 0.6f && rifle.SinceShot > 0.3f && motor.Current == PlayerMotor.Stance.Stand;
            sprint = Mathf.MoveTowards(sprint, running && !rifle.Reloading ? 1f : 0f, dt * 5f);
            Transform eye = transform.parent;
            bool near = Physics.Raycast(eye.position, eye.forward, out RaycastHit hit, 0.95f, GameLayers.WorldMask, QueryTriggerInteraction.Ignore);
            wall = Mathf.MoveTowards(wall, near ? Mathf.InverseLerp(0.95f, 0.45f, hit.distance) : 0f, dt * 6f);

            Vector3 position = Vector3.Lerp(hipPosition, new Vector3(0f, 0f, sightDistance) - sightPoint, aim);
            Quaternion turn = Quaternion.Slerp(hipTurn, Quaternion.identity, aim);
            float stride = Mathf.Clamp01(speed / motor.Settings.sprintSpeed) * loose;
            position += new Vector3(Mathf.Sin(step) * 0.011f * stride, -Mathf.Abs(Mathf.Cos(step)) * 0.010f * stride + Mathf.Sin(breath * 1.7f) * 0.0012f * loose, 0f);
            position += new Vector3(-sway.x, -sway.y, 0f) * 0.004f * loose;
            position += new Vector3(0f, 0.006f * loose, -0.028f) * kick;
            turn *= Quaternion.Euler(sway.y * 0.9f * loose - kick * 2.2f * loose, -sway.x * 0.9f * loose, sway.x * 0.8f * loose + twist * kick * 0.8f);

            float s = Mathf.SmoothStep(0f, 1f, sprint);
            position += new Vector3(-0.03f, -0.035f + Mathf.Sin(step * 2f) * 0.010f, -0.02f) * s;
            turn = Quaternion.Slerp(turn, turn * Quaternion.Euler(14f, -30f + Mathf.Sin(step) * 3f, 12f), s);
            position += new Vector3(0f, -0.05f, -0.16f) * wall;
            turn *= Quaternion.Euler(22f * wall, -14f * wall, 0f);
            float away = rifle.Swapping ? Mathf.Sin(rifle.SwapPart * Mathf.PI) : 0f;
            position += new Vector3(-0.03f, -0.30f, -0.04f) * away;
            turn *= Quaternion.Euler(38f * away, -10f * away, 12f * away);
            Reload(ref position, ref turn);
            if (slide != null) slide.localPosition = new Vector3(0f, 0f, rifle.Slot != slot ? 0f : rifle.Ammo.InGun == 0 ? -0.034f : -0.034f * Mathf.Clamp01(1f - rifle.SinceShot / 0.09f));
            transform.SetLocalPositionAndRotation(position, turn);
        }

        /// <summary>Tilt, pull the magazine, push a new one in, and cock the gun when it was empty.</summary>
        void Reload(ref Vector3 position, ref Quaternion turn)
        {
            Vector3 arm = Vector3.zero, clip = Vector3.zero;
            if (!rifle.Reloading || rifle.Slot != slot)
            {
                // After a stopped reload the hand and the gun go back quickly, without a jump
                reloadTilt = Mathf.MoveTowards(reloadTilt, 0f, Time.deltaTime * 6f);
                arm = Vector3.MoveTowards(leftArm.localPosition, arm, Time.deltaTime * 2f);
                clip = Vector3.MoveTowards(magazine.localPosition, clip, Time.deltaTime * 2f);
            }
            else
            {
                float end = rifle.EmptyReload ? 0.74f : 0.94f, t = rifle.ReloadPart / end; // the rest is the bolt
                reloadTilt = Bump(rifle.ReloadPart, 0f, 0.14f, 0.86f, 1f);
                float reach = Bump(t, 0.02f, 0.16f, 0.88f, 1f), away = Bump(t, 0.20f, 0.42f, 0.50f, 0.74f);
                arm = new Vector3(0.020f, -0.105f, -0.215f) * reach + new Vector3(-0.05f, -0.26f, -0.03f) * away;
                clip = new Vector3(-0.05f, -0.26f, -0.03f) * away;
                if (reloadSound == 0 && t > 0.20f) { reloadSound = 1; voice.PlayOneShot(magazineOut, 0.7f); }
                if (reloadSound == 1 && t > 0.73f) { reloadSound = 2; voice.PlayOneShot(magazineIn, 0.8f); }
                if (t > 0.74f && t < 0.84f) position.y += 0.008f * Mathf.Sin((t - 0.74f) * 31.4f);
                if (rifle.EmptyReload && rifle.ReloadPart > 0.78f)
                {
                    if (reloadSound == 2) { reloadSound = 3; voice.PlayOneShot(bolt, 0.8f); }
                    float pull = Bump(rifle.ReloadPart, 0.78f, 0.85f, 0.87f, 0.92f);
                    position.z -= 0.022f * pull;
                    arm = Vector3.Lerp(arm, new Vector3(-0.03f, 0.07f, -0.24f), Bump(rifle.ReloadPart, 0.72f, 0.80f, 0.90f, 1f));
                }
            }
            position += new Vector3(-0.035f, -0.015f, -0.02f) * reloadTilt;
            turn *= Quaternion.Euler(-9f * reloadTilt, 7f * reloadTilt, -24f * reloadTilt);
            leftArm.localPosition = arm;
            magazine.localPosition = clip;
        }

        /// <summary>Rises from a to b, stays, falls from c to d.</summary>
        static float Bump(float t, float a, float b, float c, float d) =>
            Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, t)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(c, d, t)));
    }
}
