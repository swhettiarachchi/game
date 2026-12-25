using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.UI
{
    /// <summary>Where the player moved the buttons. Three saved layouts, and each keeps its own places for portrait and landscape.</summary>
    public static class HudLayout
    {
        public const int Slots = 3;
        const string SlotKey = "hud.layout.slot", DataKey = "hud.layout.";

        [Serializable]
        public struct Spot
        {
            public string name;
            public bool landscape;
            public Vector2 move;
            public float scale, alpha;
        }
        [Serializable] sealed class Saved { public List<Spot> spots = new List<Spot>(); }

        static readonly Dictionary<(string, bool), Spot> spots = new Dictionary<(string, bool), Spot>();
        static int slot = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Forget() => slot = -1;

        public static int Slot
        {
            get { if (slot < 0) Load(PlayerPrefs.GetInt(SlotKey, 0)); return slot; }
            set { PlayerPrefs.SetInt(SlotKey, value); PlayerPrefs.Save(); Load(value); }
        }

        public static Spot Get(string name, bool landscape)
        {
            _ = Slot;
            return spots.TryGetValue((name, landscape), out Spot spot) ? spot : new Spot { name = name, landscape = landscape, scale = 1f, alpha = 1f };
        }

        public static void Keep(Spot spot)
        {
            _ = Slot;
            spots[(spot.name, spot.landscape)] = spot;
        }

        public static void Save()
        {
            PlayerPrefs.SetString(DataKey + Slot, JsonUtility.ToJson(new Saved { spots = new List<Spot>(spots.Values) }));
            PlayerPrefs.Save();
        }

        /// <summary>Puts one direction of this layout back as it came with the game.</summary>
        public static void Reset(bool landscape)
        {
            _ = Slot;
            foreach (var key in new List<(string, bool)>(spots.Keys)) if (key.Item2 == landscape) spots.Remove(key);
            Save();
        }

        static void Load(int number)
        {
            slot = Mathf.Clamp(number, 0, Slots - 1);
            spots.Clear();
            string text = PlayerPrefs.GetString(DataKey + slot, "");
            if (text.Length == 0) return;
            try { foreach (Spot spot in JsonUtility.FromJson<Saved>(text).spots) spots[(spot.name, spot.landscape)] = spot; }
            catch (ArgumentException) { spots.Clear(); } // a damaged save must not stop the game
        }
    }
}
