using UnityEngine;

namespace Game.Weapons
{
    /// <summary>One step on concrete, metal, wood, snow or rock. Never the same clip twice in a row.</summary>
    public sealed class StepSounds : MonoBehaviour
    {
        public const int Each = 4;

        [SerializeField, Tooltip("Four for each surface, in the order of SurfaceKind")] AudioClip[] clips;

        int last;

        public AudioClip Pick(Vector3 feet)
        {
            SurfaceKind kind = Physics.Raycast(feet + Vector3.up * 0.3f, Vector3.down, out RaycastHit floor, 0.8f, Player.GameLayers.WorldMask, QueryTriggerInteraction.Ignore) ? Surface.Of(floor.collider) : SurfaceKind.Concrete;
            last = (last + Random.Range(1, Each)) % Each;
            return clips[(int)kind * Each + last];
        }
    }

    /// <summary>True while the player is under a roof. Shots ring differently there.</summary>
    public static class Shelter
    {
        public static bool Inside { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clear() => Inside = false;
    }
}
