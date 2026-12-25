using UnityEngine;

namespace Game.Weapons
{
    /// <summary>Very short phone vibration. Does nothing on a PC.</summary>
    public static class Haptics
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject vibrator, hit, kill;
        static bool ready, broken;

        static void Prepare()
        {
            ready = true;
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            broken = vibrator == null || !vibrator.Call<bool>("hasVibrator");
            if (broken) return;
            using var effect = new AndroidJavaClass("android.os.VibrationEffect");
            hit = effect.CallStatic<AndroidJavaObject>("createOneShot", 12L, 70);
            kill = effect.CallStatic<AndroidJavaObject>("createOneShot", 28L, 160);
        }

        public static void Tick(bool strong)
        {
            if (broken) return;
            try
            {
                if (!ready) Prepare();
                if (!broken) vibrator.Call("vibrate", strong ? kill : hit);
            }
            catch (AndroidJavaException error)
            {
                broken = true;
                Debug.LogWarning($"Vibration is switched off: {error.Message}");
            }
        }

        /// <summary>Naming this call makes Unity add the vibration permission to the app.</summary>
        public static void Long() => Handheld.Vibrate();
#else
        public static void Tick(bool strong) { }
        public static void Long() { }
#endif
    }
}
