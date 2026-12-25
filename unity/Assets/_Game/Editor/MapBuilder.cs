using System.Linq;
using System.IO;
using Game.Mission;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace Game.EditorTools
{
    /// <summary>Builds the whole Last Signal scene from design/map/base_map.json.</summary>
    public static class MapBuilder
    {
        public const string ScenePath = "Assets/_Game/Scenes/LastSignal.unity";
        const string NavMeshPath = "Assets/_Game/Scenes/LastSignal_NavMesh.asset";
        const string Snow = "Ground", Concrete = "Concrete", Steel = "Interior", Barrier = "Floor", Hidden = null;
        const float Wall = 0.3f, Slab = 0.3f;

        // Inside stairs, north-east corner. Lane A climbs north to floor two, lane B climbs back south to the roof.
        const float StairSouth = 112.4f, StairNorth = 118f, LaneA = 15.95f, LaneB = 12.95f, LaneWidth = 2.7f;

        public static MapData LoadMap() =>
            MapData.Parse(File.ReadAllText(Path.Combine(Application.dataPath, "../../design/map/base_map.json")));

        [MenuItem("Game/Build Grey-box Map")]
        public static void Build()
        {
            MapData map = LoadMap();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ArtMaterials.WriteAll(map);
            Free("materials");
            var kit = new Blockout();
            Transform world = Blockout.Group("World");
            var scenery = new Scenery(world, map);

            BuildGround(kit, world, map);
            BuildYard(kit, world, map);
            BuildBuilding(kit, Blockout.Group("CommandBuilding", world), map, scenery);
            BuildBoundaries(world, map);
            scenery.Yard();
            Free("yard");
            scenery.Building();
            scenery.Mountains();
            scenery.Ridge();
            scenery.Forest();
            SimpleShadows(scenery, map);
            Scenery.Light(world);
            Free("light");
            BakeNavMesh(world, NavMeshPath);
            Transform eye = PlayerBuilder.Build(map.PlayerStart, new Vector3(map.fence.gapCentreX, 0f, map.fence.z));
            scenery.Weather(eye);
            Transform weapon = Gear.Rifle(scenery, eye);
            Free("hands");
            foreach (Transform part in weapon.GetComponentsInChildren<Transform>()) part.gameObject.isStatic = false;
            Soldiers.Stand(scenery, weapon);
            Soldiers.Repose("after dressing");
            Free("soldiers");
            CombatBuilder.Build(scenery, map, world, eye, weapon, new CombatBuilder.Course
            {
                Name = "Last Signal", Area = Rect.MinMaxRect(-42f, -4f, 42f, 176f),
                Goals = new[]
                {
                    ("Get through the fence", "", 0, new Vector3(map.fence.gapCentreX, 0f, map.fence.z + 1f), 3f), ("Reach the command building", "", 0, new Vector3(-6f, 0f, 91f), 3f),
                    ("Get to the roof", "", 0, new Vector3(12f, 8f, 95f), 4f), ("Reach the helicopter", "", 0, new Vector3(map.helicopterLanding.x, 0f, map.helicopterLanding.z), 5f)
                },
                Places = new[] { ("FOREST EDGE", Rect.MinMaxRect(-60f, -20f, 60f, 35f)), ("CONTAINER YARD", Rect.MinMaxRect(-60f, 35f, 60f, 85f)), ("COMMAND BUILDING", Rect.MinMaxRect(-18f, 85f, 18f, 121f)), ("BASE GROUNDS", Rect.MinMaxRect(-60f, 85f, 60f, 135f)), ("LANDING FIELD", Rect.MinMaxRect(-60f, 135f, 60f, 260f)) }
            });
            Soldiers.Repose("after wiring");

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true), new EditorBuildSettingsScene(FeelRoomBuilder.ScenePath, true), new EditorBuildSettingsScene(BaseBuilder.ScenePath, true) };
            AssetDatabase.SaveAssets();
            long triangles = 0;
            foreach (MeshFilter part in world.GetComponentsInChildren<MeshFilter>())
                if (part.sharedMesh != null) triangles += part.sharedMesh.triangles.LongLength / 3;
            Debug.Log($"[MapBuilder] done: {world.GetComponentsInChildren<MeshRenderer>().Length} shapes, {triangles} triangles in the whole map");
            Free("saving");
            FeelRoomBuilder.Build(); // uses the sky and film look written above
        }

        /// <summary>This PC has 8 GB: big scan pictures leave the memory as soon as a step is done.</summary>
        static void Free(string after)
        {
            foreach (Texture2D t in Resources.FindObjectsOfTypeAll<Texture2D>())
                if (EditorUtility.IsPersistent(t) && AssetDatabase.GetAssetPath(t).StartsWith(Scans.Folder)) Resources.UnloadAsset(t); // comes back by itself when a camera needs it
            System.GC.Collect();
            Debug.Log($"[MapBuilder] memory after {after}: {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() >> 20} MB");
        }

        /// <summary>Crates, containers and barriers throw the shadow of a plain box. It looks the same and costs a hundredth.</summary>
        static void SimpleShadows(Scenery scenery, MapData map)
        {
            foreach (MeshRenderer part in scenery.Root.GetComponentsInChildren<MeshRenderer>())
            {
                string paint = part.sharedMaterial.name;
                if (paint == "Crate" || paint == "Wood" || paint.StartsWith("Container") || paint.StartsWith("Barrier") || part.name.StartsWith("Far "))
                    part.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            foreach (MapData.Container c in map.containers)
            {
                bool turned = Mathf.Abs(c.rot - 90f) < 1f;
                Shade(c.x, c.z, turned ? map.container.width : c.length, turned ? c.length : map.container.width, map.container.height * (c.stacked ? 2f : 1f));
            }
            foreach (MapData.Block b in map.cover) if (!b.kind.Contains("rock")) Shade(b.x, b.z, b.w, b.d, b.h);

            void Shade(float x, float z, float w, float d, float h)
            {
                GameObject box = scenery.Place($"Shadow {w} {d} {h}", () => { var k = new MeshKit(); k.Box(new Vector3(0f, h * 0.48f, 0f), new Vector3(w * 0.96f, h * 0.96f, d * 0.96f)); return k; }, "Crate", new Vector3(x, 0f, z));
                box.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
        }

        static void BuildGround(Blockout kit, Transform world, MapData map)
        {
            kit.Box(world, "Ground", new Vector3(0f, -0.5f, 82.5f), new Vector3(120f, 1f, 205f), Snow);
            MapData.Round pad = map.building.pad;
            kit.Shape(PrimitiveType.Cylinder, world, "RoofPad", new Vector3(pad.x, pad.y + 0.02f, pad.z), new Vector3(pad.radius * 2f, 0.02f, pad.radius * 2f), "PadBase");
        }

        static void BuildYard(Blockout kit, Transform world, MapData map)
        {
            Transform yard = Blockout.Group("Yard", world);
            MapData.Fence fence = map.fence;
            float gapLeft = fence.gapCentreX - fence.gapWidth * 0.5f, gapRight = fence.gapCentreX + fence.gapWidth * 0.5f;
            Fence(fence.x[0], gapLeft);
            Fence(gapRight, fence.x[1]);

            CargoSolids(kit, yard, map);
            foreach (MapData.Block b in map.perimeterWalls)
                kit.Box(yard, "Perimeter", new Vector3(b.x, b.h * 0.5f, b.z), new Vector3(b.w, b.h, b.d), "ConcreteYard");

            void Fence(float from, float to) =>
                kit.Box(yard, "Fence", new Vector3((from + to) * 0.5f, fence.height * 0.5f, fence.z), new Vector3(to - from, fence.height, 0.1f), Hidden);
        }

        /// <summary>What stops bodies, bullets and eyes. Scenery.Cargo draws the same things.</summary>
        public static void CargoSolids(Blockout kit, Transform yard, MapData map)
        {
            foreach (MapData.Container c in map.containers)
            {
                bool turned = Mathf.Abs(c.rot - 90f) < 1f;
                var size = new Vector3(turned ? map.container.width : c.length, map.container.height, turned ? c.length : map.container.width);
                for (int level = 0; level < (c.stacked ? 2 : 1); level++)
                    kit.Box(yard, $"Container {c.id}", new Vector3(c.x, size.y * (level + 0.5f), c.z), size, Hidden);
            }
            foreach (MapData.Block b in map.cover)
                kit.Box(yard, b.kind, new Vector3(b.x, b.h * 0.5f, b.z), new Vector3(b.w, b.h, b.d), Hidden);
        }

        /// <summary>Every doorway inside the building. Enemies use both sides of them as cover.</summary>
        public static readonly (string wall, bool alongZ, float line, float centre, float width, float floor)[] Doors =
        {
            ("Hall wall", false, 97f, -10f, 1.6f, 0f), ("Hall wall", false, 97f, 0f, 2.8f, 0f), ("Hall wall", false, 97f, 10f, 1.6f, 0f),
            ("Server wall", true, -1.6f, 104f, 1.6f, 0f), ("Server wall", true, -1.6f, 115f, 1.6f, 0f), ("Office wall", true, 1.6f, 103f, 1.6f, 0f), ("Stair hall wall", false, 110f, 6f, 1.6f, 0f),
            ("Control room wall", true, 8f, 95f, 1.6f, 4f), ("Control room wall", true, 8f, 105f, 1.6f, 4f), ("Control room wall", true, 8f, 118.85f, 1.6f, 4f)
        };

        static Blockout.Gap[] DoorsIn(string wall) => Doors.Where(d => d.wall == wall).Select(d => new Blockout.Gap(d.centre, d.width)).ToArray();

        static void BuildBuilding(Blockout kit, Transform root, MapData map, Scenery scenery)
        {
            MapData.Building b = map.building;
            float west = b.x[0], east = b.x[1], south = b.z[0], north = b.z[1], floor = b.floorHeight, roof = b.roofY;
            float in_ = Wall * 0.5f;

            // Outer walls
            kit.Wall(root, "South wall", false, south + in_, west, east, 0f, floor, Wall, Concrete, new Blockout.Gap(b.mainDoor.x, b.mainDoor.width));
            UpperWindows("South wall", false, south + in_, west, east, new Blockout.Gap(-13f, 6f), new Blockout.Gap(-5f, 6f), new Blockout.Gap(3f, 6f), new Blockout.Gap(13f, 3f));
            kit.Wall(root, "North wall", false, north - in_, west, east, 0f, roof, Wall, Concrete);
            kit.Wall(root, "West wall", true, west + in_, south, north, 0f, floor, Wall, Concrete);
            UpperWindows("West wall", true, west + in_, south, north, new Blockout.Gap(97f, 6f), new Blockout.Gap(107f, 6f));
            kit.Wall(root, "East wall", true, east - in_, south, north, 0f, roof, Wall, Concrete, new Blockout.Gap(b.eastDoor.z, b.eastDoor.width));

            // Ground floor: hall, corridor 3 m wide, server room west, office east, stair hall north-east
            float walls = floor - Slab;
            kit.Wall(root, "Hall wall", false, 97f, west, east, 0f, walls, 0.2f, Steel, DoorsIn("Hall wall"));
            kit.Wall(root, "Server wall", true, -1.6f, 97f, north, 0f, walls, 0.2f, Steel, DoorsIn("Server wall"));
            kit.Wall(root, "Office wall", true, 1.6f, 97f, 110f, 0f, walls, 0.2f, Steel, DoorsIn("Office wall"));
            kit.Wall(root, "Stair hall wall", false, 110f, 1.6f, east, 0f, walls, 0.2f, Steel, DoorsIn("Stair hall wall"));

            // Upper floor: control room with two small rooms on the east side
            kit.Wall(root, "Control room wall", true, 8f, south, north, floor, walls, 0.2f, Steel, DoorsIn("Control room wall"));
            kit.Wall(root, "Small rooms wall", false, 100f, 8f, east, floor, walls, 0.2f, Steel);
            kit.Wall(root, "Upper stair wall", false, 110f, 8f, east, floor, walls, 0.2f, Steel);

            FloorWithHole(kit, root, "Upper floor", b, floor, LaneA);
            FloorWithHole(kit, root, "Roof", b, roof, LaneB);
            float tread = (StairNorth - StairSouth) / 20f;
            kit.Stairs(root, "Stair A", new Vector3(LaneA, 0f, StairSouth), Vector3.forward, LaneWidth, floor, 20, tread, Hidden);
            kit.Stairs(root, "Stair B", new Vector3(LaneB, floor, StairNorth), Vector3.back, LaneWidth, roof - floor, 20, tread, Hidden);
            Rooms.Stair(scenery, "Stair flight A", new Vector3(LaneA, 0f, StairSouth), Vector3.forward, LaneWidth, floor, 20, tread);
            Rooms.Stair(scenery, "Stair flight B", new Vector3(LaneB, floor, StairNorth), Vector3.back, LaneWidth, roof - floor, 20, tread);

            // Roof: low wall with an opening for the outside stairs, and rails round the stair hole
            const float exitX = 11f, exitWidth = 1.8f;
            kit.Wall(root, "Parapet", false, south + in_, west, east, roof, b.parapet, Wall, Concrete);
            kit.Wall(root, "Parapet", true, west + in_, south, north, roof, b.parapet, Wall, Concrete);
            kit.Wall(root, "Parapet", true, east - in_, south, north, roof, b.parapet, Wall, Concrete);
            kit.Wall(root, "Parapet", false, north - in_, west, exitX - exitWidth * 0.5f, roof, b.parapet, Wall, Concrete);
            kit.Wall(root, "Parapet", false, north - in_, exitX + exitWidth * 0.5f, east, roof, b.parapet, Wall, Concrete);
            float railWest = LaneB - LaneWidth * 0.5f - 0.05f, railEast = LaneB + LaneWidth * 0.5f + 0.05f;
            kit.Wall(root, "Stair rail", true, railWest, StairSouth, StairNorth, roof, b.parapet, 0.1f, Hidden);
            kit.Wall(root, "Stair rail", true, railEast, StairSouth, StairNorth, roof, b.parapet, 0.1f, Hidden);
            kit.Wall(root, "Stair rail", false, StairNorth, railWest, railEast, roof, b.parapet, 0.1f, Hidden);

            // Outside stairs on the north wall, climbing east to a platform level with the roof
            const int outsideSteps = 40;
            const float outsideTread = 0.28f, outsideWidth = 1.8f;
            float outsideZ = north + outsideWidth * 0.5f, platformWest = exitX - exitWidth * 0.5f;
            var foot = new Vector3(platformWest - outsideSteps * outsideTread, 0f, outsideZ);
            kit.Stairs(root, "Outside stair", foot, Vector3.right, outsideWidth, roof, outsideSteps, outsideTread, Hidden);
            Rooms.Stair(scenery, "Stair flight outside", foot, Vector3.right, outsideWidth, roof, outsideSteps, outsideTread);
            kit.Box(root, "Outside platform", new Vector3(exitX, roof - 0.1f, outsideZ), new Vector3(exitWidth, 0.2f, outsideWidth), "StairsOutside");
            kit.Wall(root, "Platform rail", true, exitX + exitWidth * 0.5f, north, north + outsideWidth, roof, b.parapet, 0.1f, Hidden);
            kit.Wall(root, "Platform rail", false, north + outsideWidth, platformWest, exitX + exitWidth * 0.5f, roof, b.parapet, 0.1f, Hidden);

            scenery.Rail("Rail hole west", new Vector3(railWest, roof, StairSouth), new Vector3(railWest, roof, StairNorth), b.parapet);
            scenery.Rail("Rail hole east", new Vector3(railEast, roof, StairSouth), new Vector3(railEast, roof, StairNorth), b.parapet);
            scenery.Rail("Rail hole north", new Vector3(railWest, roof, StairNorth), new Vector3(railEast, roof, StairNorth), b.parapet);
            scenery.Rail("Rail platform east", new Vector3(exitX + exitWidth * 0.5f, roof, north), new Vector3(exitX + exitWidth * 0.5f, roof, north + outsideWidth), b.parapet);
            scenery.Rail("Rail platform north", new Vector3(platformWest, roof, north + outsideWidth), new Vector3(exitX + exitWidth * 0.5f, roof, north + outsideWidth), b.parapet);
            scenery.Rail("Rail stair", foot + Vector3.forward * outsideWidth * 0.5f, new Vector3(platformWest, roof, north + outsideWidth), b.parapet);

            // Ground floor finish, a little above the snow
            kit.Box(root, "Ground floor", new Vector3((west + east) * 0.5f, -0.04f, (south + north) * 0.5f), new Vector3(east - west, 0.1f, north - south), Barrier);

            Vector3[] lamps =
            {
                new Vector3(-6f, 3.2f, 93.5f), new Vector3(9f, 3.2f, 93.5f), new Vector3(0f, 3.2f, 101f), new Vector3(0f, 3.2f, 112f),
                new Vector3(-10f, 3.2f, 104f), new Vector3(-10f, 3.2f, 114f), new Vector3(10f, 3.2f, 103.5f), new Vector3(8f, 3.2f, 115f), new Vector3(12.2f, 3.2f, 111.8f),
                new Vector3(-10f, 7.2f, 98f), new Vector3(-10f, 7.2f, 112f), new Vector3(2f, 7.2f, 98f), new Vector3(2f, 7.2f, 112f),
                new Vector3(13f, 7.2f, 95f), new Vector3(13f, 7.2f, 105f), new Vector3(10f, 7.2f, 115f)
            };
            foreach (Vector3 lamp in lamps) Lamp(root, lamp);
            scenery.Interior(lamps);
            Rooms.Furnish(scenery);

            void UpperWindows(string name, bool alongZ, float line, float from, float to, params Blockout.Gap[] windows)
            {
                const float sill = 1f, glass = 2.2f;
                kit.Wall(root, name, alongZ, line, from, to, floor, sill, Wall, Concrete);
                kit.Wall(root, name, alongZ, line, from, to, floor + sill, glass, Wall, Concrete, windows);
                kit.Wall(root, name, alongZ, line, from, to, floor + sill + glass, floor - sill - glass, Wall, Concrete);
            }

            // Radar dome on its drum
            MapData.Round dome = b.dome;
            kit.Shape(PrimitiveType.Cylinder, root, "Dome drum", new Vector3(dome.x, dome.y + Scenery.DomeBlock + 1f, dome.z), new Vector3(dome.radius * 1.5f, 1f, dome.radius * 1.5f), Hidden);
            kit.Shape(PrimitiveType.Sphere, root, "Radar dome", new Vector3(dome.x, dome.y + Scenery.DomeBlock + 5.5f, dome.z), Vector3.one * (dome.radius * 2f), Hidden);
        }

        static void Lamp(Transform parent, Vector3 position)
        {
            Transform lamp = Blockout.Group("Work light", parent);
            lamp.position = position;
            var light = lamp.gameObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(0.90f, 0.94f, 1f);
            light.intensity = 20f;
            light.range = 14f;
            light.shadows = LightShadows.None;
        }

        /// <summary>A floor whose top is at topY, open above one stair lane.</summary>
        static void FloorWithHole(Blockout kit, Transform root, string name, MapData.Building b, float topY, float lane)
        {
            float holeWest = lane - LaneWidth * 0.5f, holeEast = lane + LaneWidth * 0.5f;
            Piece(b.x[0], b.x[1], b.z[0], StairSouth);
            Piece(b.x[0], b.x[1], StairNorth, b.z[1]);
            Piece(b.x[0], holeWest, StairSouth, StairNorth);
            Piece(holeEast, b.x[1], StairSouth, StairNorth);

            void Piece(float x0, float x1, float z0, float z1)
            {
                kit.Box(root, name, new Vector3((x0 + x1) * 0.5f, topY - Slab * 0.25f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, Slab * 0.5f, z1 - z0), topY < b.roofY ? "Floor" : Concrete);
                // The room below sees painted plaster, not the floor from underneath
                kit.Box(root, name + " ceiling", new Vector3((x0 + x1) * 0.5f, topY - Slab * 0.75f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, Slab * 0.5f, z1 - z0), Steel);
            }
        }

        static void BuildBoundaries(Transform world, MapData map)
        {
            Transform root = Blockout.Group("Boundaries", world);
            Sides(map.areas.forest, map.areas.forest.z[0], map.areas.forest.z[1]);
            Sides(map.areas.yard, map.areas.yard.z[0], map.areas.apron.z[1]);
            Sides(map.areas.escape, map.areas.escape.z[0], map.areas.escape.z[1]);
            Ends(map.areas.forest, map.areas.forest.z[0]);
            Ends(map.areas.escape, map.areas.escape.z[1]);

            void Sides(MapData.Area a, float z0, float z1)
            {
                foreach (float x in a.x)
                    Blockout.InvisibleWall(root, new Vector3(x + Mathf.Sign(x) * 0.5f, 6f, (z0 + z1) * 0.5f), new Vector3(1f, 14f, z1 - z0 + 1f));
            }
            void Ends(MapData.Area a, float z) =>
                Blockout.InvisibleWall(root, new Vector3(0f, 6f, z + (z < 80f ? -0.5f : 0.5f)), new Vector3(a.x[1] - a.x[0] + 2f, 14f, 1f));
        }

        public static void BakeNavMesh(Transform world, string path)
        {
            var surface = world.gameObject.AddComponent<NavMeshSurface>();
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.overrideVoxelSize = true;
            surface.voxelSize = 0.1f; // fine enough for 1.6 m doors
            surface.BuildNavMesh();
            Retry.Write(() =>
            {
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(surface.navMeshData, path);
            });
        }
    }
}
