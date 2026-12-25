using Game.Player;
using UnityEngine;

namespace Game.UI
{
    /// <summary>Shows the floating stick under the thumb. Works for overlay and camera canvases.</summary>
    public sealed class StickView : MonoBehaviour
    {
        [SerializeField] TouchControls controls;
        [SerializeField] RectTransform ring;
        [SerializeField] RectTransform knob;
        [SerializeField] CanvasGroup group;
        [SerializeField] Canvas canvas;

        void LateUpdate()
        {
            group.alpha = Mathf.MoveTowards(group.alpha, controls.StickActive ? 1f : 0f, Time.unscaledDeltaTime * 8f);
            if (!controls.StickActive) return;
            float size = controls.StickRadiusPixels * 2f / canvas.scaleFactor;
            ring.sizeDelta = new Vector2(size, size);
            knob.sizeDelta = new Vector2(size * 0.42f, size * 0.42f);
            ring.anchoredPosition = FromCentre(controls.StickOrigin);
            knob.anchoredPosition = FromCentre(controls.StickThumb);
        }

        /// <summary>Plain arithmetic instead of a camera ray, so a moving camera can never shift the stick.</summary>
        Vector2 FromCentre(Vector2 screenPoint) => (screenPoint - (Vector2)ScreenInfo.Size * 0.5f) / canvas.scaleFactor;
    }
}
