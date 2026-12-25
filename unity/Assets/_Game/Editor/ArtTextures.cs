using System.IO;
using Game.Mission;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.EditorTools
{
    /// <summary>Paints every texture from code: detail masks, normals, the ground mask, the sky and its reflection.</summary>
    public static class ArtTextures
    {
        public const string Folder = "Assets/_Game/Art/Generated";
        const int Size = 1024;
        static int[] shuffle;

        public static void DetailMaps(out Texture2D masks, out Texture2D normals)
        {
            string maskPath = Folder + "/Detail.png", normalPath = Folder + "/DetailNormal.png";
            if (!File.Exists(maskPath) || !File.Exists(normalPath))
            {
                Seed(412);
                var mask = new Color[Size * Size];
                var height = new float[Size * Size];
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        float u = x / (float)Size, v = y / (float)Size;
                        float blotch = Stretch(Fbm(u, v, 4, 6, 0), 1.7f);
                        float grain = Stretch(Fbm(u, v, 48, 4, 31), 1.5f);
                        float ridge = 1f - Mathf.Abs(Fbm(u, v, 7, 5, 67) * 2f - 1f) * 3f;
                        float wear = Stretch(Fbm(u + blotch * 0.03f, v, 12, 6, 97), 1.6f);
                        mask[y * Size + x] = new Color(blotch, grain, Mathf.Clamp01(ridge), wear);
                        height[y * Size + x] = blotch * 0.9f + Fbm(u, v, 20, 5, 13) * 1.2f + grain * 0.16f;
                    }
                var normal = new Color[Size * Size];
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        float dx = height[y * Size + (x + 1) % Size] - height[y * Size + (x + Size - 1) % Size];
                        float dy = height[(y + 1) % Size * Size + x] - height[(y + Size - 1) % Size * Size + x];
                        normal[y * Size + x] = new Color(0.5f - dx * 3.2f, 0.5f - dy * 3.2f, 1f, 1f);
                    }
                Save(maskPath, mask, Size, Size);
                Save(normalPath, normal, Size, Size);
            }
            masks = Import(maskPath, false, TextureWrapMode.Repeat, Size);
            normals = Import(normalPath, false, TextureWrapMode.Repeat, Size);
        }

        /// <summary>Red is cleared road, green is tyre tracks and footprints. Drawn from the map, so it always fits.</summary>
        public static Texture2D GroundMask(MapData map, Rect area)
        {
            const int width = 512, height = 1024;
            var pixels = new Color[width * height];
            float gate = map.fence.gapCentreX;
            Vector2[][] roads =
            {
                new[] { new Vector2(0f, -8f), new Vector2(-2f, 6f), new Vector2(-9f, 20f), new Vector2(gate, 33f), new Vector2(gate, 40f), new Vector2(-9f, 51f), new Vector2(-7f, 66f), new Vector2(-10f, 76f), new Vector2(-6f, 88f) },
                new[] { new Vector2(-9f, 51f), new Vector2(4f, 54f), new Vector2(10f, 67f), new Vector2(4f, 84f), new Vector2(-6f, 87f) },
                new[] { new Vector2(4f, 84f), new Vector2(16f, 87f), new Vector2(21f, 95f), new Vector2(21f, 110f) },
                new[] { new Vector2(-2f, 121f), new Vector2(0f, 134f), new Vector2(0f, 152f) }
            };
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    var p = new Vector2(area.x + (x + 0.5f) / width * area.width, area.y + (y + 0.5f) / height * area.height);
                    float near = 999f;
                    foreach (Vector2[] road in roads)
                        for (int i = 0; i < road.Length - 1; i++)
                            near = Mathf.Min(near, Distance(p, road[i], road[i + 1]));
                    float clear = Mathf.Clamp01(1.1f - near / 5.2f);
                    float landing = Vector2.Distance(p, new Vector2(map.helicopterLanding.x, map.helicopterLanding.z));
                    clear = Mathf.Max(clear, Mathf.Clamp01(1.5f - landing / map.helicopterLanding.clearRadius));
                    if (p.y > 36f && p.y < 90f && Mathf.Abs(p.x) < 34f) clear = Mathf.Max(clear, 0.34f);
                    float track = Mathf.Max(Band(near, 0.95f, 0.22f), Band(near, 2.3f, 0.22f));
                    pixels[y * width + x] = new Color(clear, track, 0f, 1f);
                }
            string path = Folder + "/GroundMask.png";
            Save(path, pixels, width, height);
            return Import(path, false, TextureWrapMode.Clamp, 1024);
        }

        public static Material Sky(Vector3 sun, bool day = false)
        {
            string path = Folder + (day ? "/DaySky.png" : "/DawnSky.png");
            var bake = new Material(Shader.Find("Hidden/SilentRadar/SkyBake"));
            bake.SetVector("_Sun", sun);
            bake.SetFloat("_Day", day ? 1f : 0f);
            int width = day ? 2048 : 4096, height = width / 4;
            var target = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(Texture2D.whiteTexture, target, bake);
            RenderTexture.active = target;
            var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            picture.Apply();
            RenderTexture.active = null;
            byte[] png = picture.EncodeToPNG();
            Retry.Write(() => File.WriteAllBytes(path, png));
            Object.DestroyImmediate(picture);
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(bake);
            Texture2D painted = Import(path, true, TextureWrapMode.Repeat, width, false);

            Material sky = ArtMaterials.Asset(day ? "Sky day" : "Sky", "SilentRadar/Sky");
            sky.SetTexture("_Sky", painted);
            sky.SetVector("_Sun", sun);
            EditorUtility.SetDirty(sky);
            return sky;
        }

        /// <summary>A small blurred copy of the sky for wet ground and metal.</summary>
        public static Cubemap Reflection(bool day = false)
        {
            var holder = new GameObject("Reflection camera");
            var camera = holder.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.cullingMask = 0;
            var cube = new Cubemap(128, TextureFormat.RGBA32, true);
            camera.RenderToCubemap(cube);
            cube.Apply(true);
            cube.SmoothEdges(2);
            Object.DestroyImmediate(holder);
            string path = Folder + (day ? "/DayReflection.asset" : "/SkyReflection.asset");
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(cube, path);
            return cube;
        }

        static float Band(float value, float centre, float width) => Mathf.Clamp01(1.3f - Mathf.Abs(value - centre) / width);
        static float Stretch(float v, float amount) => Mathf.Clamp01((v - 0.5f) * amount + 0.5f);

        static float Distance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 line = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, line) / line.sqrMagnitude);
            return Vector2.Distance(p, a + line * t);
        }

        public static void Save(string path, Color[] pixels, int width, int height)
        {
            Directory.CreateDirectory(Folder);
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels(pixels);
            byte[] png = texture.EncodeToPNG();
            Retry.Write(() => File.WriteAllBytes(path, png));
            Object.DestroyImmediate(texture);
        }

        public static Texture2D Import(string path, bool colour, TextureWrapMode wrap, int size, bool mips = true)
        {
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.sRGBTexture = colour;
            importer.wrapMode = wrap;
            importer.maxTextureSize = size;
            importer.mipmapEnabled = mips;
            importer.anisoLevel = mips ? 4 : 0;
            importer.alphaIsTransparency = false;
            importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = "Android", overridden = true, maxTextureSize = size, format = TextureImporterFormat.ASTC_6x6 });
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        public static void Seed(int seed)
        {
            var random = new System.Random(seed);
            shuffle = new int[512];
            for (int i = 0; i < 256; i++) shuffle[i] = i;
            for (int i = 255; i > 0; i--) { int j = random.Next(i + 1); (shuffle[i], shuffle[j]) = (shuffle[j], shuffle[i]); }
            for (int i = 0; i < 256; i++) shuffle[i + 256] = shuffle[i];
        }

        /// <summary>Layered noise that repeats without a seam.</summary>
        public static float Fbm(float u, float v, int cells, int octaves, int salt)
        {
            float sum = 0f, size = 0.5f, total = 0f;
            for (int o = 0; o < octaves; o++, cells *= 2, size *= 0.5f)
            {
                sum += Gradient(u * cells, v * cells, cells, salt + o * 7) * size;
                total += size;
            }
            return Mathf.Clamp01(0.5f + sum / total * 0.95f);
        }

        static float Gradient(float x, float y, int period, int salt)
        {
            int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
            float fx = x - xi, fy = y - yi, sx = fx * fx * fx * (fx * (fx * 6f - 15f) + 10f), sy = fy * fy * fy * (fy * (fy * 6f - 15f) + 10f);
            return Mathf.Lerp(Mathf.Lerp(Corner(0, 0), Corner(1, 0), sx), Mathf.Lerp(Corner(0, 1), Corner(1, 1), sx), sy);

            float Corner(int cx, int cy)
            {
                int gx = ((xi + cx) % period + period) % period, gy = ((yi + cy) % period + period) % period;
                float angle = shuffle[(shuffle[(gx + salt) & 255] + gy + (gx >> 8) * 17 + (gy >> 8) * 31) & 255] * (Mathf.PI * 2f / 256f);
                return (Mathf.Cos(angle) * (fx - cx) + Mathf.Sin(angle) * (fy - cy)) * 1.4f;
            }
        }
    }
}
