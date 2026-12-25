using UnityEngine;

namespace Game.Art
{
    /// <summary>
    /// Decides how sharp the picture may be. Lowers the scale when frames are late, raises it carefully when they are on time,
    /// and waits longer after a raise that failed. Pure logic, so it can be tested.
    /// </summary>
    public sealed class ResolutionKeeper
    {
        const float Window = 1f, Step = 0.05f;

        readonly float lowest, highest;
        float time, calm, patience = 6f;
        int frames;
        bool raised;

        public float Scale { get; private set; }
        /// <summary>Seconds at the lowest scale with frames still late.</summary>
        public float Struggling { get; private set; }

        public ResolutionKeeper(float lowest, float highest)
        {
            this.lowest = Mathf.Min(lowest, highest);
            this.highest = highest;
            Scale = highest;
        }

        /// <returns>True when the scale changed.</returns>
        public bool Tick(float frameSeconds, float wantedSeconds)
        {
            if (frameSeconds > 0.25f) return false; // loading or coming back to the game, not the picture
            time += frameSeconds;
            frames++;
            if (time < Window) return false;
            float late = time / frames / wantedSeconds, seconds = time;
            time = 0f;
            frames = 0;
            if (late > 1.10f)
            {
                calm = 0f;
                if (raised) patience = Mathf.Min(patience * 2f, 60f);
                raised = false;
                if (Scale <= lowest + 0.001f) { Struggling += seconds; return false; }
                Scale = Mathf.Max(lowest, Scale - Step * Mathf.Clamp(Mathf.Round(late * 2f), 1f, 3f));
                return true;
            }
            Struggling = 0f;
            calm += seconds;
            if (late > 1.03f || calm < patience || Scale >= highest - 0.001f) return false;
            calm = 0f;
            raised = true;
            Scale = Mathf.Min(highest, Scale + Step);
            return true;
        }
    }
}
