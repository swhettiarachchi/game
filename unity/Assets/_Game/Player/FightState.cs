using UnityEngine;

namespace Game.Player
{
    /// <summary>True while enemies are fighting the player. Turning the phone then pauses the game.</summary>
    public static class FightState
    {
        public static bool Active { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clear() => Active = false;
    }
}
