using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Brings scans from Downloads_Fab/PolyHaven into the project: maps at the right settings, one packed mask, one material each.</summary>
    public static class Scans
    {
        public const string Folder = "Assets/_Game/Art/Scans";
        static string Raw => Path.Combine(Application.dataPath, "../../Downloads_Fab/PolyHaven");

        public static Material Surface(string name, float metres)
        {
            Material m = Make(name, name, "Diffuse", "nor_gl", null, null, "arm");
            m.SetFloat("_Tile", metres);
            return m;
        }

        public static Material Model(string name, string maps = null, string rough = "_rough_2k", string metal = "_metal_2k") => Make(name, name + "/textures", (maps ?? name) + "_diff_2k", (maps ?? name) + "_nor_gl_2k", (maps ?? name) + (Find(name + "/textures", (maps ?? name) + rough) == null ? "_roughness_2k" : rough), (maps ?? name) + (Find(name + "/textures", (maps ?? name) + metal) == null ? "_metallic_2k" : metal), null);

        /// <summary>Puts a scanned model on the ground. Length is its longest side in metres.</summary>
        public static GameObject Place(Transform parent, string name, Material material, Vector3 at, Vector3 turn, float length, Func<string, bool> only = null, Material glass = null, Func<Mesh, Mesh> lighter = null)
        {
            string path = $"{Folder}/{name}/{name}.fbx";
            Copy($"{name}/{name}.fbx", path);
            var importer = (ModelImporter)AssetImporter.GetAtPath(path);
            if (importer.materialImportMode != ModelImporterMaterialImportMode.None)
            {
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.importTangents = ModelImporterTangents.CalculateMikk;
                importer.SaveAndReimport();
            }
            var holder = new GameObject(name).transform;
            holder.SetParent(parent, false);
            var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            model.transform.SetParent(holder, true);
            MeshRenderer[] parts = model.GetComponentsInChildren<MeshRenderer>();
            if (only != null)
            {
                // Some files hold several things side by side
                Debug.Log($"[MapBuilder] {name} holds: " + string.Join(", ", parts.Select(p => p.name)));
                PrefabUtility.UnpackPrefabInstance(model, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                foreach (MeshRenderer p in parts.Where(p => !only(p.name)).ToArray()) { UnityEngine.Object.DestroyImmediate(p.GetComponent<MeshFilter>()); UnityEngine.Object.DestroyImmediate(p); }
                parts = model.GetComponentsInChildren<MeshRenderer>();
            }
            if (lighter != null) foreach (MeshRenderer part in parts) part.GetComponent<MeshFilter>().sharedMesh = lighter(part.GetComponent<MeshFilter>().sharedMesh);
            foreach (MeshRenderer part in parts) part.sharedMaterials = part.sharedMaterials.Select(_ => glass != null && part.name.Contains("glass") ? glass : material).ToArray();
            Bounds b = Box(parts);
            float scale = length / Mathf.Max(b.size.x, b.size.y, b.size.z);
            model.transform.localScale *= scale;
            holder.rotation = Quaternion.Euler(turn);
            b = Box(parts);
            holder.position = at - new Vector3(b.center.x, b.min.y, b.center.z);
            Debug.Log($"[MapBuilder] scan {name}: {b.size:0.00} m, scaled {scale:0.000}, {parts.Select(p => p.GetComponent<MeshFilter>()).Sum(f => f.sharedMesh.triangles.Length / 3)} triangles");
            return holder.gameObject;
        }

        /// <summary>A light copy of a scan for things seen from afar or lying in numbers: near points are joined.</summary>
        public static Mesh Light(string name, int cells) => Light(AssetDatabase.LoadAssetAtPath<GameObject>($"{Folder}/{name}/{name}.fbx").GetComponentInChildren<MeshFilter>().sharedMesh, cells, true);

        /// <summary>All parts of a scanned model as one light mesh: longest side along x, foot at the origin.</summary>
        public static Mesh Whole(string name, int cells, Func<string, bool> only = null)
        {
            var holder = new GameObject("scan");
            try
            {
                Place(holder.transform, name, null, Vector3.zero, Vector3.zero, 1f, part => !System.Text.RegularExpressions.Regex.IsMatch(part, "_LOD[1-9]") && (only == null || only(part))); // some files hold several detail levels on top of each other
                MeshFilter[] parts = holder.GetComponentsInChildren<MeshFilter>();
                var all = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                // The second material group is a pane of glass. Clocks and kettles are better without it, a laptop needs its dark screen.
                var pieces = parts.Select(p => new CombineInstance { mesh = p.sharedMesh, transform = p.transform.localToWorldMatrix }).ToList();
                if (Panes.TryGetValue(name, out Vector2 dark))
                    pieces.AddRange(parts.Where(p => p.sharedMesh.subMeshCount > 1).Select(p => new CombineInstance { mesh = Pane(p.sharedMesh, dark), subMeshIndex = 1, transform = p.transform.localToWorldMatrix }));
                all.CombineMeshes(pieces.ToArray(), true, true);
                Mesh light = all.triangles.Length / 3 > 1500 ? Light(all, cells, false) : all;
                Vector3[] v = light.vertices, n = light.normals;
                if (light.bounds.size.z > light.bounds.size.x) for (int i = 0; i < v.Length; i++) { v[i] = new Vector3(v[i].z, v[i].y, -v[i].x); n[i] = new Vector3(n[i].z, n[i].y, -n[i].x); }
                light.vertices = v; light.RecalculateBounds();
                Bounds b = light.bounds;
                light.vertices = v.Select(p => p - new Vector3(b.center.x, b.min.y, b.center.z)).ToArray();
                light.normals = n; light.RecalculateBounds(); light.RecalculateTangents();
                Debug.Log($"[MapBuilder] {name}: {all.triangles.Length / 3} triangles, light copy {light.triangles.Length / 3}, {light.bounds.size:0.00}");
                return light;
            }
            finally { UnityEngine.Object.DestroyImmediate(holder); }
        }

        /// <summary>Scans whose glass is kept, and the plain dark spot in their picture that colours it.</summary>
        static readonly System.Collections.Generic.Dictionary<string, Vector2> Panes = new() { ["classic_laptop"] = new Vector2(0.22f, 0.54f) };

        static Mesh Pane(Mesh from, Vector2 spot)
        {
            Mesh m = UnityEngine.Object.Instantiate(from);
            Vector2[] uv = m.uv;
            foreach (int k in m.GetTriangles(1)) uv[k] = spot;
            m.uv = uv;
            return m;
        }

        /// <summary>A photographed sky as a skybox. Turn is in degrees.</summary>
        public static Material Sky(string name, float turn, Vector3 toSun = default)
        {
            string path = $"{Folder}/{name}/{name}.hdr", home = $"{Folder}/{name}/{(toSun == default ? name : name + " " + Mathf.RoundToInt(turn))}.mat";
            Copy($"{name}/{name}.hdr", path);
            var sky = AssetDatabase.LoadAssetAtPath<Material>(home);
            if (sky == null) AssetDatabase.CreateAsset(sky = new Material(Shader.Find(toSun == default ? "Skybox/Panoramic" : "SilentRadar/PhotoSky")), home);
            sky.SetVector("_Sun", toSun); sky.SetFloat("_Clear", 38f);
            sky.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(path));
            sky.SetFloat("_Rotation", Mathf.Repeat(turn, 360f)); sky.SetFloat("_Exposure", 0.62f);
            EditorUtility.SetDirty(sky);
            return sky;
        }

        public static Mesh Light(Mesh from, int cells, bool centre)
        {
            Vector3[] p = from.vertices, n = from.normals; Vector2[] uv = from.uv; int[] f = from.triangles;
            Vector3 low = from.bounds.min; float step = Mathf.Max(from.bounds.size.x, from.bounds.size.y, from.bounds.size.z) / cells;
            var index = new System.Collections.Generic.Dictionary<(int, int, int, int, int), int>();
            var at = new System.Collections.Generic.List<Vector3>(); var nn = new System.Collections.Generic.List<Vector3>(); var tt = new System.Collections.Generic.List<Vector2>(); var count = new System.Collections.Generic.List<int>();
            var map = new int[p.Length];
            // Both sides of a seam in the texture move to the same point, or the shape would open there
            var middle = new System.Collections.Generic.Dictionary<(int, int, int), (Vector3 sum, int count)>(); var cell = new System.Collections.Generic.List<(int, int, int)>();
            for (int i = 0; i < p.Length; i++)
            {
                Vector3 c = (p[i] - low) / step;
                var key = ((int)c.x, (int)c.y, (int)c.z, (int)(uv[i].x * 5f), (int)(uv[i].y * 5f));
                if (!index.TryGetValue(key, out int k)) { index[key] = k = at.Count; at.Add(Vector3.zero); cell.Add((key.Item1, key.Item2, key.Item3)); nn.Add(Vector3.zero); tt.Add(Vector2.zero); count.Add(0); }
                var here = (key.Item1, key.Item2, key.Item3); middle.TryGetValue(here, out var m0); middle[here] = (m0.sum + p[i], m0.count + 1);
                nn[k] += n[i]; tt[k] += uv[i]; count[k]++; map[i] = k;
            }
            var face = new System.Collections.Generic.List<int>();
            for (int i = 0; i < f.Length; i += 3) { int a = map[f[i]], b = map[f[i + 1]], c = map[f[i + 2]]; if (a != b && b != c && a != c) { face.Add(a); face.Add(b); face.Add(c); } }
            var m = new Mesh { name = from.name + " light", vertices = at.Select((v, i) => middle[cell[i]].sum / middle[cell[i]].count - (centre ? from.bounds.center : Vector3.zero)).ToArray(), normals = nn.Select(v => v.normalized).ToArray(), uv = tt.Select((v, i) => v / count[i]).ToArray(), triangles = face.ToArray() };
            m.RecalculateTangents(); m.RecalculateBounds();
            return m;
        }

        static Bounds Box(MeshRenderer[] parts) { Bounds b = parts[0].bounds; foreach (MeshRenderer p in parts) b.Encapsulate(p.bounds); return b; }

        static Material Make(string name, string source, string colour, string relief, string rough, string metal, string arm)
        {
            string home = $"{Folder}/{name}", path = $"{home}/{name}.mat", maskPath = $"{home}/mask.png";
            Texture2D baseMap = Map(source, colour, home, TextureImporterType.Default, true), bump = Map(source, relief, home, TextureImporterType.NormalMap, false);
            if (!File.Exists(maskPath))
            {
                Color32[] a = arm == null ? null : Read(source, arm, home), r = rough == null ? null : Read(source, rough, home), m = metal == null || Find(source, metal) == null ? null : Read(source, metal, home);
                var mask = new Texture2D(Size, Size, TextureFormat.RGBA32, false, true);
                var p = new Color32[Size * Size];
                for (int i = 0; i < p.Length; i++)
                    p[i] = a != null ? new Color32(a[i].b, a[i].r, 0, (byte)(255 - a[i].g)) : new Color32(m == null ? (byte)0 : m[i].r, 255, 0, (byte)(255 - r[i].r));
                mask.SetPixels32(p);
                File.WriteAllBytes(maskPath, mask.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(mask);
                AssetDatabase.ImportAsset(maskPath);
            }
            Settings(maskPath, TextureImporterType.Default, false, 1024);
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) AssetDatabase.CreateAsset(material = new Material(Shader.Find("SilentRadar/Scanned")), path);
            material.SetTexture("_BaseMap", baseMap);
            material.SetTexture("_BumpMap", bump);
            material.SetTexture("_MaskMap", AssetDatabase.LoadAssetAtPath<Texture2D>(maskPath));
            EditorUtility.SetDirty(material);
            return material;
        }

        const int Size = 1024;

        static string Find(string source, string file) => Directory.GetFiles(Path.Combine(Raw, source), file + ".*").FirstOrDefault(p => !p.EndsWith(".orig"));

        static Texture2D Map(string source, string file, string home, TextureImporterType type, bool colour)
        {
            string raw = Find(source, file) ?? throw new FileNotFoundException(source + "/" + file), path = $"{home}/{Path.GetFileName(raw)}";
            Copy(raw, path);
            Settings(path, type, colour, source.EndsWith("/textures") ? 1024 : 2048); // 2K for ground and walls, 1K for props
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        static void Copy(string raw, string path)
        {
            raw = Path.IsPathRooted(raw) ? raw : Path.Combine(Raw, raw);
            if (File.Exists(path) && new FileInfo(path).Length == new FileInfo(raw).Length) return;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.Copy(raw, path, true);
            AssetDatabase.ImportAsset(path);
        }

        static void Settings(string path, TextureImporterType type, bool colour, int size)
        {
            var t = (TextureImporter)AssetImporter.GetAtPath(path);
            if (t.textureType == type && t.sRGBTexture == colour && t.maxTextureSize == size && t.anisoLevel == 4) return;
            t.textureType = type; t.sRGBTexture = colour; t.maxTextureSize = size; t.anisoLevel = 4; t.mipmapEnabled = true;
            t.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = "Android", overridden = true, maxTextureSize = size, format = TextureImporterFormat.ASTC_6x6 });
            t.SaveAndReimport();
        }

        /// <summary>Reads a grey map through a render texture and removes the copy: only the packed mask stays in the project.</summary>
        static Color32[] Read(string source, string file, string home)
        {
            Texture2D map = Map(source, file, home, TextureImporterType.Default, false);
            var target = RenderTexture.GetTemporary(Size, Size, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            Graphics.Blit(map, target);
            RenderTexture.active = target;
            var copy = new Texture2D(Size, Size, TextureFormat.RGBA32, false, true);
            copy.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(target);
            Color32[] pixels = copy.GetPixels32();
            UnityEngine.Object.DestroyImmediate(copy);
            AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(map));
            return pixels;
        }

        /// <summary>The scanned height of a surface, 0 to 1.</summary>
        public static Func<float, float, float> Height(string name, float metres)
        {
            var t = new Texture2D(2, 2);
            t.LoadImage(File.ReadAllBytes(Find(name, "Displacement")));
            return (x, z) => t.GetPixelBilinear(Mathf.Repeat(x / metres, 1f), Mathf.Repeat(z / metres, 1f)).r;
        }
    }

    /// <summary>Skies are set up before their first import: compressing a 4K HDR picture takes more memory than this PC has.</summary>
    class SkyImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Scans.Folder) || !assetPath.EndsWith(".hdr")) return;
            var t = (TextureImporter)assetImporter;
            t.maxTextureSize = 4096; t.mipmapEnabled = false; t.wrapModeU = TextureWrapMode.Repeat; t.wrapModeV = TextureWrapMode.Clamp;
            t.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = "Android", overridden = true, maxTextureSize = 4096, format = TextureImporterFormat.RGB9E5 });
        }
    }
}
