using System.Collections.Generic;
using System.Linq;
using Game.AI;
using Game.Mission;
using Game.Player;
using Game.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using static Game.EditorTools.PlayerBuilder;

namespace Game.EditorTools
{
    /// <summary>
    /// Studio step B: one room, one rifle, one guard. The same player, rifle and guard as in the mission, made by the same code.
    /// Left: boards at 10, 20 and 30 m, marked by one, two and three lines. Right, behind the wall: one patrolling guard and cover. The far door leads to the mission.
    /// </summary>
    public static class FeelRoomBuilder
    {
        public const string ScenePath = "Assets/_Game/Scenes/FeelRoom.unity";
        const float South = 200f, North = 246f, Half = 12f, High = 5f, Line = 208f, Screen = 213f, Divider = -4f;

        static readonly MapData Plan = new MapData
        {
            container = new MapData.ContainerSize { width = 2.44f, height = 2.6f },
            containers = new[] { new MapData.Container { id = 1, x = 1f, z = 224f, length = 6.06f, rot = 90f } },
            cover = new[] { Low(8f, 219f), Low(6f, 229.5f), Low(9.8f, 234f), Low(0f, 234f), Low(5f, 239f) }
        };

        static MapData.Block Low(float x, float z) => new MapData.Block { kind = "barrier", x = x, z = z, w = 2.6f, d = 0.7f, h = 1.1f };

        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Transform world = Blockout.Group("World");
            var kit = new Blockout();
            var scenery = new Scenery(world, Plan, ArtTextures.Folder + "/FeelRoomMeshes.asset");
            var sizes = new Dictionary<Vector3, Mesh>();
            kit.Fine = size => sizes.TryGetValue(size, out Mesh mesh) ? mesh : sizes[size] = scenery.Keep(RoomDressing.Fine(size).ToMesh($"Box {size}"));
            Walls(kit, world, scenery);
            RoomDressing.Build(kit, scenery, world, South, North, Half, High, Line, Screen, Divider);
            MapBuilder.CargoSolids(kit, Blockout.Group("Yard", world), Plan);
            scenery.Cargo();
            Scenery.Light(world, reuse: true, day: true);
            MeshFilter[] shapes = world.GetComponentsInChildren<MeshFilter>();
            BakedShade.Bake(shapes.Where(s => s.GetComponent<MeshRenderer>().sharedMaterial.name != "Tree"), 1.7f, 0.10f, shapes.Where(s => s.GetComponent<MeshRenderer>().shadowCastingMode != ShadowCastingMode.Off && s.GetComponent<MeshRenderer>().sharedMaterial.name != "Tree"));
            MapBuilder.BakeNavMesh(world, "Assets/_Game/Scenes/FeelRoom_NavMesh.asset");
            Boards(kit, scenery);

            Transform eye = PlayerBuilder.Build(new Vector3(-1f, 0f, 203f), new Vector3(-5f, 0f, 240f));
            Transform weapon = Gear.Rifle(scenery, eye);
            foreach (Transform part in weapon.GetComponentsInChildren<Transform>()) part.gameObject.isStatic = false;
            Soldiers.One(scenery, weapon, "Room guard", new Vector3(3f, 0f, 243f), 180f, new Vector3(9f, 0f, 225f));
            Soldiers.Repose("after dressing");
            CombatBuilder.Build(scenery, Plan, world, eye, weapon, new CombatBuilder.Course
            {
                Name = "Feel room", Area = UnityEngine.Rect.MinMaxRect(-16f, 196f, 16f, 252f),
                Goals = new[]
                {
                    ("Shoot down five targets", "Target", 5, Vector3.zero, 0f), ("Go to the training yard", "", 0, new Vector3(9.5f, 0f, 215.5f), 2.5f),
                    ("Take out the guard", "Guard", 1, Vector3.zero, 0f), ("Leave through the far door", "", 0, new Vector3(9f, 0f, 246f), 1f)
                },
                Places = new[] { ("FIRING STAND", UnityEngine.Rect.MinMaxRect(-14f, 198f, 14f, Line)), ("SHOOTING RANGE", UnityEngine.Rect.MinMaxRect(-14f, Line, Divider, 250f)), ("TRAINING YARD", UnityEngine.Rect.MinMaxRect(Divider, Line, 14f, 252f)) }
            }, new[] { ("Room guard", Vector3.zero, Vector3.zero, 1f, false) });
            Soldiers.Repose("after wiring");
            Guards(eye.GetComponentInParent<PlayerMotor>());

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[MapBuilder] feel room done");
        }

        static void Walls(Blockout kit, Transform world, Scenery scenery)
        {
            float middle = (South + North) * 0.5f;
            kit.Box(world, "Room floor", new Vector3(0f, -0.25f, middle + 2f), new Vector3(Half * 2f + 1f, 0.5f, North - South + 6f), "Apron");
            kit.Wall(world, "Room wall", true, -Half, South, North, 0f, High, 0.3f, "WallConcrete");
            kit.Wall(world, "Room wall", true, Half, South, North, 0f, High, 0.3f, "WallConcrete");
            kit.Wall(world, "Room wall", false, South, -Half, Half, 0f, High, 0.3f, "WallConcrete");
            kit.Wall(world, "Room wall", false, North, -Half, Half, 0f, High, 0.3f, "WallConcrete", new Blockout.Gap(9f, 2f));
            kit.Wall(world, "Guard wall", false, Screen, Divider, Half, 0f, 3f, 0.3f, "WallBlocks", new Blockout.Gap(9.5f, 2f));
            kit.Wall(world, "Range wall", true, Divider, Screen, North, 0f, 3f, 0.3f, "WallBlocks");
            kit.Box(world, "Room roof", new Vector3(0f, High + 0.15f, (South + Line) * 0.5f), new Vector3(Half * 2f + 0.3f, 0.3f, Line - South), "WallConcrete");

            // A short passage behind the far door, so nobody looks out of the world
            foreach (float x in new[] { 7.7f, 10.3f }) kit.Wall(world, "Passage", true, x, North, North + 4f, 0f, 2.6f, 0.3f, "WallConcrete");
            kit.Wall(world, "Passage", false, North + 4f, 7.7f, 10.3f, 0f, 2.6f, 0.3f, "WallConcrete");
            kit.Box(world, "Passage roof", new Vector3(9f, 2.7f, North + 2f), new Vector3(3f, 0.2f, 4.2f), "WallConcrete");

            Lamp(new Vector3(-6f, High - 0.08f, 204f), 14f);
            Lamp(new Vector3(6f, High - 0.08f, 204f), 14f);
            Lamp(new Vector3(9f, 2.52f, North + 1.2f), 6f);

            kit.Box(world, "Firing line", new Vector3((Divider - Half) * 0.5f, 0.005f, Line), new Vector3(Divider + Half - 0.4f, 0.01f, 0.14f), "LinePaint");
            for (int tens = 1; tens <= 3; tens++)
                for (int i = 0; i < tens; i++)
                    kit.Box(world, "Distance line", new Vector3((Divider - Half) * 0.5f, 0.005f, Line + tens * 10f - 0.8f - i * 0.4f), new Vector3(Divider + Half - 0.4f, 0.01f, 0.14f), "LinePaint");

            void Lamp(Vector3 at, float strength)
            {
                kit.Box(world, "Lamp", at, new Vector3(1.4f, 0.06f, 0.22f), "LampCold");
                scenery.PointLight(at + Vector3.down * 0.7f, new Color(0.84f, 0.91f, 1f), strength, 11f);
            }
        }

        static void Boards(Blockout kit, Scenery scenery)
        {
            Transform range = Blockout.Group("Range");
            Mesh steelBody = scenery.Keep(RoomDressing.SteelBody().ToMesh("Steel body")), steelHead = scenery.Keep(RoomDressing.SteelHead().ToMesh("Steel head"));
            foreach (var (x, distance) in new[] { (-10.8f, 10f), (-9.4f, 10f), (-8.4f, 20f), (-7.2f, 20f), (-6.2f, 30f), (-5.0f, 30f) })
            {
                Transform board = Blockout.Group("Board", range);
                board.position = new Vector3(x, 0f, Line + distance);
                board.gameObject.layer = GameLayers.Soldier;
                board.gameObject.AddComponent<Rigidbody>().isKinematic = true;
                var target = board.gameObject.AddComponent<PracticeTarget>();
                foreach (bool head in new[] { false, true })
                {
                    GameObject part = kit.Box(board, head ? "Head" : "Body", board.position + Vector3.up * (head ? 1.62f : 0.95f), head ? new Vector3(0.24f, 0.28f, 0.05f) : new Vector3(0.48f, 1.0f, 0.05f), head ? "SignRed" : "TargetSteel");
                    part.GetComponent<MeshFilter>().sharedMesh = head ? steelHead : steelBody;
                    part.isStatic = false;
                    part.layer = GameLayers.Soldier;
                    var area = part.AddComponent<HitArea>();
                    Set(area, "owner", target);
                    var data = new SerializedObject(area);
                    data.FindProperty("head").boolValue = head;
                    data.ApplyModifiedPropertiesWithoutUndo();
                }
                foreach (float side in new[] { -0.16f, 0.16f }) kit.Box(board, "Leg", board.position + new Vector3(side, 0.23f, 0.03f), new Vector3(0.05f, 0.46f, 0.04f), "DarkMetal").isStatic = false;
            }
        }

        static void Guards(PlayerMotor player)
        {
            var squad = Object.FindFirstObjectByType<Squad>();
            foreach (EnemyBrain member in squad.Members) member.transform.SetParent(squad.transform, true);
            squad.gameObject.SetActive(false);
            var room = new GameObject("Feel room").AddComponent<FeelRoom>();
            Set(room, "template", squad);
            Set(room, "player", player);
            var data = new SerializedObject(room);
            data.FindProperty("exitLine").floatValue = North + 1.5f;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
