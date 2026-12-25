using System;
using UnityEngine;

namespace Game.UI
{
    /// <summary>One place for portrait and another for landscape. Sizes are interface units, about one dp.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class TwoWayRect : MonoBehaviour
    {
        [Serializable]
        public struct Place
        {
            public Vector2 anchor;
            public Vector2 position;
            public Vector2 size;
        }

        [SerializeField] Place portrait;
        [SerializeField] Place landscape;

        public void Set(Place upright, Place sideways)
        {
            portrait = upright;
            landscape = sideways;
        }

        public void Apply(bool isLandscape)
        {
            Place place = isLandscape ? landscape : portrait;
            var rect = (RectTransform)transform;
            rect.anchorMin = rect.anchorMax = place.anchor;
            rect.anchoredPosition = place.position;
            rect.sizeDelta = place.size;
        }
    }
}
