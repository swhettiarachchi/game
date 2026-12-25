using UnityEngine;

namespace Game.AI
{
    /// <summary>Fair shooting: how likely one bullet hits, and where a miss goes. No scene access, so it can be tested.</summary>
    public static class EnemyAim
    {
        /// <param name="shot">Number of the bullet in this burst. The first one, 0, never hits.</param>
        public static float HitChance(EnemySettings s, int shot, float distance, float targetSpeed, bool targetLow, float seenFor)
        {
            if (shot <= 0) return 0f;
            float chance = Mathf.Lerp(s.nearChance, s.farChance, Mathf.InverseLerp(5f, 45f, distance));
            chance *= Mathf.Lerp(1f, 0.45f, targetSpeed / 6.6f);
            if (targetLow) chance *= 0.8f;
            return chance * Mathf.Lerp(0.3f, 1f, seenFor / s.settleTime);
        }

        /// <summary>A point beside or above the target, far enough to miss the body and near enough to be heard.</summary>
        public static Vector3 MissPoint(Vector3 from, Vector3 target, float random, float side)
        {
            Vector3 right = Vector3.Cross(Vector3.up, target - from).normalized;
            float away = Mathf.Lerp(0.75f, 1.5f, random);
            return target + right * (side < 0.5f ? -away : away) + Vector3.up * Mathf.Lerp(0.1f, 0.7f, random);
        }
    }
}
