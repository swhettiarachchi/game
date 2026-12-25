using System;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// This PC cannot read the phone's texture format, so Unity unpacks every picture and runs out of memory.
    /// With SR_LIGHT_TESTS=1 the tests load textures at a quarter of their width. Never set for pictures that are judged, nor for a build.
    /// </summary>
    static class LightTests
    {
        [InitializeOnLoadMethod]
        static void Begin()
        {
            if (Environment.GetEnvironmentVariable("SR_LIGHT_TESTS") != "1") return;
            Shrink(0, 0);
            QualitySettings.activeQualityLevelChanged += Shrink; // the game chooses its own level when it starts
            EditorApplication.quitting += Restore; // Unity saves the settings when it closes
        }

        static void Shrink(int before, int now) => QualitySettings.globalTextureMipmapLimit = 2;

        static void Restore()
        {
            QualitySettings.activeQualityLevelChanged -= Shrink;
            int level = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++) { QualitySettings.SetQualityLevel(i, false); QualitySettings.globalTextureMipmapLimit = 0; }
            QualitySettings.SetQualityLevel(level, false);
        }
    }
}
