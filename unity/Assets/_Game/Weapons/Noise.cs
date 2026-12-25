using System;
using UnityEngine;

namespace Game.Weapons
{
    /// <summary>Sounds of the player that enemies can hear.</summary>
    public static class Noise
    {
        /// <summary>Place and radius in metres.</summary>
        public static event Action<Vector3, float> Heard;

        public static void Make(Vector3 place, float radius) => Heard?.Invoke(place, radius);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clear() => Heard = null;
    }
}
