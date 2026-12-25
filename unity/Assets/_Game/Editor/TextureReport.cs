using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>What the textures of each scene cost on the phone (ASTC), largest first. Budget: 350 MB.</summary>
    public static class TextureReport
    {
        public static void Write()
        {
            foreach (string scene in new[] { MapBuilder.ScenePath, BaseBuilder.ScenePath, FeelRoomBuilder.ScenePath })
            {
                var all = new List<(float mb, string text)>();
                foreach (string path in AssetDatabase.GetDependencies(scene, true))
                {
                    if (!(AssetImporter.GetAtPath(path) is TextureImporter from)) continue;
                    TextureImporterPlatformSettings phone = from.GetPlatformTextureSettings("Android");
                    TextureImporterFormat format = phone.overridden ? phone.format : from.GetAutomaticFormat("Android");
                    from.GetSourceTextureWidthAndHeight(out int w, out int h);
                    int most = phone.overridden ? phone.maxTextureSize : from.maxTextureSize;
                    float shrink = Mathf.Min(1f, most / (float)Mathf.Max(w, h));
                    string f = format.ToString();
                    float bits = f.Contains("4x4") ? 8f : f.Contains("5x5") ? 5.12f : f.Contains("6x6") ? 3.56f : f.Contains("8x8") ? 2f : f.Contains("Half") ? 64f : f.Contains("ETC2_RGB4") ? 4f : f.Contains("ETC2") ? 8f : 32f;
                    float mb = w * shrink * h * shrink * bits / 8f * (from.mipmapEnabled ? 1.333f : 1f) * (from.textureShape == TextureImporterShape.TextureCube ? 6f : 1f) / 1048576f;
                    all.Add((mb, $"{mb,6:0.0} MB  {w * shrink:0} x {h * shrink:0}  {f}  {path.Replace("Assets/_Game/", "")}"));
                }
                Debug.Log($"[Textures] {scene}: {all.Count} textures, {all.Sum(t => t.mb):0} MB\n" + string.Join("\n", all.OrderByDescending(t => t.mb).Take(22).Select(t => "[T] " + t.text)));
            }
        }
    }
}
