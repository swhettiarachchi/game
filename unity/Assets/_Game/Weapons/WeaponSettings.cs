using UnityEngine;

namespace Game.Weapons
{
    [CreateAssetMenu(menuName = "Silent Radar/Weapon Settings")]
    public sealed class WeaponSettings : ScriptableObject
    {
        [Header("Rounds")]
        public int magazine = 30;
        public int spare = 150;
        public float roundsPerMinute = 680f;
        [Tooltip("Seconds, with a round still in the chamber")] public float reloadTime = 2.0f;
        [Tooltip("Seconds, when the gun is empty and must be cocked")] public float emptyReloadTime = 2.6f;

        [Header("Hits")]
        public float damage = 30f;
        public float headMultiplier = 3.4f;
        public float range = 120f;
        [Tooltip("Damage left at full range")] public float farDamage = 0.55f;
        public float noiseRadius = 70f;

        [Header("Spread, degrees")]
        public float hipSpread = 1.5f;
        public float aimSpread = 0.08f;
        public float moveSpread = 1.3f;
        public float spreadPerShot = 0.28f;
        public float spreadMax = 2.2f;
        public float spreadRecover = 6f;

        [Header("Recoil, degrees for each shot: right, up")]
        public Vector2[] pattern =
        {
            new Vector2(0.00f, 0.55f), new Vector2(0.05f, 0.60f), new Vector2(-0.08f, 0.62f), new Vector2(-0.16f, 0.55f), new Vector2(-0.20f, 0.48f),
            new Vector2(-0.10f, 0.42f), new Vector2(0.12f, 0.36f), new Vector2(0.26f, 0.30f), new Vector2(0.30f, 0.26f), new Vector2(0.20f, 0.24f),
            new Vector2(-0.05f, 0.24f), new Vector2(-0.26f, 0.22f), new Vector2(-0.30f, 0.22f), new Vector2(-0.12f, 0.20f), new Vector2(0.18f, 0.20f)
        };
        public float hipRecoil = 1.25f;
        [Tooltip("Seconds without a shot before the pattern starts again")] public float patternReset = 0.28f;

        [Header("Aiming")]
        public float aimTime = 0.18f;
        [Tooltip("1 is no zoom")] public float aimZoom = 1.35f;
        public float aimLookScale = 0.62f;
        public float aimWalkScale = 0.6f;

        public Vector2 Recoil(int shot) => pattern[shot < pattern.Length ? shot : pattern.Length - 10 + (shot - pattern.Length) % 10];
        public float DamageAt(float distance) => damage * Mathf.Lerp(1f, farDamage, Mathf.InverseLerp(range * 0.25f, range, distance));
    }
}
