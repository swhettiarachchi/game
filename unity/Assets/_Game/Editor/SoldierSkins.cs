using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.EditorTools
{
    /// <summary>Makes the downloaded bodies fit our game: lettering removed, our squad colours, small textures, light meshes.</summary>
    public static class SoldierSkins
    {
        const int Small = 1024;
        /// <summary>Triangles are halved this many times for: close, middle, far.</summary>
        public static readonly int[] Levels = { 2, 3, 4 };

        /// <summary>Areas with words or badges, in pixels from the top left of the 4096 picture, and where clean cloth is found.</summary>
        static readonly Dictionary<string, (RectInt area, Vector2Int from)[]> Words = new Dictionary<string, (RectInt, Vector2Int)[]>
        {
            ["Ch35_1001"] = new[]
            {
                (new RectInt(500, 1545, 750, 400), new Vector2Int(0, -400)),   // word on the back
                (new RectInt(415, 2725, 425, 215), new Vector2Int(545, 0)),    // word on the chest
                (new RectInt(3660, 2705, 335, 320), new Vector2Int(-330, 0))   // sleeve badge
            },
            ["Ch15_1002"] = new[] { (new RectInt(1020, 725, 170, 95), new Vector2Int(170, 0)) }
        };

        public static Material Material(string body, string textures, string set)
        {
            bool enemy = body == "Enemy";
            Texture2D colour = Picture($"{textures}/{set}_Diffuse.png", $"{SoldierImport.Folder}/{body} {set} colour.png", set, false, c =>
            {
                // Enemies: near black with almost no hue. Allies: pale grey-green.
                float grey = 0.3f * c.r + 0.59f * c.g + 0.11f * c.b;
                Color tint = enemy ? new Color(1.02f, 1f, 0.98f) * 1.15f : new Color(0.98f, 1.03f, 0.90f) * 1.10f;
                Color mixed = Color.Lerp(c, new Color(grey, grey, grey), enemy ? 0.85f : 0.4f);
                return new Color(mixed.r * tint.r, mixed.g * tint.g, mixed.b * tint.b, 1f);
            });
            Texture2D normal = Picture($"{textures}/{set}_Normal.png", $"{SoldierImport.Folder}/{body} {set} normal.png", set, true, c => c);
            string path = $"{SoldierImport.Folder}/{body} {set}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) AssetDatabase.CreateAsset(material = new Material(Shader.Find("Universal Render Pipeline/Lit")), path);
            material.SetTexture("_BaseMap", colour);
            material.SetTexture("_BumpMap", normal);
            material.EnableKeyword("_NORMALMAP");
            material.SetFloat("_Smoothness", 0.22f);
            material.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(material);
            return material;
        }

        static Texture2D Picture(string source, string target, string set, bool normal, Func<Color, Color> recolour)
        {
            var full = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
            full.LoadImage(File.ReadAllBytes(source));
            int size = full.width;
            Color32[] pixels = full.GetPixels32();
            if (Words.TryGetValue(set, out var areas))
            {
                if (size != 4096) throw new InvalidOperationException($"{source} is {size} wide; the word areas are measured on 4096");
                Color32[] clean = (Color32[])pixels.Clone();
                foreach (var (area, from) in areas)
                    for (int y = area.yMin; y < area.yMax; y++)
                        for (int x = area.xMin; x < area.xMax; x++)
                        {
                            float edge = Mathf.Min(Mathf.Min(x - area.xMin, area.xMax - 1 - x), Mathf.Min(y - area.yMin, area.yMax - 1 - y));
                            int here = (size - 1 - y) * size + x, there = (size - 1 - y - from.y) * size + x + from.x;
                            pixels[here] = Color32.Lerp(clean[here], clean[there], Mathf.Clamp01(edge / 14f));
                        }
            }
            int step = size / Small;
            var small = new Color32[Small * Small];
            for (int y = 0; y < Small; y++)
                for (int x = 0; x < Small; x++)
                {
                    int r = 0, g = 0, b = 0;
                    for (int j = 0; j < step; j++) for (int i = 0; i < step; i++) { Color32 c = pixels[(y * step + j) * size + x * step + i]; r += c.r; g += c.g; b += c.b; }
                    float n = step * step * 255f;
                    small[y * Small + x] = recolour(new Color(r / n, g / n, b / n));
                }
            UnityEngine.Object.DestroyImmediate(full);
            var result = new Texture2D(Small, Small, TextureFormat.RGB24, false);
            result.SetPixels32(small);
            byte[] png = result.EncodeToPNG();
            UnityEngine.Object.DestroyImmediate(result);
            Retry.Write(() => File.WriteAllBytes(target, png));
            AssetDatabase.ImportAsset(target);
            var importer = (TextureImporter)AssetImporter.GetAtPath(target);
            importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            importer.maxTextureSize = Small;
            importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = "Android", overridden = true, maxTextureSize = Small, format = TextureImporterFormat.ASTC_6x6 });
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(target);
        }

        /// <summary>Lets Unity simplify the body, then keeps only the vertices each level still uses.</summary>
        public static Mesh[] LightMeshes(Mesh original, string name)
        {
            Mesh work = UnityEngine.Object.Instantiate(original);
            MeshLodUtility.GenerateMeshLods(work, Levels.Max());
            if (work.lodCount <= Levels.Max()) throw new InvalidOperationException($"{name}: Unity made only {work.lodCount} levels");
            Mesh[] result = Levels.Select(level => Cut(work, level, $"{name} {level}")).ToArray();
            UnityEngine.Object.DestroyImmediate(work);
            return result;
        }

        /// <summary>One light copy with at most this many triangles, or the nearest Unity can make.</summary>
        public static Mesh LightTo(Mesh original, int most, string name)
        {
            Mesh work = UnityEngine.Object.Instantiate(original);
            MeshLodUtility.GenerateMeshLods(work, 7);
            int level = 0;
            long Count(int l) { long n = 0; for (int s = 0; s < work.subMeshCount; s++) n += work.GetIndices(s, l, true).Length / 3; return n; }
            while (level < work.lodCount - 1 && Count(level) > most) level++;
            Mesh light = Cut(work, level, name);
            UnityEngine.Object.DestroyImmediate(work);
            return light;
        }

        /// <summary>Keeps only the points one level still uses.</summary>
        static Mesh Cut(Mesh work, int level, string name)
        {
            var weights = work.boneWeights;
            Vector3[] points = work.vertices, normals = work.normals;
            Vector4[] tangents = work.tangents;
            Vector2[] uv = work.uv;
            var used = new Dictionary<int, int>();
            var order = new List<int>();
            var parts = new int[work.subMeshCount][];
            for (int s = 0; s < parts.Length; s++)
                parts[s] = work.GetIndices(s, level, true).Select(i =>
                {
                    if (!used.TryGetValue(i, out int index)) { used[i] = index = order.Count; order.Add(i); }
                    return index;
                }).ToArray();
            var mesh = new Mesh { name = name, indexFormat = order.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.vertices = order.Select(i => points[i]).ToArray();
            mesh.normals = order.Select(i => normals[i]).ToArray();
            if (tangents.Length > 0) mesh.tangents = order.Select(i => tangents[i]).ToArray();
            mesh.uv = order.Select(i => uv[i]).ToArray();
            if (weights.Length > 0) { mesh.boneWeights = order.Select(i => weights[i]).ToArray(); mesh.bindposes = work.bindposes; }
            mesh.subMeshCount = parts.Length;
            for (int s = 0; s < parts.Length; s++) mesh.SetTriangles(parts[s], s);
            if (tangents.Length == 0) mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
