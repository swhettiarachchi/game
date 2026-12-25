using Game.Player;
using UnityEngine;

namespace Game.UI
{
    /// <summary>Keeps its children clear of camera cut-outs, rounded corners and the gesture bar.</summary>
    [RequireComponent(typeof(RectTransform)), DefaultExecutionOrder(-190)]
    public sealed class SafeArea : MonoBehaviour
    {
        Rect applied;

        // The safe area can change without a new screen size: landscape left to landscape right moves the camera hole.
        void Update()
        {
            if (ScreenInfo.SafeArea != applied) Apply();
        }

        public void Apply()
        {
            Vector2 screen = ScreenInfo.Size;
            if (screen.x <= 0f || screen.y <= 0f) return;
            applied = ScreenInfo.SafeArea;
            var rect = (RectTransform)transform;
            rect.anchorMin = applied.min / screen;
            rect.anchorMax = applied.max / screen;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
