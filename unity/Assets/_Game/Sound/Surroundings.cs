using Game.Player;
using Game.Weapons;
using UnityEngine;

namespace Game.Sound
{
    /// <summary>What the player hears of the place: wind outside, machines inside, far away noises, own steps, and the heart when badly hurt.</summary>
    public sealed class Surroundings : MonoBehaviour
    {
        [SerializeField] PlayerMotor motor;
        [SerializeField] PlayerHealth health;
        [SerializeField] AudioSource wind;
        [SerializeField] AudioSource machines;
        [SerializeField] AudioSource voice;
        [SerializeField, Tooltip("Moved around the player")] AudioSource far;
        [SerializeField] AudioClip[] farAway;
        [SerializeField] AudioClip heart;
        [SerializeField] StepSounds steps;

        float inside, wanted, nextLook, nextFar, nextBeat, walked;

        void Start()
        {
            nextFar = Time.time + 9f;
            wind.Play();
            machines.Play();
            Look();
            inside = wanted;
        }

        void OnEnable() => motor.Landed += OnLanded;
        void OnDisable() => motor.Landed -= OnLanded;

        void OnLanded(float speed) => voice.PlayOneShot(steps.Pick(motor.transform.position), Mathf.Clamp01(speed * 0.12f));

        void Look()
        {
            nextLook = Time.time + 0.25f;
            Shelter.Inside = Physics.Raycast(motor.transform.position + Vector3.up * 1.9f, Vector3.up, 6f, GameLayers.WorldMask, QueryTriggerInteraction.Ignore);
            wanted = Shelter.Inside ? 1f : 0f;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            if (Time.time >= nextLook) Look();
            inside = Mathf.MoveTowards(inside, wanted, dt * 1.4f);
            float gust = 0.75f + 0.25f * Mathf.PerlinNoise(Time.time * 0.13f, 4.12f);
            wind.volume = Mathf.Lerp(0.42f, 0.07f, inside) * gust;
            machines.volume = 0.34f * inside;
            Step(dt);
            if (Time.time >= nextFar) FarAway();
            if (health.Alive && health.Part < 0.4f && Time.time >= nextBeat)
            {
                nextBeat = Time.time + Mathf.Lerp(0.62f, 0.95f, health.Part / 0.4f);
                voice.PlayOneShot(heart, 0.8f);
            }
        }

        void Step(float dt)
        {
            if (!motor.IsGrounded || motor.Current == PlayerMotor.Stance.Slide || motor.PlanarSpeed < 0.5f) { walked = Mathf.Min(walked, 0.4f); return; }
            walked += motor.PlanarSpeed * motor.Settings.bobStepsPerMetre * dt; // the same steps as the movement of the view
            if (walked < 1f) return;
            walked -= 1f;
            float loud = motor.Current == PlayerMotor.Stance.Crouch ? 0.12f : Mathf.Lerp(0.22f, 0.5f, motor.PlanarSpeed / motor.Settings.sprintSpeed);
            voice.PlayOneShot(steps.Pick(motor.transform.position), loud);
        }

        void FarAway()
        {
            nextFar = Time.time + Random.Range(14f, 32f);
            if (FightState.Active || farAway.Length == 0) return;
            Vector2 way = Random.insideUnitCircle.normalized * 60f;
            far.transform.position = motor.transform.position + new Vector3(way.x, 12f, way.y);
            far.pitch = Random.Range(0.92f, 1.06f);
            far.PlayOneShot(farAway[Random.Range(0, farAway.Length)], Mathf.Lerp(0.6f, 0.2f, inside));
        }
    }
}
