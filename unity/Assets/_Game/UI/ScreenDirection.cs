using System;
using Game.Player;
using UnityEngine;

namespace Game.UI
{
    /// <summary>
    /// Notices that the phone was turned and gives every rect its place for the new direction in the same frame.
    /// The interface then fades in, so touch areas are right at once and the change still looks smooth.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public sealed class ScreenDirection : MonoBehaviour
    {
        public const float FadeSeconds = 0.2f;

        [SerializeField] Canvas canvas;
        [SerializeField] CanvasGroup content;
        [SerializeField] SafeArea[] safeAreas;
        [SerializeField] TwoWayRect[] rects;

        Vector2Int applied;
        bool landscape;

        /// <summary>Raised when portrait becomes landscape or the other way round. True means landscape.</summary>
        public event Action<bool> Turned;

        void Awake() => ScreenChoice.Apply(ScreenChoice.Current);

        void Update()
        {
            Vector2Int size = ScreenInfo.Size;
            if (size != applied && size.x > 0 && size.y > 0) ApplySize(size);
            if (content.alpha < 1f) content.alpha = Mathf.MoveTowards(content.alpha, 1f, Mathf.Min(Time.unscaledDeltaTime, 0.08f) / FadeSeconds);
        }

        void ApplySize(Vector2Int size)
        {
            bool first = applied == Vector2Int.zero;
            bool turned = !first && landscape != ScreenInfo.IsLandscape;
            applied = size;
            landscape = ScreenInfo.IsLandscape;
            canvas.scaleFactor = ViewMath.InterfaceScale(size, ScreenInfo.Dpi);
            foreach (SafeArea area in safeAreas) area.Apply();
            foreach (TwoWayRect rect in rects) rect.Apply(landscape);
            if (!turned) return;
            content.alpha = 0f;
            Turned?.Invoke(landscape);
        }
    }
}
