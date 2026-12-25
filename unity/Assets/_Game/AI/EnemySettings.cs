using UnityEngine;

namespace Game.AI
{
    [CreateAssetMenu(menuName = "Silent Radar/Enemy Settings")]
    public sealed class EnemySettings : ScriptableObject
    {
        public float health = 100f;

        [Header("Senses")]
        public float sightRange = 46f;
        [Tooltip("Metres, before he knows that somebody is there")] public float calmRange = 30f;
        [Tooltip("Whole angle in degrees")] public float sightAngle = 115f;
        [Tooltip("Seconds to notice somebody close, and at the end of the range")] public float noticeNear = 0.25f, noticeFar = 1.6f;
        public float thinkInterval = 0.15f;
        [Tooltip("Seconds until a call reaches the others")] public float callDelay = 1.1f;
        [Tooltip("Seconds without contact before searching, and before giving up")] public float loseTime = 9f, searchTime = 14f;

        [Header("Shooting")]
        public float damage = 9f;
        public float range = 70f;
        public float roundsPerMinute = 520f;
        public int burstMin = 3, burstMax = 5;
        public int magazine = 24;
        public float reloadTime = 2.6f;
        [Tooltip("Seconds between standing up and the first bullet")] public float aimDelay = 0.55f;
        public float pauseMin = 0.7f, pauseMax = 1.6f;
        [Tooltip("Chance to hit at 5 m and at 45 m, before movement and time are counted")] public float nearChance = 0.55f, farChance = 0.16f;
        [Tooltip("Seconds of seeing the player until the aim is at its best")] public float settleTime = 3f;

        [Header("Movement")]
        public float turnSpeed = 340f;
        public float coverSearch = 22f;
        [Tooltip("How much he prefers a side of the player where no friend is. 0 is the shortest way")] public float flanking = 26f;
        public float closest = 8f, farthest = 34f;
        [Tooltip("Seconds in one place")] public float stayMin = 7f, stayMax = 12f;
    }
}
