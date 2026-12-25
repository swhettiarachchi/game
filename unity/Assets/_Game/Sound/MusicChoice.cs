using UnityEngine;

namespace Game.Sound
{
    /// <summary>The saved music setting: 0 off, 1 low, 2 full.</summary>
    public static class MusicChoice
    {
        const string Key = "music.level";
        static readonly float[] Parts = { 0f, 0.45f, 1f };
        static int level = -1;

        public static int Level
        {
            get => level < 0 ? level = Mathf.Clamp(PlayerPrefs.GetInt(Key, 2), 0, 2) : level;
            set { level = value; PlayerPrefs.SetInt(Key, value); PlayerPrefs.Save(); }
        }

        public static float Volume => Parts[Level];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() => level = -1;
    }
}
