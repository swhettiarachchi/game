using UnityEngine;

namespace Game.Weapons
{
    /// <summary>The saved shooting settings. Read every frame, so the values are kept in memory.</summary>
    public static class ShootingChoice
    {
        public enum Auto { Off, WhenAiming, Always }
        public enum Reload { Off, WhenEmpty, WhenSafe }

        const string AutoKey = "auto.shoot", LastKey = "auto.shoot.last", HiddenKey = "auto.shoot.hidden", DelayKey = "auto.shoot.delay", ReloadKey = "auto.reload", HideKey = "hide.fire";
        /// <summary>-1 is the normal delay of the weapon, 0 to 4 are tenths of a second.</summary>
        public const int NormalDelay = -1, LongestDelay = 4;

        static bool loaded, hidden, hideFire;
        static Auto shoot;
        static Reload reload;
        static int delay;

        public static Auto Shoot
        {
            get { Load(); return shoot; }
            set
            {
                Load();
                shoot = value;
                PlayerPrefs.SetInt(AutoKey, (int)value);
                if (value != Auto.Off) PlayerPrefs.SetInt(LastKey, (int)value);
                PlayerPrefs.Save();
            }
        }

        /// <summary>May also fire while no guard has noticed the player.</summary>
        public static bool WhileHidden
        {
            get { Load(); return hidden; }
            set { Load(); hidden = value; Save(HiddenKey, value ? 1 : 0); }
        }

        /// <summary>No fire button on the screen while auto shoot is on.</summary>
        public static bool HideFire
        {
            get { Load(); return hideFire; }
            set { Load(); hideFire = value; Save(HideKey, value ? 1 : 0); }
        }

        public static int Delay
        {
            get { Load(); return delay; }
            set { Load(); delay = Mathf.Clamp(value, NormalDelay, LongestDelay); Save(DelayKey, delay); }
        }

        public static Reload Reloading
        {
            get { Load(); return reload; }
            set { Load(); reload = value; Save(ReloadKey, (int)value); }
        }

        public static float SecondsFor(WeaponSettings gun) => Delay == NormalDelay ? gun.autoDelay : Delay * 0.1f;

        /// <summary>The small button on the screen: off, or back to the last choice that was on.</summary>
        public static void Switch() => Shoot = Shoot != Auto.Off ? Auto.Off : (Auto)Mathf.Clamp(PlayerPrefs.GetInt(LastKey, 1), 1, 2);

        /// <summary>Back to the normal settings.</summary>
        public static void Reset()
        {
            foreach (string key in new[] { AutoKey, LastKey, HiddenKey, DelayKey, ReloadKey, HideKey }) PlayerPrefs.DeleteKey(key);
            loaded = false;
        }

        static void Save(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }

        static void Load()
        {
            if (loaded) return;
            loaded = true;
            shoot = (Auto)Mathf.Clamp(PlayerPrefs.GetInt(AutoKey, (int)Auto.WhenAiming), 0, 2);
            hideFire = PlayerPrefs.GetInt(HideKey, 0) == 1;
            hidden = PlayerPrefs.GetInt(HiddenKey, 0) == 1;
            delay = Mathf.Clamp(PlayerPrefs.GetInt(DelayKey, NormalDelay), NormalDelay, LongestDelay);
            reload = (Reload)Mathf.Clamp(PlayerPrefs.GetInt(ReloadKey, (int)Reload.WhenEmpty), 0, 2);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() => loaded = false;
    }
}
