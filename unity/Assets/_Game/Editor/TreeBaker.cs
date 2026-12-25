using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.EditorTools
{
    /// <summary>
    /// Turns the scanned fir (1.5 million triangles) into pictures that a phone can draw: four side views and five slices from above for each of three trees.
    /// Run the action Trees once after changing this file. Map only uses the finished picture.
    /// </summary>
    public static class TreeBaker
    {
        const string Fir = "fir_sapling_medium", Picture = Scans.Folder + "/" + Fir + "/trees.png", MaterialPath = Scans.Folder + "/" + Fir + "/Tree.mat";
        const int Size = 2048, Sides = 4, Slices = 4, Row = Size / 3, Column = 384; // each row: four sides 384 wide, then four slices, two by two, in the last quarter
        public const int Kinds = 3;
        /// <summary>Height and width in metres, as scanned.</summary>
        static readonly Vector2[] Measure = { new Vector2(8.9f, 7.0f), new Vector2(7.85f, 4.4f), new Vector2(6.0f, 4.4f) };

        public static void Bake()
        {
            var holder = new GameObject("trees");
            GameObject all = Scans.Place(holder.transform, Fir, null, Vector3.zero, Vector3.zero, 10f / 0.676f);
            MeshFilter[] parts = all.GetComponentsInChildren<MeshFilter>().OrderBy(f => f.name).ToArray();
            string raw = Path.Combine(Application.dataPath, "../../Downloads_Fab/PolyHaven", Fir, "textures", Fir);
            Texture2D bark = Load(raw + "_branches_diff_2k.png"), twig = Load(raw + "_twigs_diff_2k.png"), cut = Load(raw + "_twigs_alpha_2k.png");
            Shader shader = Shader.Find("Hidden/SilentRadar/TreeBake");
            Material wood = new Material(shader), leaf = new Material(shader);
            wood.SetTexture("_BaseMap", bark); leaf.SetTexture("_BaseMap", twig); leaf.SetTexture("_AlphaMap", cut); leaf.SetFloat("_Cut", 1f);

            var sheet = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            sheet.SetPixels32(Enumerable.Repeat(new Color32(70, 80, 78, 0), Size * Size).ToArray());
            for (int kind = 0; kind < Kinds; kind++)
            {
                Bounds b = parts[kind].GetComponent<Renderer>().bounds;
                // The trunk stands at the middle of the lowest points
                Vector3[] low = parts[kind].sharedMesh.vertices.Where((_, i) => i % 7 == 0).Select(v => parts[kind].transform.TransformPoint(v)).Where(v => v.y < b.min.y + 0.4f).ToArray();
                var foot = new Vector3(low.Average(v => v.x), b.min.y, low.Average(v => v.z));
                Matrix4x4 place = Matrix4x4.Translate(-foot) * parts[kind].transform.localToWorldMatrix;
                float tall = Measure[kind].x, wide = Measure[kind].y;
                Debug.Log($"[Trees] {parts[kind].name}: {b.size:0.00} m, foot {foot:0.00}, picture {wide} x {tall}");
                for (int side = 0; side < Sides; side++)
                    Shoot(kind, place, Quaternion.Euler(12f, side * 45f, 0f), Vector3.up * tall * 0.5f, new Vector2(wide, tall), -1f, 99f, new RectInt(side * Column, kind * Row, Column, Row));
                for (int slice = 0; slice < Slices; slice++)
                    Shoot(kind, place, Quaternion.Euler(90f, 0f, 0f), Vector3.up * tall * 0.5f, new Vector2(wide, wide), Edge(kind, slice), Edge(kind, slice + 1), Slot(kind, slice));
            }
            File.WriteAllBytes(Picture, sheet.EncodeToPNG());
            Object.DestroyImmediate(holder);
            AssetDatabase.ImportAsset(Picture);
            var t = (TextureImporter)AssetImporter.GetAtPath(Picture);
            t.maxTextureSize = 2048; t.wrapMode = TextureWrapMode.Clamp; t.mipmapEnabled = true; t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = 0.4f; t.anisoLevel = 2; t.alphaIsTransparency = false;
            t.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = "Android", overridden = true, maxTextureSize = 2048, format = TextureImporterFormat.ASTC_6x6 });
            t.SaveAndReimport();

            Texture2D Load(string path) { var p = new Texture2D(2, 2, TextureFormat.RGBA32, true); p.LoadImage(File.ReadAllBytes(path)); return p; }

            void Shoot(int kind, Matrix4x4 place, Quaternion look, Vector3 middle, Vector2 size, float from, float to, RectInt where)
            {
                const int Fine = 3;
                foreach (Material m in new[] { wood, leaf }) { m.SetFloat("_Low", from); m.SetFloat("_High", to); m.SetVector("_View", look * Vector3.forward); m.SetFloat("_Reach", Measure[kind].y * 0.5f); m.SetFloat("_Tall", Measure[kind].x); }
                var target = RenderTexture.GetTemporary(where.width * Fine, where.height * Fine, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                Matrix4x4 view = Matrix4x4.Scale(new Vector3(1f, 1f, -1f)) * Matrix4x4.TRS(middle - look * Vector3.forward * 20f, look, Vector3.one).inverse;
                var draw = new CommandBuffer();
                draw.SetRenderTarget(target);
                draw.ClearRenderTarget(true, true, new Color(0.055f, 0.075f, 0.07f, 0f));
                draw.SetViewProjectionMatrices(view, Matrix4x4.Ortho(-size.x * 0.5f, size.x * 0.5f, -size.y * 0.5f, size.y * 0.5f, 0.1f, 60f));
                for (int part = 0; part < 3; part++) draw.DrawMesh(parts[kind].sharedMesh, place, part == 1 ? leaf : wood, part, 0);
                Graphics.ExecuteCommandBuffer(draw);
                draw.Release();
                RenderTexture.active = target;
                var fine = new Texture2D(target.width, target.height, TextureFormat.RGBA32, false);
                fine.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                RenderTexture.active = null; RenderTexture.ReleaseTemporary(target);
                Color32[] p = fine.GetPixels32(); Object.DestroyImmediate(fine);
                var small = new Color32[where.width * where.height];
                for (int y = 0; y < where.height; y++)
                    for (int x = 0; x < where.width; x++)
                    {
                        int r = 0, g = 0, b = 0, n = 0;
                        for (int k = 0; k < Fine * Fine; k++) { Color32 c = p[(y * Fine + k / Fine) * where.width * Fine + x * Fine + k % Fine]; if (c.a > 127) { r += c.r; g += c.g; b += c.b; n++; } }
                        small[y * where.width + x] = n == 0 ? new Color32(70, 80, 78, 0) : new Color32((byte)(r / n), (byte)(g / n), (byte)(b / n), (byte)(n * 255 / (Fine * Fine)));
                    }
                sheet.SetPixels32(where.x, where.y, where.width, where.height, small);
            }
        }

        static float Edge(int kind, int slice) => Measure[kind].x * Mathf.Lerp(0.10f, 1f, slice / (float)Slices);
        static RectInt Slot(int kind, int slice) { const int s = 256; return new RectInt(Sides * Column + slice % 2 * s, kind * Row + slice / 2 * s, s, s); }

        public static Material Look()
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (m == null) AssetDatabase.CreateAsset(m = new Material(Shader.Find("SilentRadar/Tree")), MaterialPath);
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(Picture) ?? throw new FileNotFoundException("Run the action Trees first"));
            m.SetColor("_Tint", new Color(0.74f, 0.78f, 0.80f));
            EditorUtility.SetDirty(m);
            return m;
        }

        /// <summary>The sheets of one tree. Normals point out of the crown, so light wraps round it. The tangent keeps the way the sheet faces.</summary>
        public static Mesh Sheets(int kind, bool near)
        {
            float tall = Measure[kind].x, half = Measure[kind].y * 0.5f;
            var p = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<Vector4>(); var uv = new List<Vector2>(); var f = new List<int>();
            for (int side = 0; side < Sides; side++)
            {
                Quaternion turn = Quaternion.Euler(0f, side * 45f, 0f);
                Rect u = new Rect(side * Column / (float)Size, kind * Row / (float)Size, Column / (float)Size, Row / (float)Size);
                foreach (float x in new[] { -1f, 0f })
                    Sheet(turn * new Vector3(x * half, 0f, 0f), turn * Vector3.right * half, Vector3.up * tall, turn * Vector3.forward, new Rect(u.x + (x + 1f) * u.width * 0.5f, u.y, u.width * 0.5f, u.height));
            }
            if (near)
                for (int slice = 0; slice < Slices; slice++)
                {
                    RectInt s = Slot(kind, slice);
                    Sheet(new Vector3(-half, Mathf.Lerp(Edge(kind, slice), Edge(kind, slice + 1), 0.35f), -half), Vector3.right * half * 2f, Vector3.forward * half * 2f, Vector3.up, new Rect(s.x / (float)Size, s.y / (float)Size, s.width / (float)Size, s.height / (float)Size));
                }
            var mesh = new Mesh { name = $"Fir {kind}{(near ? " near" : "")}" };
            mesh.SetVertices(p); mesh.SetNormals(n); mesh.SetTangents(t); mesh.SetUVs(0, uv); mesh.SetTriangles(f, 0); mesh.RecalculateBounds();
            return mesh;

            void Sheet(Vector3 from, Vector3 across, Vector3 up, Vector3 facing, Rect u)
            {
                int i = p.Count;
                foreach (var (a, b) in new[] { (0f, 0f), (0f, 1f), (1f, 1f), (1f, 0f) })
                {
                    Vector3 v = from + across * a + up * b;
                    p.Add(v); n.Add((new Vector3(v.x, 0f, v.z) / half + Vector3.up * 0.55f).normalized);
                    t.Add(new Vector4(facing.x, facing.y, facing.z, 1f)); uv.Add(new Vector2(u.x + u.width * a, u.y + u.height * b));
                }
                f.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
            }
        }
    }
}
