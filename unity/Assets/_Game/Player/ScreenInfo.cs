using UnityEngine;

namespace Game.Player
{
    /// <summary>The one place that reads the size of the screen, so tests and pictures can turn the phone.</summary>
    public static class ScreenInfo
    {
        const float FallbackDpi = 400f;

        static bool simulated;
        static Vector2Int size;
        static Rect safeArea;
        static float dpi;

        public static Vector2Int Size => simulated ? size : new Vector2Int(Screen.width, Screen.height);
        public static Rect SafeArea => simulated ? safeArea : Screen.safeArea;
        public static float Dpi => simulated ? dpi : Screen.dpi > 0f ? Screen.dpi : FallbackDpi;
        public static float PixelsPerCm => Dpi / 2.54f;
        public static bool IsLandscape => Size.x > Size.y;

        public static void Simulate(Vector2Int newSize, Rect newSafeArea, float newDpi)
        {
            simulated = true;
            size = newSize;
            safeArea = newSafeArea;
            dpi = newDpi;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void StopSimulating() => simulated = false;
    }
}
