using System;
using UnityEngine;

namespace Game.Home
{
    /// <summary>The base follows the clock of the phone: morning outside is morning in the base.</summary>
    public sealed class HomeLight : MonoBehaviour
    {
        [SerializeField] Light sun;
        [SerializeField] Light[] lamps;
        [SerializeField] float lampStrength = 16f;
        Material sky;
        float next;
        /// <summary>Pictures and tests hold the time still.</summary>
        public bool Hold { get; set; }

        void Start() { sky = new Material(RenderSettings.skybox); RenderSettings.skybox = sky; Show(DateTime.Now); }
        void OnDestroy() { if (sky != null) Destroy(sky); }
        void Update()
        {
            if (Hold || Time.unscaledTime < next) return;
            next = Time.unscaledTime + 60f;
            Show(DateTime.Now);
        }

        /// <summary>0 at night, 1 in the middle of the day.</summary>
        public static float Day(DateTime now)
        {
            float hour = now.Hour + now.Minute / 60f;
            return Mathf.Clamp01(Mathf.Min((hour - 5.5f) / 2.5f, (19.5f - hour) / 2.5f));
        }

        public void Show(DateTime now)
        {
            float day = Day(now);
            sun.intensity = 3.4f * day;
            sun.color = Color.Lerp(new Color(1f, 0.62f, 0.38f), new Color(1f, 0.93f, 0.84f), day);
            foreach (Light lamp in lamps) lamp.intensity = lampStrength * Mathf.Lerp(1f, 0.45f, day);
            float shade = Mathf.Lerp(0.8f, 1.7f, day);
            RenderSettings.ambientSkyColor = new Color(0.40f, 0.44f, 0.52f) * shade;
            RenderSettings.ambientEquatorColor = new Color(0.34f, 0.35f, 0.38f) * shade;
            RenderSettings.ambientGroundColor = new Color(0.22f, 0.20f, 0.19f) * shade;
            if (sky != null) sky.SetFloat("_Exposure", Mathf.Lerp(0.03f, 0.62f, day));
        }
    }
}
