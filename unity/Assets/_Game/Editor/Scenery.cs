using System.Collections.Generic;
using System.IO;
using Game.Art;
using Game.Mission;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;

namespace Game.EditorTools
{
    /// <summary>Dresses the grey-box map. Colliders stay with the map; this class only adds what the eye sees.</summary>
    public sealed class Scenery
    {
        /// <summary>Compass direction and height of the low sun, matched to the reference pictures.</summary>
        public const float SunAzimuth = 330f, SunHeight = 7.5f;
        /// <summary>Height of the block that lifts the radar dome above the roof, so it leads the skyline.</summary>
        public const float DomeBlock = 3.6f;
        public static readonly Vector3 TruckAt = new Vector3(3f, 0f, 87f), ForkliftAt = new Vector3(-17f, 0f, 76f);
        const string LibraryPath = ArtTextures.Folder + "/Meshes.asset", LookPath = ArtTextures.Folder + "/FilmLook.asset";

        readonly Transform root;
        readonly MapData map;
        readonly MeshLibrary library;
        readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();
        readonly System.Random random = new System.Random(412);

        public static Vector3 ToSun => Quaternion.Euler(-SunHeight, SunAzimuth, 0f) * Vector3.forward;

        public Scenery(Transform world, MapData map, string libraryPath = LibraryPath)
        {
            this.map = map;
            root = Blockout.Group("Scenery", world);
            Directory.CreateDirectory(ArtTextures.Folder);
            AssetDatabase.DeleteAsset(libraryPath);
            library = ScriptableObject.CreateInstance<MeshLibrary>();
            AssetDatabase.CreateAsset(library, libraryPath);
        }

        public Transform Root => root;

        MeshLibrary people;
        /// <summary>Saves a mesh made from the licensed soldiers. It lies in their folder, which Git ignores.</summary>
        public Mesh KeepPerson(Mesh mesh)
        {
            if (people == null)
            {
                string path = $"{SoldierImport.Folder}/{Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(library))} people.asset";
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(people = ScriptableObject.CreateInstance<MeshLibrary>(), path);
            }
            AssetDatabase.AddObjectToAsset(mesh, people);
            return mesh;
        }

        /// <summary>Saves a mesh that is not placed by Place.</summary>
        public Mesh Keep(Mesh mesh)
        {
            AssetDatabase.AddObjectToAsset(mesh, library);
            return mesh;
        }

        public GameObject Place(string name, System.Func<MeshKit> build, string material, Vector3 at, float turn = 0f, Transform parent = null, bool shadows = true, float scale = 1f)
        {
            if (!meshes.TryGetValue(name, out Mesh mesh))
            {
                mesh = build().ToMesh(name);
                AssetDatabase.AddObjectToAsset(mesh, library);
                meshes[name] = mesh;
            }
            var item = new GameObject(name) { isStatic = true };
            item.transform.SetParent(parent != null ? parent : root, false);
            item.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, turn, 0f));
            item.transform.localScale = Vector3.one * scale;
            item.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = item.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = ArtMaterials.Get(material);
            renderer.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            return item;
        }

        /// <summary>Containers and cover, as the map says.</summary>
        public void Cargo()
        {
            MapData.ContainerSize size = map.container;
            string[] paint = { "ContainerOlive", "ContainerBlue", "ContainerRed" };
            foreach (MapData.Container c in map.containers)
                for (int level = 0; level < (c.stacked ? 2 : 1); level++)
                {
                    float length = c.length;
                    Place($"Container {length}", () => Props.Container(length, size.width, size.height), level == 1 ? "ContainerRed" : paint[c.id % 3], new Vector3(c.x, level * size.height, c.z), c.rot + (c.id % 2 == 0 ? 180f : 0f));
                }

            foreach (MapData.Block b in map.cover)
            {
                bool turned = b.d > b.w;
                float length = Max(b.w, b.d), depth = Min(b.w, b.d), turn = turned ? 90f : 0f;
                var at = new Vector3(b.x, 0f, b.z);
                int kind = Abs(RoundToInt(b.x * 3f + b.z * 7f));
                if (b.kind == "high rock")
                {
                    int shape = kind % 5;
                    Place($"Rock {shape}", () => Props.Rock(6.5f, 3.1f, 4.4f, shape + 1), "Rock", at, turn + (kind % 2) * 180f);
                }
                else if (b.kind == "barrier" && kind % 4 != 0)
                    Place("Road barrier", () => Props.Barrier(length, b.h, depth), kind % 3 == 0 ? "BarrierStriped" : "Barrier", at, turn);
                else if (b.kind == "barrier")
                {
                    Place("Low pallet", () => Props.Pallet(2.4f, 0.8f), "Wood", at, turn);
                    Place("Low case", () => Props.Crate(1.18f, 0.95f, 0.78f), "Crate", at + Turn(-0.6f, 0.15f, turn), turn);
                    Place("Low case", null, "Crate", at + Turn(0.6f, 0.15f, turn), turn + 180f);
                }
                else CargoStack(at, turn, kind);
            }

        }

        public void Yard()
        {
            Cargo();
            foreach (Vector3 at in new[] { new Vector3(-15.5f, 0f, 40f), new Vector3(9.5f, 0f, 49f), new Vector3(-20f, 0f, 64f), new Vector3(13f, 0f, 80f), new Vector3(-13f, 0f, 87f), new Vector3(-9f, 0f, 134f), new Vector3(11f, 0f, 134f) })
                Lamp(at);
            foreach (Vector3 at in new[] { new Vector3(-39f, 0f, 43f), new Vector3(39f, 0f, 43f) }) Watchtower(at);

            Vehicles.AttackHelicopter(this, root, new Vector3(-27f, 26f, 118f), 112f);
            Gear.Helicopter(this, root, new Vector3(-118f, 44f, 205f), 128f);
            Vehicles.Truck(this, TruckAt, 0f);
            Vehicles.Forklift(this, ForkliftAt, 155f);
            Fence();
            foreach (MapData.Block b in map.perimeterWalls)
            {
                float length = Max(b.w, b.d), turn = b.d > b.w ? 90f : 0f;
                Place($"Wall wire {length}", () => Wire(length), "DarkMetal", new Vector3(b.x, b.h, b.z), turn, shadows: false);
            }
        }

        void CargoStack(Vector3 at, float turn, int kind)
        {
            if (kind % 3 == 0)
            {
                // Tall concrete blast wall
                Place("Blast wall", () => { var k = new MeshKit(); for (int i = 0; i < 4; i++) { k.Bevel(new Vector3(-1.875f + i * 1.25f, 1.2f, 0f), new Vector3(1.22f, 2.4f, 0.42f), 0.04f); k.Bevel(new Vector3(-1.875f + i * 1.25f, 0.16f, 0f), new Vector3(1.22f, 0.32f, 1.18f), 0.06f); } return k; }, "ConcreteYard", at, turn);
                return;
            }
            Place("Tall pallet", () => { var k = new MeshKit(); for (int i = -1; i <= 1; i++) k.Append(Props.Pallet(1.6f, 1.18f), Matrix4x4.Translate(new Vector3(i * 1.66f, 0f, 0f))); return k; }, "Wood", at, turn);
            for (int i = -1; i <= 1; i++)
            {
                string material = (kind + i) % 4 == 0 ? "Wood" : "Crate";
                Place("Big case", () => Props.Crate(1.6f, 1.12f, 1.14f), material, at + Turn(i * 1.66f, 0.15f, turn), turn);
                Place("Big case", null, (kind + i) % 5 == 0 ? "Wood" : "Crate", at + Turn(i * 1.64f + 0.03f, 1.27f, turn), turn + (i == 0 ? 180f : 0f));
            }
        }

        static Vector3 Turn(float along, float up, float turn) => Quaternion.Euler(0f, turn, 0f) * new Vector3(along, up, 0f);

        void Lamp(Vector3 at)
        {
            Vector3[] heads = null;
            const float height = 7.2f;
            Props.LampPost(height, out heads);
            float turn = at.x < 0f ? -70f : 70f;
            Place("Lamp post", () => Props.LampPost(height, out _), "DarkMetal", at, turn);
            Place("Lamp faces", () => Props.LampFaces(heads), "LampWarm", at, turn, shadows: false);
            Halo(at + Vector3.up * height + Quaternion.Euler(0f, turn, 0f) * Vector3.back * 0.3f, 4.2f, "HaloWarm");
            PointLight(at + Vector3.up * (height - 0.9f), new Color(1f, 0.70f, 0.42f), 17f, 15f);
        }

        public void PointLight(Vector3 at, Color colour, float strength, float range)
        {
            Transform lamp = Blockout.Group("Lamp light", root);
            lamp.position = at;
            var light = lamp.gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = colour;
            light.intensity = strength;
            light.range = range;
            light.shadows = LightShadows.None;
        }

        /// <summary>All four corners sit in the middle; the shader opens them. The size travels in the uv, so halos can be joined.</summary>
        public void Halo(Vector3 at, float size, string material) =>
            Place($"Halo {size}", () =>
            {
                var k = new MeshKit();
                float code = 2f * RoundToInt(size * 10f);
                foreach (var (x, y) in new[] { (0f, 0f), (0f, 1f), (1f, 1f), (1f, 0f) }) k.Point(Vector3.zero, Vector3.forward, new Vector2(x + code, y));
                k.Index(0, 1, 2); k.Index(0, 2, 3);
                return k;
            }, material, at, 0f, null, false);

        public void Watchtower(Vector3 at)
        {
            Props.Tower(out MeshKit frame, out MeshKit glass, out MeshKit rail);
            Place("Tower frame", () => frame, "DarkMetal", at);
            Place("Tower glass", () => glass, "WindowWarm", at, 0f, null, false);
            Place("Tower rail", () => rail, "YellowRail", at);
            Halo(at + Vector3.up * 7.9f, 6f, "HaloWarm");
        }

        static MeshKit Wire(float length)
        {
            var k = new MeshKit();
            int turns = RoundToInt(length / 0.34f);
            Vector3 last = Vector3.zero;
            for (int i = 0; i <= turns * 7; i++)
            {
                float t = i / (float)(turns * 7), a = i / 7f * PI * 2f;
                var p = new Vector3((t - 0.5f) * length, 0.26f + Sin(a) * 0.24f, Cos(a) * 0.24f);
                if (i > 0) k.Triangle(last, p, p + Vector3.up * 0.022f);
                if (i > 0) k.Triangle(last, p + Vector3.up * 0.022f, p);
                last = p;
            }
            return k;
        }

        void Fence()
        {
            MapData.Fence f = map.fence;
            Section(f.x[0], f.gapCentreX - f.gapWidth * 0.5f);
            Section(f.gapCentreX + f.gapWidth * 0.5f, f.x[1]);

            void Section(float from, float to)
            {
                float length = to - from;
                var at = new Vector3((from + to) * 0.5f, 0f, f.z);
                Place($"Fence net {length}", () =>
                {
                    var k = new MeshKit();
                    foreach (int s in new[] { 1 })
                    {
                        int i = k.Point(new Vector3(-length * 0.5f, 0.5f, 0f), Vector3.back, new Vector2(0f, 0.5f));
                        k.Point(new Vector3(-length * 0.5f, f.height, 0f), Vector3.back, new Vector2(0f, f.height));
                        k.Point(new Vector3(length * 0.5f, f.height, 0f), Vector3.back, new Vector2(length, f.height));
                        k.Point(new Vector3(length * 0.5f, 0.5f, 0f), Vector3.back, new Vector2(length, 0.5f));
                        k.Index(i, i + 1, i + 2); k.Index(i, i + 2, i + 3);
                    }
                    return k;
                }, "Chainlink", at);
                Place($"Fence posts {length}", () =>
                {
                    var k = new MeshKit();
                    int bays = RoundToInt(length / 3f);
                    for (int i = 0; i <= bays; i++)
                    {
                        float x = (i / (float)bays - 0.5f) * length;
                        k.Tube(new Vector3(x, 0f, 0f), new Vector3(x, f.height + 0.1f, 0f), 0.05f, 0.05f, 7);
                        k.Beam(new Vector3(x, f.height, 0f), new Vector3(x, f.height + 0.5f, -0.35f), 0.05f);
                    }
                    k.Tube(new Vector3(-length * 0.5f, f.height - 0.04f, 0f), new Vector3(length * 0.5f, f.height - 0.04f, 0f), 0.03f, 0.03f, 6);
                    return k;
                }, "DarkMetal", at);
                Place($"Fence foot {length}", () =>
                {
                    var k = new MeshKit();
                    int blocks = RoundToInt(length / 2.5f);
                    for (int i = 0; i < blocks; i++) k.Bevel(new Vector3(((i + 0.5f) / blocks - 0.5f) * length, 0.28f, 0f), new Vector3(length / blocks - 0.03f, 0.56f, 0.34f), 0.04f);
                    return k;
                }, "ConcreteYard", at);
                Place($"Wall wire {length}", () => Wire(length), "DarkMetal", at + Vector3.up * (f.height + 0.1f), 0f, null, false);
            }
        }

        /// <summary>Everything on the outside of the command building.</summary>
        public void Building()
        {
            MapData.Building b = map.building;
            float west = b.x[0], east = b.x[1], south = b.z[0], north = b.z[1], roof = b.roofY, top = roof + b.parapet;
            Place("Building trim", () =>
            {
                var k = new MeshKit();
                // Buttresses, floor band and a heavy cap give the plain block depth
                foreach (float x in new[] { -17.6f, -9f, -1f, 7f, 17.6f }) k.Bevel(new Vector3(x, top * 0.5f, south - 0.18f), new Vector3(0.9f, top, 0.5f), 0.06f);
                foreach (float z in new[] { 90.5f, 102f, 112f, 119.5f })
                {
                    k.Bevel(new Vector3(west - 0.18f, top * 0.5f, z), new Vector3(0.5f, top, 0.9f), 0.06f);
                    if (z != 102f) k.Bevel(new Vector3(east + 0.18f, top * 0.5f, z), new Vector3(0.5f, top, 0.9f), 0.06f);
                }
                foreach (float y in new[] { b.floorHeight + 0.25f, top })
                {
                    float o = y == top ? 0.30f : 0.16f, h = y == top ? 0.22f : 0.3f;
                    k.Bevel(new Vector3(0f, y, south - o * 0.4f), new Vector3(east - west + o * 2f, h, 0.36f + o), 0.03f);
                    k.Bevel(new Vector3(west - o * 0.4f, y, (south + north) * 0.5f), new Vector3(0.36f + o, h, north - south + o * 2f), 0.03f);
                    k.Bevel(new Vector3(east + o * 0.4f, y, (south + north) * 0.5f), new Vector3(0.36f + o, h, north - south + o * 2f), 0.03f);
                }
                k.Bevel(new Vector3(-6f, 3.05f, south - 1.1f), new Vector3(5.4f, 0.28f, 2.3f), 0.04f); // door canopy
                return k;
            }, "Concrete", Vector3.zero);

            Place("Window frames", () =>
            {
                var k = new MeshKit();
                foreach (var (c, w) in new[] { (-13f, 6f), (-5f, 6f), (3f, 6f), (13f, 3f) }) Frame(new Vector3(c, 6.1f, south + 0.12f), w, Vector3.right);
                foreach (float c in new[] { 97f, 107f }) Frame(new Vector3(west + 0.12f, 6.1f, c), 6f, Vector3.forward);
                return k;
                void Frame(Vector3 m, float w, Vector3 along)
                {
                    const float h = 2.2f;
                    for (int i = 0; i <= 4; i++) k.Beam(m + along * ((i / 4f - 0.5f) * w) - Vector3.up * h * 0.5f, m + along * ((i / 4f - 0.5f) * w) + Vector3.up * h * 0.5f, 0.09f);
                    foreach (float y in new[] { -0.5f, 0.12f, 0.5f }) k.Beam(m - along * w * 0.5f + Vector3.up * y * h, m + along * w * 0.5f + Vector3.up * y * h, 0.09f);
                }
            }, "DarkMetal", Vector3.zero);

            // Lit ground-floor windows: a warm sign of life in a cold wall
            Place("Lit windows", () => { var k = new MeshKit(); foreach (float x in new[] { -13f, 3f, 12.3f }) for (int i = 0; i < 3; i++) k.Box(new Vector3(x - 1.1f + i * 1.1f, 2.2f, south - 0.02f), new Vector3(0.95f, 0.75f, 0.06f)); return k; }, "WindowWarm", Vector3.zero, 0f, null, false);
            Place("Lit window frames", () => { var k = new MeshKit(); foreach (float x in new[] { -13f, 3f, 12.3f }) { k.Box(new Vector3(x, 1.76f, south - 0.08f), new Vector3(3.5f, 0.12f, 0.22f)); k.Box(new Vector3(x, 2.64f, south - 0.08f), new Vector3(3.5f, 0.12f, 0.22f)); for (int i = 0; i < 4; i++) k.Box(new Vector3(x - 1.65f + i * 1.1f, 2.2f, south - 0.06f), new Vector3(0.12f, 0.9f, 0.16f)); } return k; }, "DarkMetal", Vector3.zero);

            foreach (float x in new[] { -7.6f, -4.4f })
            {
                Place("Door lamp", () => { var k = new MeshKit(); k.Bevel(new Vector3(0f, 0f, 0f), new Vector3(0.42f, 0.12f, 0.24f), 0.02f); return k; }, "LampWarm", new Vector3(x, 2.84f, south - 0.7f), 0f, null, false);
                Halo(new Vector3(x, 2.75f, south - 0.8f), 2f, "HaloWarm");
            }
            PointLight(new Vector3(-6f, 2.5f, south - 1.2f), new Color(1f, 0.68f, 0.40f), 9f, 8f);

            // Radar dome on its drum
            MapData.Round d = b.dome;
            var drum = new Vector3(d.x, d.y + DomeBlock, d.z);
            Place("Dome block", () =>
            {
                var k = new MeshKit();
                const float h = DomeBlock;
                k.Bevel(new Vector3(0f, h * 0.5f, 0f), new Vector3(12.4f, h, 11.4f), 0.08f);
                k.Bevel(new Vector3(0f, h - 0.1f, 0f), new Vector3(12.9f, 0.26f, 11.9f), 0.04f);
                foreach (float x in new[] { -5.9f, -2f, 2f, 5.9f }) foreach (int s in new[] { -1, 1 }) k.Bevel(new Vector3(x, h * 0.5f, s * 5.75f), new Vector3(0.7f, h, 0.4f), 0.05f);
                foreach (float z in new[] { -5.3f, 0f, 5.3f }) foreach (int s in new[] { -1, 1 }) k.Bevel(new Vector3(s * 6.25f, h * 0.5f, z), new Vector3(0.4f, h, 0.7f), 0.05f);
                return k;
            }, "Concrete", new Vector3(d.x, d.y, d.z));
            Place("Block windows", () => { var k = new MeshKit(); foreach (float x in new[] { -3.95f, 0f, 3.95f }) for (int i = 0; i < 2; i++) k.Box(new Vector3(x - 0.62f + i * 1.24f, 2.1f, -5.72f), new Vector3(1.1f, 0.9f, 0.06f)); return k; }, "WindowWarm", new Vector3(d.x, d.y, d.z), 0f, null, false);
            Place("Block window bars", () => { var k = new MeshKit(); foreach (float x in new[] { -3.95f, 0f, 3.95f }) { foreach (float y in new[] { 1.6f, 2.1f, 2.6f }) k.Box(new Vector3(x, y, -5.76f), new Vector3(2.55f, y == 2.1f ? 0.05f : 0.11f, 0.12f)); foreach (float o in new[] { -1.24f, 0f, 1.24f }) k.Box(new Vector3(x + o, 2.1f, -5.76f), new Vector3(0.10f, 1.05f, 0.12f)); } return k; }, "DarkMetal", new Vector3(d.x, d.y, d.z));
            Place("Block rail", () => { var k = new MeshKit(); Vector3 a = new Vector3(-6.2f, DomeBlock, -5.7f), b2 = new Vector3(6.2f, DomeBlock, -5.7f), c = new Vector3(6.2f, DomeBlock, 5.7f), e = new Vector3(-6.2f, DomeBlock, 5.7f); Props.Rail(k, a, b2, 1f); Props.Rail(k, b2, c, 1f); Props.Rail(k, c, e, 1f); Props.Rail(k, e, a, 1f); return k; }, "YellowRail", new Vector3(d.x, d.y, d.z));
            Solid(new Vector3(d.x, d.y + DomeBlock * 0.5f, d.z), new Vector3(12.4f, DomeBlock, 11.4f));
            Place("Dome drum", () =>
            {
                var k = new MeshKit();
                k.Tube(Vector3.zero, new Vector3(0f, 2f, 0f), d.radius * 0.75f, d.radius * 0.75f, 28);
                k.Tube(new Vector3(0f, 1.75f, 0f), new Vector3(0f, 2f, 0f), d.radius * 0.93f, d.radius * 0.93f, 28);
                for (int i = 0; i < 14; i++) k.Bevel(Quaternion.Euler(0f, i * 360f / 14f, 0f) * new Vector3(0f, 0.9f, d.radius * 0.76f), new Vector3(0.28f, 1.7f, 0.28f), 0.04f);
                return k;
            }, "Concrete", drum);
            Place("Dome ball", () => Props.Dome(d.radius), "Dome", drum + Vector3.up * 5.5f);
            Place("Dome rail", () =>
            {
                var k = new MeshKit();
                float r = d.radius * 0.9f;
                for (int i = 0; i < 20; i++)
                {
                    Vector3 p = Quaternion.Euler(0f, i * 18f, 0f) * new Vector3(0f, 2f, r), q = Quaternion.Euler(0f, i * 18f + 18f, 0f) * new Vector3(0f, 2f, r);
                    k.Beam(p, p + Vector3.up, 0.05f); k.Beam(p + Vector3.up, q + Vector3.up, 0.055f); k.Beam(p + Vector3.up * 0.5f, q + Vector3.up * 0.5f, 0.04f);
                }
                return k;
            }, "YellowRail", drum);

            Place("Mast 13", () => Props.Mast(13f, 0.55f, 0.28f), "DarkMetal", new Vector3(-16f, roof, 96.5f));
            Place("Mast 10", () => Props.Mast(10f, 0.45f, 0.25f), "DarkMetal", new Vector3(-1f, roof, 117.5f));
            Halo(new Vector3(-16f, roof + 15.3f, 96.5f), 2.2f, "HaloRed");
            Halo(new Vector3(-1f, roof + 12.3f, 117.5f), 2.2f, "HaloRed");
            for (int i = 0; i < 8; i++)
            {
                Vector3 p = new Vector3(b.pad.x, roof + 0.06f, b.pad.z) + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * (b.pad.radius + 0.35f);
                Place("Pad light", () => { var k = new MeshKit(); k.Tube(Vector3.zero, Vector3.up * 0.09f, 0.09f, 0.06f, 8); return k; }, "LampRed", p, 0f, null, false);
                Halo(p + Vector3.up * 0.1f, 1f, "HaloRed");
            }
            foreach (var (x, z, turn) in new[] { (-14.5f, 92.5f, 0f), (-11.8f, 92.5f, 0f), (-6f, 93f, 90f), (-16f, 101f, 90f) })
            {
                Place("Air unit", () => Props.AirUnit(1.8f, 1.25f, 1.2f), "DarkMetal", new Vector3(x, roof, z), turn);
                Solid(new Vector3(x, roof + 0.7f, z), turn == 0f ? new Vector3(1.8f, 1.4f, 1.2f) : new Vector3(1.2f, 1.4f, 1.8f));
            }
            // Painted ring and letter on the landing pad
            Place("Pad paint", () =>
            {
                var k = new MeshKit();
                for (int i = 0; i < 48; i++)
                {
                    Vector3 p = Quaternion.Euler(0f, i * 7.5f, 0f) * Vector3.forward, q = Quaternion.Euler(0f, i * 7.5f + 7.5f, 0f) * Vector3.forward;
                    k.Quad(p * 4.4f, p * 4.8f, q * 4.8f, q * 4.4f);
                }
                foreach (var (m, w, l) in new[] { (new Vector2(-1f, 0f), 0.45f, 3f), (new Vector2(1f, 0f), 0.45f, 3f), (Vector2.zero, 2f, 0.45f) })
                    k.Quad(new Vector3(m.x - w / 2, 0f, m.y - l / 2), new Vector3(m.x - w / 2, 0f, m.y + l / 2), new Vector3(m.x + w / 2, 0f, m.y + l / 2), new Vector3(m.x + w / 2, 0f, m.y - l / 2));
                return k;
            }, "Pad", new Vector3(b.pad.x, roof + 0.055f, b.pad.z), 0f, null, false);
        }

        public void Rail(string name, Vector3 a, Vector3 b, float height) =>
            Place(name, () => { var k = new MeshKit(); Props.Rail(k, a, b, height); return k; }, "YellowRail", Vector3.zero);

        public void Solid(Vector3 centre, Vector3 size, float turn = 0f)
        {
            Transform t = Blockout.Group("Solid", root);
            t.SetPositionAndRotation(centre, Quaternion.Euler(0f, turn, 0f));
            t.gameObject.AddComponent<BoxCollider>().size = size;
            t.gameObject.isStatic = true;
        }

        /// <summary>Radar desks under the west windows, tube lamps and the warm window beam.</summary>
        public void Interior(IEnumerable<Vector3> lamps)
        {
            foreach (Vector3 lamp in lamps)
            {
                Place("Tube lamp", () => { var k = new MeshKit(); k.Box(Vector3.zero, new Vector3(0.08f, 0.05f, 1.5f)); k.Box(new Vector3(0.16f, 0f, 0f), new Vector3(0.08f, 0.05f, 1.5f)); return k; }, "LampCold", lamp + Vector3.up * 0.28f, 0f, null, false);
                Place("Tube case", () => { var k = new MeshKit(); k.Box(new Vector3(0.08f, 0.06f, 0f), new Vector3(0.42f, 0.07f, 1.7f)); k.Beam(new Vector3(0.08f, 0.08f, -0.6f), new Vector3(0.08f, 0.45f, -0.6f), 0.02f); k.Beam(new Vector3(0.08f, 0.08f, 0.6f), new Vector3(0.08f, 0.45f, 0.6f), 0.02f); return k; }, "DarkMetal", lamp + Vector3.up * 0.28f, 0f, null, false);
            }

            for (int i = 0; i < 4; i++)
            {
                float z = 93.5f + i * 5.2f;
                var at = new Vector3(-17.0f, 4f, z);
                Place("Desk", () =>
                {
                    var k = new MeshKit();
                    k.Bevel(new Vector3(0f, 0.76f, 0f), new Vector3(1f, 0.06f, 4.4f), 0.01f);
                    foreach (float s in new[] { -1.8f, 0f, 1.8f }) k.Bevel(new Vector3(0.02f, 0.37f, s), new Vector3(0.85f, 0.74f, 0.6f), 0.02f);
                    foreach (float s in new[] { -1.5f, -0.1f, 1.3f }) { k.Bevel(new Vector3(-0.1f, 1.2f, s), new Vector3(0.07f, 0.72f, 1.18f), 0.015f); k.Box(new Vector3(-0.12f, 0.82f, s), new Vector3(0.25f, 0.06f, 0.3f)); k.Box(new Vector3(0.25f, 0.80f, s), new Vector3(0.18f, 0.03f, 0.5f)); }
                    return k;
                }, "Interior", at);
                foreach (float s in new[] { -1.5f, -0.1f, 1.3f }) Screen(at + new Vector3(-0.055f, 1.2f, s), 90f, 1.08f, 0.62f);
                Solid(at + new Vector3(0f, 0.6f, 0f), new Vector3(1f, 1.2f, 4.4f));
                PointLight(at + new Vector3(0.8f, 1.3f, 0f), new Color(0.3f, 1f, 0.5f), 0.9f, 3f);
            }
            Screen(new Vector3(-6f, 6.0f, 119.66f), 180f, 3.4f, 2.1f);
            Place("Wall screen frame", () => { var k = new MeshKit(); k.Bevel(Vector3.zero, new Vector3(3.7f, 2.4f, 0.08f), 0.03f); return k; }, "DarkMetal", new Vector3(-6f, 6.0f, 119.74f - 0.03f));
            PointLight(new Vector3(-6f, 6f, 118.3f), new Color(0.3f, 1f, 0.5f), 3f, 6f);

            // Low sun through the west windows
            Vector3 away = -ToSun;
            Place("Window beam", () =>
            {
                var k = new MeshKit();
                foreach (float c in new[] { 97f, 107f })
                    for (int i = 0; i < 4; i++)
                        foreach (float y in new[] { 5.1f, 5.9f, 6.7f })
                        {
                            Vector3 a = new Vector3(-17.7f, y, c - 3f + i * 1.5f), side = Vector3.forward * 1.5f, reach = away * 11f;
                            int p = k.Point(a, Vector3.up, new Vector2(0f, 0f)); k.Point(a + side, Vector3.up, new Vector2(1f, 0f)); k.Point(a + side + reach, Vector3.up, new Vector2(1f, 1f)); k.Point(a + reach, Vector3.up, new Vector2(0f, 1f));
                            k.Index(p, p + 1, p + 2); k.Index(p, p + 2, p + 3);
                            a = new Vector3(-17.7f, 5f, c - 3f + i * 1.5f); side = Vector3.up * 2.2f;
                            if (y != 5.1f) continue;
                            p = k.Point(a, Vector3.up, new Vector2(0f, 0f)); k.Point(a + side, Vector3.up, new Vector2(1f, 0f)); k.Point(a + side + reach, Vector3.up, new Vector2(1f, 1f)); k.Point(a + reach, Vector3.up, new Vector2(0f, 1f));
                            k.Index(p, p + 1, p + 2); k.Index(p, p + 2, p + 3);
                        }
                return k;
            }, "SunBeam", Vector3.zero, 0f, null, false);
        }

        void Screen(Vector3 at, float turn, float w, float h) =>
            Place($"Radar screen {w}", () => { var k = new MeshKit(); float x = w * 0.5f, y = h * 0.5f, u = w / h * 0.5f; int i = k.Point(new Vector3(-x, -y, 0f), Vector3.forward, new Vector2(0.5f + u, 0f)); k.Point(new Vector3(-x, y, 0f), Vector3.forward, new Vector2(0.5f + u, 1f)); k.Point(new Vector3(x, y, 0f), Vector3.forward, new Vector2(0.5f - u, 1f)); k.Point(new Vector3(x, -y, 0f), Vector3.forward, new Vector2(0.5f - u, 0f)); k.Index(i, i + 1, i + 2); k.Index(i, i + 2, i + 3); return k; }, "RadarScreen", at, turn, null, false);

        /// <summary>Hills and peaks all round the base, lower where the sun comes over.</summary>
        public void Mountains()
        {
            // Cut like a cake, so the slices behind the player are not drawn
            const int slices = 10, spokes = 340, rings = 64, perSlice = spokes / slices;
            for (int slice = 0; slice < slices; slice++) { int first = slice * perSlice; Place($"Mountains {slice}", () => Slice(first), "Mountain", Vector3.zero, 0f, null, false); }

            static MeshKit Slice(int first)
            {
                var k = new MeshKit();
                var p = new Vector3[(spokes + 1) * (rings + 1)];
                for (int r = 0; r <= rings; r++)
                    for (int s = 0; s <= spokes; s++)
                    {
                        float a = (s % spokes) * PI * 2f / spokes, radius = Lerp(20f, 780f, Pow(r / (float)rings, 1.75f));
                        float x = Sin(a) * radius, z = Cos(a) * radius + 82.5f;
                        p[r * (spokes + 1) + s] = new Vector3(x, Land(x, z), z);
                    }
                for (int r = 0; r <= rings; r++)
                    for (int s = first; s <= first + perSlice; s++)
                    {
                        Vector3 here = p[r * (spokes + 1) + s];
                        Vector3 right = p[r * (spokes + 1) + (s + 1) % spokes] - p[r * (spokes + 1) + (s + spokes - 1) % spokes];
                        Vector3 outward = p[Min(r + 1, rings) * (spokes + 1) + s] - p[Max(r - 1, 0) * (spokes + 1) + s];
                        k.Point(here, Vector3.Cross(outward, right).normalized);
                    }
                for (int r = 0; r < rings; r++)
                    for (int s = 0; s < perSlice; s++)
                    {
                        int full = r * (spokes + 1) + first + s;
                        if (p[full].y < -0.69f && p[full + 1].y < -0.69f && p[full + spokes + 1].y < -0.69f && p[full + spokes + 2].y < -0.69f) continue; // hidden under the yard
                        int i = r * (perSlice + 1) + s, up = i + perSlice + 1;
                        k.Index(i, up, up + 1); k.Index(i, up + 1, i + 1);
                    }
                return k;
            }
        }

        static float Land(float x, float z)
        {
            float dx = Max(Abs(x) - 52f, 0f), dz = Max(Abs(z - 82.5f) - 96f, 0f), out_ = Sqrt(dx * dx + dz * dz);
            if (out_ <= 0f) return -0.7f;
            float angle = Atan2(x, z - 82.5f) * Rad2Deg;
            float fromSun = Abs(DeltaAngle(angle, SunAzimuth));
            float gate = Lerp(0.20f, 1f, SmoothStep(0f, 1f, (fromSun - 8f) / 34f));
            float ridge = 0f, size = 1f, scale = 0.0031f;
            for (int o = 0; o < 7; o++, size *= 0.46f, scale *= 2.05f)
            {
                float n = 1f - Abs(PerlinNoise(x * scale + 210f + o * 17f, z * scale + 330f + o * 9f) * 2f - 1f);
                ridge += (o == 0 ? n : n * n) * size;
            }
            float hills = PerlinNoise(x * 0.035f + 90f, z * 0.035f + 40f) * Min(out_ * 0.14f, 9f) + Min(out_ * 0.05f, 6f);
            float far = SmoothStep(0f, 1f, (out_ - 70f) / 330f);
            return -0.7f + hills * Lerp(1f, 0.6f, far) + Pow(ridge / 1.85f, 2.1f) * 205f * far * gate;
        }

        /// <summary>The rocky ridge south of the start: opening shot, menu and store picture.</summary>
        public void Ridge()
        {
            Place("Ridge", () =>
            {
                const int nx = 64, nz = 44;
                var k = new MeshKit();
                for (int j = 0; j <= nz; j++)
                    for (int i = 0; i <= nx; i++)
                    {
                        float x = Lerp(-34f, 34f, i / (float)nx), z = Lerp(-22f, 22f, j / (float)nz);
                        var slope = new Vector3(Up(x - 0.4f, z) - Up(x + 0.4f, z), 0.8f, Up(x, z - 0.4f) - Up(x, z + 0.4f));
                        k.Point(new Vector3(x, Up(x, z), z), slope.normalized);
                    }
                for (int j = 0; j < nz; j++)
                    for (int i = 0; i < nx; i++)
                    {
                        int a = j * (nx + 1) + i, b = a + nx + 1;
                        k.Index(a, b, b + 1); k.Index(a, b + 1, a + 1);
                    }
                return k;
            }, "Rock", RidgeTop - Vector3.up * RidgeTop.y);
            foreach (var (x, z, turn, size) in new[] { (0.9f, 5.0f, 21f, 0.26f), (-6.6f, 8.4f, 75f, 0.34f), (2.4f, 6.4f, 132f, 0.34f), (6.8f, 7.5f, 53f, 0.6f) })
                Place($"Rock {(int)turn % 5}", () => Props.Rock(6.5f, 3.1f, 4.4f, (int)turn % 5 + 1), "Rock", new Vector3(RidgeTop.x + x, Up(x, z) - 0.35f, RidgeTop.z + z), turn, null, true, size);
            Place("Ridge barrier", () => Props.Barrier(2.4f, 1.1f, 0.8f), "BarrierStriped", new Vector3(RidgeTop.x - 4.1f, Up(-4.1f, 7.6f) - 0.2f, RidgeTop.z + 7.6f), 24f);
            foreach (var (x, z) in new[] { (0.35f, 4.2f), (0.8f, 4.0f), (3.2f, 5.0f), (-3.6f, 4.6f), (1.5f, 5.6f) })
                Place("Dry bush", () =>
                {
                    var k = new MeshKit();
                    var r = new System.Random(77);
                    for (int i = 0; i < 15; i++) Grow(Vector3.zero, new Vector3((float)r.NextDouble() - 0.5f, 1.1f, (float)r.NextDouble() - 0.5f).normalized, 0.34f, 0.011f, 3);
                    return k;
                    void Grow(Vector3 from, Vector3 way, float length, float thick, int left)
                    {
                        Vector3 to = from + way * length * (0.6f + (float)r.NextDouble() * 0.6f);
                        k.Tube(from, to, thick, thick * 0.6f, 4, false);
                        if (left <= 0) return;
                        for (int c = 0; c < (left == 3 ? 1 : 2); c++) Grow(to, (way + new Vector3((float)r.NextDouble() - 0.5f, (float)r.NextDouble() * 0.3f, (float)r.NextDouble() - 0.5f) * 1.2f).normalized, length * 0.72f, thick * 0.6f, left - 1);
                    }
                }, "Bark", new Vector3(RidgeTop.x + x, Up(x, z) - 0.05f, RidgeTop.z + z), x * 90f, null, false);

            static float Up(float x, float z)
            {
                float mound = Exp(-(x * x) / 300f - (z < 0f ? z * z / 260f : z * z / 210f));
                float rough = (PerlinNoise(x * 0.55f + 31f, z * 0.55f + 57f) - 0.5f) * 0.9f + (PerlinNoise(x * 0.16f + 3f, z * 0.16f + 7f) - 0.5f) * 2.4f;
                return RidgeTop.y * mound + rough * mound - (1f - mound) * 1.6f;
            }
        }

        /// <summary>Where a person stands on the ridge.</summary>
        public static readonly Vector3 RidgeTop = new Vector3(3f, 11f, -26f);

        public void Forest()
        {
            var taken = new List<Vector3>();
            // Outside the play area: free scenery
            for (int i = 0; i < 900 && taken.Count < 210; i++)
            {
                float x = Range(-112f, 112f), z = Range(-62f, 214f);
                bool inside = Abs(x) < 43f && z > -4f && z < 170f;
                if (inside || Near(x, z, 3.4f)) continue;
                if (Abs(x + 2f) < 24f && z < 0f) continue; // the ridge keeps its open view
                if (PerlinNoise(x * 0.04f + 5f, z * 0.04f + 5f) < 0.36f) continue;
                Tree(x, z, Max(Land(x, z), -0.05f), false);
            }
            // Inside the forest: real cover, with thin trunks, away from the first view and the rocks
            int added = 0;
            var gap = new Vector2(map.fence.gapCentreX, map.fence.z);
            for (int i = 0; i < 600 && added < 26; i++)
            {
                float x = Range(-38f, 38f), z = Range(3f, 31f);
                var at = new Vector2(x, z);
                Vector2 start = new Vector2(map.playerStart[0], map.playerStart[2]), line = gap - start;
                float along = Clamp01(Vector2.Dot(at - start, line) / line.sqrMagnitude);
                if (Vector2.Distance(at, start + line * along) < 4.2f || Near(x, z, 4.4f)) continue;
                bool blocked = false;
                foreach (MapData.Block b in map.cover)
                    if (Abs(x - b.x) < b.w * 0.5f + 1.6f && Abs(z - b.z) < b.d * 0.5f + 1.6f) blocked = true;
                float fromRidge = z - RidgeTop.z; // keep the middle of the ridge view open, so the base can be seen
                if (Abs(x - RidgeTop.x + fromRidge * 0.25f) < 7f) blocked = true;
                if (blocked) continue;
                Tree(x, z, 0f, true);
                added++;
            }

            bool Near(float x, float z, float gapWidth)
            {
                foreach (Vector3 t in taken) if ((t.x - x) * (t.x - x) + (t.z - z) * (t.z - z) < gapWidth * gapWidth) return true;
                return false;
            }
            void Tree(float x, float z, float y, bool solid)
            {
                var at = new Vector3(x, y - 0.1f, z);
                taken.Add(at);
                int shape = random.Next(4);
                float size = Range(0.8f, 1.35f), turn = Range(0f, 360f);
                bool near = Abs(x) < 60f && z > -20f;
                bool far = Abs(x) > 58f || z > 185f || z < -20f; // never seen from close, so half the triangles are enough
                Place(far ? $"Far pine {shape}" : $"Pine {shape}", () => Props.Pine(9f, shape + 3, far ? 6 : 9, far ? 7 : 10), "Pine", at, turn, null, near, size);
                Place("Trunk", () => { var k = new MeshKit(); k.Tube(Vector3.zero, new Vector3(0f, 7f, 0f), 0.2f, 0.05f, 7, false); return k; }, "Bark", at, turn, null, false, size);
                if (solid) Solid(at + Vector3.up * 2f, new Vector3(0.45f, 4f, 0.45f));
            }
            float Range(float a, float b) => a + (float)random.NextDouble() * (b - a);
        }

        /// <summary>Falling snow, and a burning fuel store behind the west wall.</summary>
        public void Weather(Transform eye)
        {
            ParticleSystem snow = Particles("Snowfall", "SnowFlake", eye, new Vector3(0f, 5f, 7f));
            var main = snow.main;
            main.startLifetime = 7f; main.startSpeed = 0f; main.maxParticles = 700; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startSize = new ParticleSystem.MinMaxCurve(0.012f, 0.032f);
            var emission = snow.emission; emission.rateOverTime = 100f;
            var shape = snow.shape; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(18f, 9f, 18f);
            var drift = snow.velocityOverLifetime; drift.enabled = true; drift.space = ParticleSystemSimulationSpace.World;
            drift.x = new ParticleSystem.MinMaxCurve(0.4f, 1.2f); drift.y = new ParticleSystem.MinMaxCurve(-1.4f, -0.8f); drift.z = new ParticleSystem.MinMaxCurve(-0.5f, 0.1f);
            main.prewarm = true;

            var fire = new Vector3(-47f, 0.5f, 106f);
            ParticleSystem smoke = Particles("Smoke column", "Smoke", root, fire + Vector3.up * 3f);
            Column(smoke, 11f, 5.5f, 3.6f, 15f, new Color(0.055f, 0.048f, 0.055f, 0.9f), new Color(0.16f, 0.14f, 0.17f, 0f), 4.2f);
            ParticleSystem flames = Particles("Flames", "Fire", root, fire);
            Column(flames, 1.5f, 12f, 3.2f, 1.2f, new Color(1f, 0.9f, 0.7f, 0.9f), new Color(0.6f, 0.15f, 0.05f, 0f), 3.4f);
            Halo(fire + Vector3.up * 3f, 26f, "HaloWarm");
            PointLight(fire + Vector3.up * 5f, new Color(1f, 0.45f, 0.16f), 160f, 34f);

            void Column(ParticleSystem p, float life, float rate, float from, float to, Color start, Color end, float rise)
            {
                var m = p.main; m.startLifetime = life; m.startSpeed = rise; m.maxParticles = 90; m.prewarm = true;
                m.startSize = from; m.startRotation = new ParticleSystem.MinMaxCurve(0f, PI * 2f);
                var e = p.emission; e.rateOverTime = rate;
                var s = p.shape; s.shapeType = ParticleSystemShapeType.Cone; s.angle = 7f; s.radius = 1.6f; s.rotation = new Vector3(-90f, 0f, 0f);
                var size = p.sizeOverLifetime; size.enabled = true; size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, to / from));
                var v = p.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World; v.x = new ParticleSystem.MinMaxCurve(1.6f); v.y = new ParticleSystem.MinMaxCurve(0f); v.z = new ParticleSystem.MinMaxCurve(0.4f);
                var c = p.colorOverLifetime; c.enabled = true;
                var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(start, 0f), new GradientColorKey(end, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(start.a, 0.08f), new GradientAlphaKey(start.a * 0.75f, 0.55f), new GradientAlphaKey(0f, 1f) });
                c.color = g;
            }
        }

        public static ParticleSystem Particles(string name, string material, Transform parent, Vector3 at)
        {
            Transform t = Blockout.Group(name, parent);
            t.localPosition = at;
            var p = t.gameObject.AddComponent<ParticleSystem>();
            var r = t.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = ArtMaterials.Get(material);
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.maxParticleSize = 3f;
            return p;
        }

        /// <summary>Sun, sky, reflections and the film grade. A second scene uses the files that the mission wrote.</summary>
        public static void Light(Transform world, bool reuse = false, bool day = false)
        {
            // Day: the training room. The sun stands behind the player, so what he looks at is lit.
            Vector3 toSun = day ? Quaternion.Euler(-37f, 199f, 0f) * Vector3.forward : ToSun;
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.LookRotation(-toSun);
            sun.color = day ? new Color(1f, 0.87f, 0.72f) : new Color(1f, 0.60f, 0.33f);
            sun.intensity = day ? 2.9f : 2.5f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.97f;
            RenderSettings.sun = sun;
            RenderSettings.skybox = ArtTextures.Sky(toSun, day);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = day ? new Color(0.70f, 0.78f, 0.92f) : new Color(0.44f, 0.54f, 0.78f);
            RenderSettings.ambientEquatorColor = day ? new Color(0.56f, 0.58f, 0.63f) : new Color(0.38f, 0.41f, 0.55f);
            RenderSettings.ambientGroundColor = day ? new Color(0.42f, 0.40f, 0.38f) : new Color(0.24f, 0.26f, 0.34f);
            RenderSettings.fog = false; // the surface shader adds its own layered haze
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = reuse && !day ? AssetDatabase.LoadAssetAtPath<Cubemap>(ArtTextures.Folder + "/SkyReflection.asset") : ArtTextures.Reflection(day);

            if (reuse) { Film(AssetDatabase.LoadAssetAtPath<VolumeProfile>(LookPath)); return; }
            AssetDatabase.DeleteAsset(LookPath);
            var look = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(look, LookPath);
            Tonemapping tone = Add<Tonemapping>(); tone.mode.Override(TonemappingMode.ACES);
            Bloom bloom = Add<Bloom>(); bloom.threshold.Override(1.0f); bloom.intensity.Override(0.55f); bloom.scatter.Override(0.68f); bloom.tint.Override(new Color(1f, 0.86f, 0.74f));
            ColorAdjustments grade = Add<ColorAdjustments>(); grade.postExposure.Override(0.55f); grade.contrast.Override(10f); grade.saturation.Override(6f);
            SplitToning split = Add<SplitToning>(); split.shadows.Override(new Color(0.40f, 0.48f, 0.62f)); split.highlights.Override(new Color(0.62f, 0.52f, 0.42f)); split.balance.Override(-10f);
            Vignette edge = Add<Vignette>(); edge.intensity.Override(0.27f); edge.smoothness.Override(0.5f);
            EditorUtility.SetDirty(look);
            Film(look);

            static void Film(VolumeProfile profile)
            {
                var volume = new GameObject("Film look").AddComponent<Volume>();
                volume.isGlobal = true;
                volume.sharedProfile = profile;
                PlayerBuilder.Set(volume.gameObject.AddComponent<Game.Art.GraphicsKeeper>(), "look", volume);
            }

            T Add<T>() where T : VolumeComponent
            {
                T part = look.Add<T>();
                AssetDatabase.AddObjectToAsset(part, look);
                return part;
            }
        }
    }
}
