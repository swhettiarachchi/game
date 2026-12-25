using UnityEngine;

namespace Game.UI
{
    /// <summary>The saved setting for the direction of the screen. Upside-down portrait is always off.</summary>
    public static class ScreenChoice
    {
        public enum Mode { Auto, PortraitOnly, LandscapeOnly }

        const string Key = "screen.direction";

        public static Mode Current => (Mode)Mathf.Clamp(PlayerPrefs.GetInt(Key, 0), 0, 2);

        public static void Save(Mode mode)
        {
            PlayerPrefs.SetInt(Key, (int)mode);
            PlayerPrefs.Save();
            Apply(mode);
        }

        /// <summary>In Auto, Android's own rotation lock still decides, through the player setting "User".</summary>
        public static void Apply(Mode mode)
        {
            Screen.autorotateToPortrait = mode != Mode.LandscapeOnly;
            Screen.autorotateToLandscapeLeft = Screen.autorotateToLandscapeRight = mode != Mode.PortraitOnly;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.orientation = mode == Mode.PortraitOnly ? ScreenOrientation.Portrait : ScreenOrientation.AutoRotation;
        }
    }
}
