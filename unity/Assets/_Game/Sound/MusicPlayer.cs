using Game.Player;
using UnityEngine;

namespace Game.Sound
{
    /// <summary>
    /// Three layers of one piece of music play in step: calm, tension and combat. The fight only changes how loud each one is, so the change is never a cut.
    /// </summary>
    public sealed class MusicPlayer : MonoBehaviour
    {
        public enum Mood { Calm, Tension, Combat }

        [SerializeField, Tooltip("Calm, tension, combat")] AudioSource[] layers;
        [SerializeField, Range(0f, 1f)] float loudness = 0.42f;
        [SerializeField, Tooltip("Seconds the combat layer stays after the last contact")] float combatStays = 5f;
        [SerializeField, Tooltip("Seconds the tension stays after the last alarm")] float tensionStays = 10f;

        // How loud each layer is in each mood
        static readonly float[,] Mix = { { 1f, 0f, 0f }, { 0.75f, 0.9f, 0f }, { 0.45f, 0.85f, 1f } };

        float fight = -100f, alarm = -100f;

        public Mood Current { get; private set; }
        public float Loudness(int layer) => layers[layer].volume;
        public bool InStep => Mathf.Abs(layers[0].timeSamples - layers[2].timeSamples) < 2048 && Mathf.Abs(layers[0].timeSamples - layers[1].timeSamples) < 2048;

        void Start()
        {
            double at = AudioSettings.dspTime + 0.4;
            foreach (AudioSource layer in layers)
            {
                layer.volume = 0f;
                layer.PlayScheduled(at);
            }
        }

        void Update()
        {
            float now = Time.time, dt = Time.unscaledDeltaTime;
            if (FightState.Active) fight = now;
            if (FightState.Active || FightState.Alert) alarm = now;
            Current = now - fight < combatStays ? Mood.Combat : now - alarm < tensionStays ? Mood.Tension : Mood.Calm;
            float whole = loudness * MusicChoice.Volume * (Time.timeScale == 0f ? 0.4f : 1f);
            for (int i = 0; i < layers.Length; i++)
            {
                float wanted = Mix[(int)Current, i] * whole;
                layers[i].volume = Mathf.MoveTowards(layers[i].volume, wanted, dt * (wanted > layers[i].volume ? 0.55f : 0.16f)); // in fast, out slowly
            }
        }
    }
}
