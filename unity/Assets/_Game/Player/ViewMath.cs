using UnityEngine;

namespace Game.Player
{
    /// <summary>Camera angle and interface scale for any screen shape. No Unity components, so it can be tested.</summary>
    public static class ViewMath
    {
        /// <summary>Portrait keeps the vertical angle. Landscape keeps the horizontal angle and works out the vertical one.</summary>
        public static float VerticalFieldOfView(Vector2Int screen, float portraitVertical, float landscapeHorizontal)
        {
            if (screen.x <= screen.y) return portraitVertical;
            float half = Mathf.Tan(landscapeHorizontal * 0.5f * Mathf.Deg2Rad) * screen.y / screen.x;
            return 2f * Mathf.Atan(half) * Mathf.Rad2Deg;
        }

        /// <summary>Pixels for one interface unit. Never smaller than one dp, and only a little larger on a tablet.</summary>
        public static float InterfaceScale(Vector2Int screen, float dpi)
        {
            float dp = dpi / 160f;
            return Mathf.Clamp(Mathf.Min(screen.x, screen.y) / 400f, dp, dp * 1.35f);
        }
    }
}
