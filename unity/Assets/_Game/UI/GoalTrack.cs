using System;
using Game.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>What to do now, one step after another: bring something down, or go somewhere. Shows the progress.</summary>
    public sealed class GoalTrack : MonoBehaviour
    {
        [Serializable]
        public struct Step
        {
            public string words;
            [Tooltip("Name of what must fall. Empty: go to the place")] public string fall;
            public int count;
            public Vector3 place;
            public float reach;
        }

        [SerializeField] Transform player;
        [SerializeField] Step[] steps;
        [SerializeField] Text words, progress;
        [SerializeField] Image bar;
        [SerializeField] CanvasGroup group;

        int now, done, shown = -1;
        float farthest;

        public int Current => now;
        public bool HasPlace => now < steps.Length && string.IsNullOrEmpty(steps[now].fall);
        public Vector3 Place => steps[now].place;

        void OnEnable() => Targets.Fell += OnFell;
        void OnDisable() => Targets.Fell -= OnFell;
        void Start() => Begin();

        void OnFell(string name)
        {
            if (now >= steps.Length || steps[now].fall != name) return;
            done++;
            if (done >= steps[now].count) Next();
        }

        void Update()
        {
            if (now >= steps.Length) { group.alpha = Mathf.MoveTowards(group.alpha, 0f, Time.deltaTime); return; }
            Step step = steps[now];
            if (!HasPlace)
            {
                if (shown == done) return;
                shown = done;
                progress.text = $"{done} / {step.count}";
                bar.fillAmount = done / (float)step.count;
                return;
            }
            float distance = Vector3.Distance(player.position, step.place);
            if (distance < step.reach) { Next(); return; }
            farthest = Mathf.Max(farthest, distance);
            bar.fillAmount = 1f - (distance - step.reach) / Mathf.Max(1f, farthest - step.reach);
            int metres = Mathf.RoundToInt(distance);
            if (shown == metres) return;
            shown = metres;
            progress.text = WeaponCards.Words(metres);
        }

        void Next()
        {
            now++;
            Begin();
        }

        void Begin()
        {
            done = 0;
            shown = -1;
            farthest = 0f;
            if (now < steps.Length) words.text = steps[now].words;
        }
    }
}
