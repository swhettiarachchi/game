using Game.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>Short lines that say what fell. They move up and fade.</summary>
    public sealed class KillFeed : MonoBehaviour
    {
        const float Stay = 3.2f, Fade = 0.6f, Step = 24f;

        [SerializeField] CanvasGroup[] lines;
        [SerializeField] Text[] names;

        float[] age;

        void Awake()
        {
            age = new float[lines.Length];
            for (int i = 0; i < age.Length; i++) { age[i] = 100f; lines[i].alpha = 0f; }
        }

        void OnEnable() => Targets.Fell += Add;
        void OnDisable() => Targets.Fell -= Add;

        void Add(string name)
        {
            int oldest = 0;
            for (int i = 1; i < age.Length; i++) if (age[i] > age[oldest]) oldest = i;
            age[oldest] = 0f;
            names[oldest].text = name;
        }

        void Update()
        {
            for (int i = 0; i < lines.Length; i++)
            {
                if (age[i] > Stay + Fade) { if (lines[i].alpha > 0f) lines[i].alpha = 0f; continue; }
                age[i] += Time.deltaTime;
                int newer = 0;
                for (int j = 0; j < age.Length; j++) if (age[j] < age[i]) newer++;
                var rect = (RectTransform)lines[i].transform;
                rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, new Vector2(0f, newer * Step), 1f - Mathf.Exp(-14f * Time.deltaTime));
                lines[i].alpha = Mathf.Clamp01((Stay + Fade - age[i]) / Fade);
            }
        }
    }
}
