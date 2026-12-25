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
        [SerializeField, Tooltip("Off in a direction where the size is zero")] bool hideWhenEmpty;

        [SerializeField, Tooltip("Set when the player may move this. The layout fades it")] CanvasGroup fade;

        bool wasOff;

        /// <summary>Switched off by a setting, in every direction.</summary>
        public bool Off { get; set; }

        public void Set(Place upright, Place sideways)
        {
            portrait = upright;
            landscape = sideways;
            hideWhenEmpty = upright.size.x <= 0f || sideways.size.x <= 0f;
        }

        public void Apply(bool isLandscape)
        {
            Place place = isLandscape ? landscape : portrait;
            var rect = (RectTransform)transform;
            rect.anchorMin = rect.anchorMax = place.anchor;
            rect.anchoredPosition = place.position;
            rect.sizeDelta = place.size;
            if (fade != null)
            {
                HudLayout.Spot spot = HudLayout.Get(name, isLandscape);
                rect.anchoredPosition += spot.move;
                rect.localScale = new Vector3(spot.scale, spot.scale, 1f);
                fade.alpha = spot.alpha;
            }
            bool seen = place.size.x > 0f && !Off;
            if (gameObject.activeSelf != seen && (hideWhenEmpty || Off || wasOff)) gameObject.SetActive(seen);
            wasOff = Off;
        }
    }
}
