using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The one rifle of the game, for the player and every soldier (Quantum Assets, Fab). All meshes are written in the space the game code uses:
    /// barrel 3 cm under the origin, looking along z. The magazine is its own part, so it can be changed.
    /// </summary>
    public static class RifleModel
    {
        const string Source = Scans.Folder + "/fighter/SM_Rifle.fbx", Library = Scans.Folder + "/fighter/RifleParts.asset", Look = Scans.Folder + "/fighter/Rifle.mat";
        static readonly Vector3 Shift = new Vector3(0f, -0.172f, 0f);
        /// <summary>Where the right palm and the left palm hold it, and where bullets leave.</summary>
        public static readonly Vector3 Grip = new Vector3(0f, -0.150f, -0.030f), Front = new Vector3(0f, -0.068f, 0.240f), Muzzle = new Vector3(0f, -0.030f, 0.60f), Sight = new Vector3(0f, 0.037f, 0.052f);
        public static bool Ready => System.IO.File.Exists(Library);
        public static Material Material => AssetDatabase.LoadAssetAtPath<Material>(Look);
        /// <summary>Names: body, magazine (close), far, tiny.</summary>
        public static Mesh Part(string name) => AssetDatabase.LoadAllAssetsAtPath(Library).OfType<Mesh>().First(m => m.name == "Rifle " + name);

        public static void Import()
        {
            Mesh whole = AssetDatabase.LoadAssetAtPath<GameObject>(Source).GetComponentInChildren<MeshFilter>().sharedMesh;
            AssetDatabase.DeleteAsset(Library);
            AssetDatabase.CreateAsset(new Mesh { name = "Rifle" }, Library);
            Vector3[] v = whole.vertices; int[] f = whole.triangles;
            // Loose parts: points at the same place belong together
            var root = Enumerable.Range(0, v.Length).ToArray();
            int Find(int i) { while (root[i] != i) i = root[i] = root[root[i]]; return i; }
            var at = new Dictionary<Vector3Int, int>();
            for (int i = 0; i < v.Length; i++) { Vector3Int key = Vector3Int.RoundToInt(v[i] * 20000f); if (at.TryGetValue(key, out int o)) root[Find(i)] = Find(o); else at[key] = i; }
            for (int i = 0; i < f.Length; i += 3) { root[Find(f[i])] = Find(f[i + 1]); root[Find(f[i + 1])] = Find(f[i + 2]); }
            var box = new Dictionary<int, Bounds>();
            for (int i = 0; i < v.Length; i++) { int r = Find(i); if (box.TryGetValue(r, out Bounds b)) { b.Encapsulate(v[i]); box[r] = b; } else box[r] = new Bounds(v[i], Vector3.zero); }
            foreach (var p in box.OrderByDescending(p => p.Value.size.magnitude).Take(14)) Debug.Log($"[Rifle] part {p.Value.min:0.000} to {p.Value.max:0.000}");
            bool Loose(int i) { Bounds b = box[Find(i)]; return b.min.y < 0.02f && b.min.z > 0.07f && b.max.z < 0.27f; }
            int[] magazine = Faces(true), rest = Faces(false);
            int[] Faces(bool wanted) => Enumerable.Range(0, f.Length / 3).Where(t => Loose(f[t * 3]) == wanted).SelectMany(t => new[] { f[t * 3], f[t * 3 + 1], f[t * 3 + 2] }).ToArray();
            Keep("body", rest, 13500); Keep("magazine", magazine, 1500); Keep("far", f, 4000); Keep("tiny", f, 420);
            var m = Material;
            // Dark matte polymer and steel, no brown
            m.SetColor("_Tint", new Color(0.50f, 0.52f, 0.55f)); m.SetFloat("_Fade", 0.95f); m.SetFloat("_Metal", 0.35f); m.SetFloat("_Dull", 0.62f);
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssets();

            void Keep(string name, int[] faces, int most)
            {
                if (faces.Length == 0) throw new InvalidOperationException($"The rifle has no {name}");
                var used = faces.Distinct().OrderBy(i => i).ToArray(); var place = used.Select((o, n) => (o, n)).ToDictionary(p => p.o, p => p.n);
                Vector3[] normals = whole.normals; Vector4[] tangents = whole.tangents; Vector2[] uv = whole.uv;
                var cut = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, vertices = used.Select(i => v[i] + Shift).ToArray(), normals = used.Select(i => normals[i]).ToArray(), uv = used.Select(i => uv[i]).ToArray(), triangles = faces.Select(i => place[i]).ToArray() };
                if (tangents.Length > 0) cut.tangents = used.Select(i => tangents[i]).ToArray();
                Mesh light = SoldierSkins.LightTo(cut, most, "Rifle " + name);
                light.RecalculateBounds();
                AssetDatabase.AddObjectToAsset(light, Library);
                Debug.Log($"[Rifle] {name}: {light.triangles.Length / 3} triangles, {light.bounds.min:0.000} to {light.bounds.max:0.000}");
            }
        }
    }
}
