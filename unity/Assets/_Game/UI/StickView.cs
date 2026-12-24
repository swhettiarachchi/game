using Game.Player;
using UnityEngine;

namespace Game.UI
{
    /// <summary>Shows the floating stick under the thumb. The canvas must be Screen Space Overlay.</summary>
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
            ring.position = controls.StickOrigin;
            knob.position = controls.StickThumb;
        }
    }
}
