using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.Art
{
    /// <summary>The graphics setting: automatic, low, medium or high. Each one is a Unity quality level with its own render pipeline asset.</summary>
    public static class GraphicsLevel
    {
        public enum Choice { Auto, Low, Medium, High }

        /// <summary>Shorter side of the picture in pixels, for low, medium and high.</summary>
        static readonly int[] Sharpness = { 540, 900, 1440 };
        static readonly int[] Rate = { 30, 60, 60 };
        const string Key = "graphics.level", LearnedKey = "graphics.learned";

        public static Choice Current => (Choice)Mathf.Clamp(PlayerPrefs.GetInt(Key, 0), 0, 3);
        /// <summary>0 low, 1 medium, 2 high.</summary>
        public static int Level => QualitySettings.GetQualityLevel();
        public static float FrameSeconds => 1f / Rate[Mathf.Clamp(Level, 0, 2)];

        public static void Save(Choice choice)
        {
            PlayerPrefs.SetInt(Key, (int)choice);
            PlayerPrefs.DeleteKey(LearnedKey);
            PlayerPrefs.Save();
            Apply();
        }

        public static void Apply() => Apply(Current == Choice.Auto ? PlayerPrefs.GetInt(LearnedKey, Guess(SystemInfo.systemMemorySize, SystemInfo.graphicsDeviceName)) : (int)Current - 1);

        public static void Apply(int level)
        {
            QualitySettings.SetQualityLevel(level, true);
            Shader.SetKeyword(GlobalKeyword.Create("SR_SIMPLE"), level == 0);
            Application.targetFrameRate = Rate[level];
        }

        /// <summary>The phone stays too slow at this level, so Auto remembers the one below.</summary>
        public static bool StepDown()
        {
            if (Current != Choice.Auto || Level == 0) return false;
            PlayerPrefs.SetInt(LearnedKey, Level - 1);
            PlayerPrefs.Save();
            Apply(Level - 1);
            return true;
        }

        /// <summary>First guess from memory and the graphics chip. ResolutionKeeper corrects a guess that was too high.</summary>
        public static int Guess(int memoryMegabytes, string chip)
        {
            foreach (string weak in new[] { "PowerVR Rogue GE", "Mali-T", "Mali-G31", "Mali-G51", "Mali-G52", "Adreno (TM) 5", "Adreno (TM) 60", "Adreno (TM) 61" })
                if (chip.Contains(weak)) return 0;
            if (memoryMegabytes < 4600) return 0;
            foreach (string strong in new[] { "Adreno (TM) 73", "Adreno (TM) 74", "Adreno (TM) 75", "Adreno (TM) 8", "Mali-G71", "Immortalis" })
                if (chip.Contains(strong) && memoryMegabytes > 7000) return 2;
            return 1;
        }

        public static float HighestScale(int level, Vector2Int screen) => Mathf.Clamp(Sharpness[level] / (float)Mathf.Min(screen.x, screen.y), 0.4f, 1f);

        public static UniversalRenderPipelineAsset Pipeline => (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
    }
}
