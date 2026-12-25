using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.EditorTools
{
    /// <summary>The 15 by 15 metre test corner of docs/REALISM_BRIEF.md. Every surface is a scan. The container, soldier, hands and rifle come when the user has chosen them.</summary>
    public static class CornerBuilder
    {
        public const string ScenePath = "Assets/_Game/Scenes/Corner.unity";
        const float Half = 7.5f, WallHigh = 3.1f;

        public static void Build()
        {
            AssetDatabase.Refresh();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var world = new GameObject("World").transform;
            Material snow = Scans.Surface("snow_02", 2f), ground = Snowy(Scans.Surface("asphalt_snow", 2f), 1f), wall = Snowy(Scans.Surface("concrete_wall_007", 2.16f), 1f);
            ground.SetColor("_Tint", new Color(0.80f, 0.84f, 0.88f)); ground.SetFloat("_Fade", 0.6f);
            wall.SetColor("_Tint", new Color(0.88f, 0.91f, 0.95f)); wall.SetFloat("_Fade", 0.45f);
            ground.EnableKeyword("_PAINTED"); ground.SetFloat("_Painted", 1f);
            wall.SetFloat("_Damp", 0.9f);

            var library = new Mesh { name = "Corner" };
            AssetDatabase.CreateAsset(library, Scans.Folder + "/CornerMeshes.asset");
            var made = new System.Collections.Generic.Dictionary<string, Mesh>();
            Show("Ground", Ground(), ground);
            Show("Back wall", Wall(new Vector3(-12f, 0f, Half), new Vector3(Half + 0.3f, 0f, Half)), wall);
            Show("Side wall", Wall(new Vector3(Half, 0f, Half + 0.3f), new Vector3(Half, 0f, -12f)), wall);

            Material crate = Snowy(Scans.Model("old_military_crate"), 0.52f), box = Snowy(Scans.Model("wooden_military_crate"), 0.62f), barrier = Snowy(Scans.Model("concrete_road_barrier_02"), 0.8f), rock = Snowy(Scans.Model("rock_09"), 0.85f), can = Snowy(Scans.Model("metal_jerrycan_green"), 0.5f);
            Material barrel = Snowy(Scans.Model("Barrel_01", "Barrel_01_explosive", "_roughness_2k", "_metallic_2k"), 0.55f), tyre = Snowy(Scans.Model("old_tyre"), 0.7f);
            barrel.SetColor("_Tint", new Color(0.36f, 0.31f, 0.30f)); barrel.SetFloat("_Fade", 0.5f);
            box.SetColor("_Tint", new Color(0.62f, 0.62f, 0.62f)); box.SetFloat("_Fade", 0.45f);
            barrel.SetFloat("_Dull", 0.45f);
            crate.SetColor("_Tint", new Color(0.52f, 0.54f, 0.54f)); crate.SetFloat("_Fade", 0.35f);
            barrier.SetColor("_Tint", new Color(0.66f, 0.69f, 0.72f)); barrier.SetFloat("_Fade", 0.6f);
            Material lamp = Snowy(Scans.Model("industrial_wall_lamp"), 0.7f), milk = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            milk.SetColor("_BaseColor", new Color(0.62f, 0.62f, 0.58f)); milk.SetFloat("_Smoothness", 0.8f); AssetDatabase.CreateAsset(milk, Scans.Folder + "/LampGlass.mat");
            foreach (float x in new[] { -3.2f, 4.9f }) Scans.Place(world, "industrial_wall_lamp", lamp, new Vector3(x, 2.25f, Half - 0.06f), new Vector3(0f, 180f, 0f), 0.43f, null, milk);
            static bool Closed(string part) => part.EndsWith("_a") && !part.Contains("cloth");
            Put("wooden_military_crate", box, 5.7f, 6.3f, 8f, 1.24f);
            Put("old_military_crate", crate, 4.3f, 6.35f, -5f, 0.95f, Closed);
            Put("old_military_crate", crate, 4.36f, 6.38f, 9f, 0.95f, Closed, default, 0.31f);
            Put("old_military_crate", crate, 5.55f, 5.35f, 21f, 0.95f, Closed);
            Put("Barrel_01", barrel, 6.75f, 4.55f, 130f, 0.88f);
            Put("Barrel_01", barrel, 6.7f, 3.55f, 20f, 0.88f, null, new Vector3(88f, 0f, 0f));
            Put("old_tyre", tyre, 3.2f, 7.05f, 14f, 0.62f, null, new Vector3(-14f, 0f, 0f));
            Put("concrete_road_barrier_02", barrier, -1.6f, 3.4f, -14f, 1.57f, cells: 48);
            Put("concrete_road_barrier_02", barrier, -3.5f, 3.75f, 171f, 1.57f, cells: 48);
            Put("metal_jerrycan_green", can, 4.65f, 5.6f, 204f, 0.5f);
            Put("rock_09", rock, -5.6f, 6.4f, 40f, 1.1f, cells: 34);
            Put("rock_09", rock, -6.5f, 5.7f, 190f, 0.6f, cells: 24);

            Rubble();
            BakedShade.Bake(world.GetComponentsInChildren<MeshFilter>().Where(f => f.name == "Ground" || f.name.EndsWith("wall")), 1.4f, 0.16f, world.GetComponentsInChildren<MeshFilter>().Where(f => f.name != "Stone"));
            Light(world);
            Soldiers.Forget();
            Transform soldier = Soldiers.Model(null, null, "Ally", "idle aiming", 0.15f, "Soldier");
            soldier.SetPositionAndRotation(new Vector3(0.9f, Lie(0.9f, 3.3f), 3.3f), Quaternion.Euler(0f, 214f, 0f));
            Transform enemy = Soldiers.Model(null, null, "Enemy", "idle crouching aiming", 0.3f, "Enemy soldier");
            enemy.SetPositionAndRotation(new Vector3(-2.7f, Lie(-2.7f, 4.6f), 4.6f), Quaternion.Euler(0f, 160f, 0f));
            Transform eye = Blockout.Group("Player eye");
            eye.SetPositionAndRotation(new Vector3(-0.4f, 1.62f, -0.6f), Quaternion.Euler(0f, 24f, 0f));
            Gear.Rifle(new Scenery(world, MapBuilder.LoadMap(), "Assets/_Game/Art/Scans/CornerHands.asset"), eye);
            Soldiers.Repose("before saving");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[MapBuilder] corner done");


            Material Snowy(Material m, float amount)
            {
                foreach (string part in new[] { "Map", "Bump", "Mask" }) m.SetTexture("_Snow" + part, snow.GetTexture(part == "Map" ? "_BaseMap" : part == "Bump" ? "_BumpMap" : "_MaskMap"));
                m.SetFloat("_Snow", amount);
                EditorUtility.SetDirty(m);
                return m;
            }

            void Show(string name, Mesh mesh, Material material)
            {
                mesh.name = name;
                AssetDatabase.AddObjectToAsset(mesh, library);
                var part = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));
                part.transform.SetParent(world, false);
                part.GetComponent<MeshFilter>().sharedMesh = mesh;
                part.GetComponent<MeshCollider>().sharedMesh = mesh;
                part.GetComponent<MeshRenderer>().sharedMaterial = material;
            }

            void Put(string name, Material material, float x, float z, float turn, float length, Func<string, bool> only = null, Vector3 lean = default, float up = 0f, int cells = 0) =>
                Scans.Place(world, name, material, new Vector3(x, Lie(x, z) - 0.06f + up, z), new Vector3(lean.x, turn, lean.z), length, only, null, cells == 0 ? null : mesh => Lighter(mesh, cells));

            Mesh Lighter(Mesh mesh, int cells)
            {
                string key = mesh.name + cells;
                if (made.TryGetValue(key, out Mesh done)) return done;
                Mesh light = Scans.Light(mesh, cells, false);
                AssetDatabase.AddObjectToAsset(light, library);
                return made[key] = light;
            }

            // Broken stone at the foot of the walls and the barriers: light copies of the scanned rock
            void Rubble()
            {
                Mesh stone = Scans.Light("rock_09", 6);
                stone.name = "Stone"; AssetDatabase.AddObjectToAsset(stone, library);
                Material grey = new Material(rock); grey.SetColor("_Tint", new Color(1.9f, 1.95f, 2f)); grey.SetFloat("_Fade", 0.85f); grey.SetFloat("_Snow", 0.5f);
                AssetDatabase.CreateAsset(grey, Scans.Folder + "/Stone.mat");
                float unit = Mathf.Max(stone.bounds.size.x, stone.bounds.size.y, stone.bounds.size.z);
                var random = new System.Random(412); float R() => (float)random.NextDouble();
                var pieces = new CombineInstance[190];
                for (int i = 0; i < pieces.Length; i++)
                {
                    float x, z, k = R();
                    if (k < 0.4f) { x = -9f + R() * 16f; z = Half - 0.05f - R() * R() * 0.9f; }
                    else if (k < 0.65f) { x = Half - 0.05f - R() * R() * 0.9f; z = -6f + R() * 13f; }
                    else if (k < 0.85f) { x = -4.6f + R() * 4.4f; z = 3f + R() * 1.2f; }
                    else { x = -5f + R() * 11f; z = -3f + R() * 9f; }
                    float size = Mathf.Lerp(0.05f, 0.30f, Mathf.Pow(R(), 3.5f));
                    pieces[i] = new CombineInstance { mesh = stone, transform = Matrix4x4.TRS(new Vector3(x, Lie(x, z) + size * 0.12f, z), Quaternion.Euler(R() * 360f, R() * 360f, R() * 360f), Vector3.one * size / unit) };
                }
                var all = new Mesh { indexFormat = IndexFormat.UInt32 }; all.CombineMeshes(pieces); all.RecalculateBounds();
                Debug.Log($"[MapBuilder] rubble {all.triangles.Length / 3} triangles");
                Show("Stone", all, grey);
            }
        }

        const string LookPath = "Assets/_Game/Settings/CornerLook.asset";

        // One pale sun from the side, neutral shade, thin haze. The sky is a real winter sunrise the user chose.
        static void Light(Transform world)
        {
            // The photographed sun stands at 0.5999 of the picture's width and 3.3 degrees high (tools/hdr-sun.js). Same direction here, but 8 degrees high, so light reaches the ground between small bumps.
            const float SunSide = -152.3f, SunInPicture = -(0.5999f - 0.5f) * 360f, High = 8f;
            Vector3 toSun = new Vector3(Mathf.Cos(SunSide * Mathf.Deg2Rad), Mathf.Tan(High * Mathf.Deg2Rad), Mathf.Sin(SunSide * Mathf.Deg2Rad)).normalized;
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.transform.rotation = Quaternion.LookRotation(-toSun);
            sun.color = new Color(1f, 0.80f, 0.60f); sun.intensity = 3.0f; sun.shadows = LightShadows.Soft;
            RenderSettings.sun = sun;
            RenderSettings.skybox = Scans.Sky("stierberg_sunrise", SunSide - SunInPicture);
            // Shade is what the photographed sky measures: blue from above, paler from the horizon, snow light from below
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.50f, 0.62f, 0.84f).gamma;
            RenderSettings.ambientEquatorColor = new Color(0.50f, 0.56f, 0.68f).gamma;
            RenderSettings.ambientGroundColor = new Color(0.40f, 0.42f, 0.49f).gamma;
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Exponential; RenderSettings.fogDensity = 0.007f; RenderSettings.fogColor = new Color(0.70f, 0.78f, 0.88f);

            AssetDatabase.DeleteAsset(LookPath);
            var look = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(look, LookPath);
            Add<Tonemapping>().mode.Override(TonemappingMode.ACES);
            Bloom bloom = Add<Bloom>(); bloom.threshold.Override(1.1f); bloom.intensity.Override(0.18f);
            ColorAdjustments grade = Add<ColorAdjustments>(); grade.postExposure.Override(0.55f); grade.contrast.Override(6f); grade.saturation.Override(-12f);
            FilmGrain grain = Add<FilmGrain>(); grain.type.Override(FilmGrainLookup.Thin1); grain.intensity.Override(0.22f);
            Vignette edge = Add<Vignette>(); edge.intensity.Override(0.16f);
            EditorUtility.SetDirty(look);
            var volume = new GameObject("Film look").AddComponent<Volume>();
            volume.isGlobal = true; volume.sharedProfile = look;

            T Add<T>() where T : VolumeComponent { T part = look.Add<T>(); AssetDatabase.AddObjectToAsset(part, look); return part; }
        }

        static float Noise(float x, float z, float size) => Mathf.PerlinNoise(x / size + 31.7f, z / size + 12.3f) - 0.5f;

        // Where people and wheels have pressed the snow away: a bent path to the crates
        static float Trodden(float x, float z)
        {
            float middle = 0.6f + Mathf.Sin(z * 0.45f) * 0.9f + Mathf.Max(0f, z - 2f) * 0.55f;
            return Mathf.Clamp01(1.35f - Mathf.Abs(x - middle + Noise(x, z, 1.1f) * 1.5f + Noise(x, z, 0.35f) * 0.7f) / 0.95f);
        }

        // Wind leaves snow against walls and things
        static float Drift(float x, float z)
        {
            float toWall = Mathf.Min(Half - x, Half - z);
            float d = Mathf.Exp(-Mathf.Max(0f, toWall) / 0.55f) * (0.20f + Noise(x, z, 1.7f) * 0.24f);
            foreach (var (bx, bz, r) in new[] { (-1.6f, 3.4f, 0.9f), (-3.5f, 3.75f, 0.9f), (3.6f, 5.9f, 0.8f), (5.9f, 4f, 0.8f), (-5.6f, 6.4f, 0.8f) })
                d += 0.11f * Mathf.Exp(-Mathf.Pow(new Vector2(x - bx, z - bz).magnitude / r, 4f));
            return d;
        }

        static float Lie(float x, float z) => Noise(x, z, 5f) * 0.22f + Noise(x, z, 1.4f) * 0.05f + Drift(x, z) - Trodden(x, z) * 0.07f;

        static Mesh Ground()
        {
            Func<float, float, float> scan = Scans.Height("snow_02", 2f);
            const int n = 170; const float size = 24f;
            var at = new Vector3[(n + 1) * (n + 1)]; var uv = new Vector2[at.Length]; var paint = new Color[at.Length]; var face = new int[n * n * 6];
            for (int j = 0, v = 0; j <= n; j++)
                for (int i = 0; i <= n; i++, v++)
                {
                    float x = -size / 2f - 2f + size * i / n, z = -size / 2f - 2f + size * j / n;
                    at[v] = new Vector3(x, Lie(x, z) + (scan(x, z) - 0.5f) * 0.06f, z);
                    uv[v] = new Vector2(x, z);
                    float toWall = Mathf.Min(Mathf.Abs(Half - x), Mathf.Abs(Half - z));
                    paint[v] = new Color(1f - Trodden(x, z) * 0.95f, 0f, 0f, Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(toWall / 0.7f)));
                }
            for (int j = 0, f = 0; j < n; j++)
                for (int i = 0; i < n; i++, f += 6)
                {
                    int a = j * (n + 1) + i;
                    face[f] = a; face[f + 1] = face[f + 4] = a + n + 1; face[f + 2] = face[f + 3] = a + 1; face[f + 5] = a + n + 2;
                }
            return Finish(at, uv, paint, face);
        }

        // Cast slabs: a worn, slightly uneven outline carrying the scanned concrete, with a rounded top where snow lies
        static Mesh Wall(Vector3 from, Vector3 to)
        {
            Vector3 along = (to - from).normalized, back = Vector3.Cross(along, Vector3.up); float length = Vector3.Distance(from, to);
            if (Vector3.Dot(back, from + to) < 0f) back = -back;
            Func<float, float, float> scan = Scans.Height("concrete_wall_007", 2.16f);
            var profile = new (float y, float d)[26];
            for (int i = 0; i < 20; i++) profile[i] = (-0.3f + (WallHigh + 0.24f) * i / 19f, 0f);
            profile[20] = (WallHigh - 0.02f, 0.015f); profile[21] = (WallHigh, 0.05f); profile[22] = (WallHigh + 0.005f, 0.15f); profile[23] = (WallHigh, 0.25f); profile[24] = (WallHigh - 0.05f, 0.3f); profile[25] = (0f, 0.3f);
            int n = Mathf.CeilToInt(length / 0.12f), rows = profile.Length;
            var at = new Vector3[(n + 1) * rows]; var uv = new Vector2[at.Length]; var paint = new Color[at.Length]; var face = new int[n * (rows - 1) * 6];
            for (int i = 0, v = 0; i <= n; i++)
            {
                float s = length * i / n, walk = 0f, joint = Mathf.Abs(Mathf.Repeat(s + 1.2f, 2.4f) - 1.2f), groove = joint < 0.07f ? 0.03f : 0f;
                for (int r = 0; r < rows; r++, v++)
                {
                    if (r > 0) walk += new Vector2(profile[r].y - profile[r - 1].y, profile[r].d - profile[r - 1].d).magnitude;
                    float chip = r >= 19 && r <= 22 ? Mathf.Max(0f, Noise(s, 3f, 0.35f) - 0.12f) * 0.16f : 0f;
                    at[v] = from + along * s + Vector3.up * (profile[r].y - chip) + back * (profile[r].d + groove + chip - (scan(s, walk) - 0.5f) * 0.012f);
                    uv[v] = new Vector2(s, walk);
                    paint[v] = new Color(1f, 1f, 1f, (joint < 0.07f ? 0.6f : 1f) * Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(profile[r].y / 0.6f)));
                }
            }
            for (int i = 0, f = 0; i < n; i++)
                for (int r = 0; r < rows - 1; r++, f += 6)
                {
                    int a = i * rows + r;
                    face[f] = a; face[f + 1] = face[f + 4] = a + 1; face[f + 2] = face[f + 3] = a + rows; face[f + 5] = a + rows + 1;
                }
            Mesh m = Finish(at, uv, paint, face);
            if (Vector3.Dot(m.normals[rows / 3], back) > 0f) { Array.Reverse(face); m = Finish(at, uv, paint, face); }
            return m;
        }

        static Mesh Finish(Vector3[] at, Vector2[] uv, Color[] paint, int[] face)
        {
            var m = new Mesh { indexFormat = IndexFormat.UInt32, vertices = at, uv = uv, colors = paint, triangles = face };
            m.RecalculateNormals(); m.RecalculateTangents(); m.RecalculateBounds();
            return m;
        }

        public static void Shoot()
        {
            EditorSceneManager.OpenScene(ScenePath);
            string folder = Path.Combine(Application.dataPath, "../../Screenshots/realism/corner");
            Directory.CreateDirectory(folder);
            var camera = new GameObject("Picture camera").AddComponent<Camera>();
            camera.nearClipPlane = 0.05f; camera.farClipPlane = 600f; camera.clearFlags = CameraClearFlags.Skybox;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            DynamicGI.UpdateEnvironment();
            GameObject soldier = GameObject.Find("Soldier"), own = GameObject.Find("Player eye"); own.SetActive(false);
            Transform Bone(GameObject who, HumanBodyBones b) => who.GetComponent<Animator>().GetBoneTransform(b);
            // SHOT_LEVEL picks one level: both in one run need more memory than this PC has
            string only = Environment.GetEnvironmentVariable("SHOT_LEVEL");
            foreach (int level in string.IsNullOrEmpty(only) ? new[] { 0, 2 } : new[] { int.Parse(only) })
            {
                Game.Art.GraphicsLevel.Apply(level);
                EditorUtility.UnloadUnusedAssetsImmediate();
                string name = level == 0 ? "low" : "high";
                Take("warm up", 64, 64, 50f, new Vector3(-1f, 1.65f, -4f), new Vector3(2f, 0.9f, 6f));
                Take("wide_" + name, 1600, 720, 38f, new Vector3(-2.6f, 1.62f, -3.2f), new Vector3(2.0f, 0.95f, 6f));
                Take("crates_" + name, 1600, 720, 40f, new Vector3(2.9f, 1.45f, 2.3f), new Vector3(5.2f, 0.55f, 6f));
                Take("sunside_" + name, 1600, 720, 48f, new Vector3(4.6f, 1.62f, 5.2f), new Vector3(-6f, 1.5f, -1.5f));
                Vector3 face = Bone(soldier, HumanBodyBones.Head).position;
                Take("soldier_" + name, 1600, 720, 26f, face + soldier.transform.rotation * new Vector3(0.75f, -0.02f, 2.6f), face + new Vector3(0f, -0.30f, 0f));
                own.SetActive(true);
                var held = own.GetComponentInChildren<Game.Weapons.RifleView>(); Transform eye = own.transform;
                held.Apply(true); Take("hands_" + name, 1600, 720, 48f, eye.position, eye.position + eye.forward);
                held.transform.SetLocalPositionAndRotation(new Vector3(0f, -0.037f, 0.30f - 0.052f), Quaternion.identity); Take("aimed_" + name, 1600, 720, 38f, eye.position, eye.position + eye.forward);
                held.Apply(false); Take("handsup_" + name, 720, 1600, 78f, eye.position, eye.position + eye.forward);
                own.SetActive(false);
                Take("upright_" + name, 720, 1600, 62f, new Vector3(1.0f, 1.62f, -0.6f), new Vector3(3.6f, 0.8f, 6f));
            }
            int faces = UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None).Sum(f => (int)(f.sharedMesh.GetIndexCount(0) / 3)) + UnityEngine.Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsSortMode.None).Sum(s => s.sharedMesh.triangles.Length / 3);
            Debug.Log($"[MapBuilder] corner has {faces} triangles in all");
            Game.Art.GraphicsLevel.Apply(1);

            void Take(string name, int width, int height, float field, Vector3 from, Vector3 to)
            {
                // SHOT_ONLY picks pictures by the start of their name
                string wanted = Environment.GetEnvironmentVariable("SHOT_ONLY");
                if (name != "warm up" && !string.IsNullOrEmpty(wanted) && !wanted.Split(',').Any(w => name.StartsWith(w))) return;
                var target = new RenderTexture(width, height, 24) { antiAliasing = 4 };
                camera.fieldOfView = field; camera.transform.position = from; camera.transform.LookAt(to);
                camera.targetTexture = target; camera.Render();
                RenderTexture.active = target;
                var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
                picture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                RenderTexture.active = null; camera.targetTexture = null;
                if (name != "warm up") File.WriteAllBytes(Path.Combine(folder, name + ".png"), picture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(picture); target.Release(); UnityEngine.Object.DestroyImmediate(target);
                GC.Collect(); EditorUtility.UnloadUnusedAssetsImmediate();
            }
        }
    }
}
