using UnityEngine;

namespace Game.UI
{
    /// <summary>Keeps its children clear of camera cut-outs, rounded corners and the gesture bar.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeArea : MonoBehaviour
    {
        RectTransform rect;
        Rect applied;

        void Awake() => rect = (RectTransform)transform;

        void Update()
        {
            Rect safe = Screen.safeArea;
            if (safe == applied || Screen.width == 0 || Screen.height == 0) return;
            applied = safe;
            var screen = new Vector2(Screen.width, Screen.height);
            rect.anchorMin = safe.min / screen;
            rect.anchorMax = safe.max / screen;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}
