using System.Collections.Generic;
using UnityEngine;

namespace Game.Weapons
{
    /// <summary>Somebody the player may shoot at. Used by aim help and by the edge markers.</summary>
    public interface ITarget
    {
        bool Alive { get; }
        /// <summary>True while this enemy fights the player.</summary>
        bool Fighting { get; }
        /// <summary>False for somebody who surrenders. Auto shoot never fires at him.</summary>
        bool Hostile { get; }
        /// <summary>0 has seen nothing, 1 is sure. Only counted before the fight.</summary>
        float Notice { get; }
        Vector3 AimPoint { get; }
    }

    public static class Targets
    {
        public static readonly List<ITarget> All = new List<ITarget>(16);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clear() => All.Clear();
    }
}
