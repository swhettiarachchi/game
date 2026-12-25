using System;
using UnityEngine;

namespace Game.AI
{
    /// <summary>Places behind cover, found when the map is built. Each belongs to at most one enemy at a time.</summary>
    public sealed class CoverMap : MonoBehaviour
    {
        [Serializable]
        public struct Place
        {
            public Vector3 hide;
            [Tooltip("Where he shoots from. The same point behind low cover, one step around the corner of high cover")] public Vector3 shoot;
            [Tooltip("Crouch to hide")] public bool low;
        }

        [SerializeField] Place[] places = new Place[0];
        UnityEngine.Object[] owners;

        public int Count => places.Length;
        public ref readonly Place this[int index] => ref places[index];

        void Awake() => owners = new UnityEngine.Object[places.Length];

        public bool Free(int index, UnityEngine.Object asker) => owners[index] == null || owners[index] == asker;
        public void Take(int index, UnityEngine.Object owner) => owners[index] = owner;
        public void Leave(int index, UnityEngine.Object owner) { if (index >= 0 && owners[index] == owner) owners[index] = null; }
    }
}
