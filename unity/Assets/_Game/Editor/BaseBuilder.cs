using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Home;
using Game.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using static Game.EditorTools.PlayerBuilder;

namespace Game.EditorTools
{
    /// <summary>My Base: one warm barrack room with a bed, a kitchen, a work place and a team corner. It is the first scene of the game.</summary>
    public static class BaseBuilder
    {
        public const string ScenePath = "Assets/_Game/Scenes/MyBase.unity";
        // Inside the box where the materials know no snow
        const float West = -8f, East = 8f, South = 98f, North = 105f, High = 3.2f;

        public static void Build()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            MapData_Materials();
            Transform world = Blockout.Group("World");
            var kit = new Blockout();
            var scenery = new Scenery(world, new Game.Mission.MapData(), ArtTextures.Folder + "/BaseMeshes.asset");
            Shell(kit, world, scenery);
            Furniture(scenery);
            Scenery.Light(world, reuse: true, day: true);
            Light sun = RenderSettings.sun;
            sun.transform.rotation = Quaternion.Euler(24f, 152f, 0f); // through the north windows
            RenderSettings.fogDensity = 0f;
            Light[] lamps = { Lamp(scenery, -5f, 101.5f), Lamp(scenery, 0f, 101.5f), Lamp(scenery, 5f, 101.5f) };

            var eye = new GameObject("View") { tag = "MainCamera" };
            var camera = eye.AddComponent<Camera>();
            camera.nearClipPlane = 0.05f; camera.farClipPlane = 200f; camera.fieldOfView = 74f;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            eye.AddComponent<AudioListener>();

            Transform places = Blockout.Group("Places");
            Transform[] stops =
            {
                Stop("BEDROOM", new Vector3(-3.1f, 1.6f, 99.2f), new Vector3(-6.6f, 0.9f, 103.8f)), Stop("KITCHEN", new Vector3(-1.2f, 1.6f, 101.6f), new Vector3(-1.4f, 1.0f, 98f)),
                Stop("RADAR ROOM", new Vector3(1.0f, 1.6f, 100.6f), new Vector3(3.0f, 1.0f, 105f)), Stop("TEAM ROOM", new Vector3(3.2f, 1.6f, 102.6f), new Vector3(7.6f, 1.15f, 100.6f))
            };
            Transform Stop(string name, Vector3 at, Vector3 look)
            {
                Transform t = Blockout.Group(name, places);
                t.SetPositionAndRotation(at, Quaternion.LookRotation(look - at));
                return t;
            }
            eye.transform.SetPositionAndRotation(stops[0].position, stops[0].rotation);

            var light = new GameObject("Day light").AddComponent<HomeLight>();
            Set(light, "sun", sun); SetAll(light, "lamps", lamps);
            PhotoWall wall = Wall(scenery);
            Screens(camera, eye.transform, stops, wall);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[BaseBuilder] done");
        }

        /// <summary>The mission writes the materials. Here they are only checked.</summary>
        static void MapData_Materials()
        {
            if (AssetDatabase.LoadAssetAtPath<Material>($"{ArtTextures.Folder}/Scan sofa_02.mat") == null) ArtMaterials.WriteAll(MapBuilder.LoadMap());
        }

        static void Shell(Blockout kit, Transform world, Scenery scenery)
        {
            float x = (West + East) * 0.5f, z = (South + North) * 0.5f, w = East - West, d = North - South;
            kit.Box(world, "Floor", new Vector3(x, -0.1f, z), new Vector3(w + 0.6f, 0.2f, d + 0.6f), "Floor");
            kit.Box(world, "Ceiling", new Vector3(x, High + 0.1f, z), new Vector3(w + 0.6f, 0.2f, d + 0.6f), "Concrete");
            kit.Wall(world, "South wall", false, South - 0.15f, West, East, 0f, High, 0.3f, "Interior");
            kit.Wall(world, "West wall", true, West - 0.15f, South - 0.3f, North + 0.3f, 0f, High, 0.3f, "Interior");
            kit.Wall(world, "East wall", true, East + 0.15f, South - 0.3f, North + 0.3f, 0f, High, 0.3f, "Interior");
            float[] windows = { -3.4f, 0.4f, 5.4f };
            const float sill = 1.15f, glass = 1.35f, wide = 1.9f;
            kit.Wall(world, "North wall", false, North + 0.15f, West, East, 0f, sill, 0.3f, "Interior");
            float from = West;
            foreach (float c in windows) { kit.Wall(world, "North wall", false, North + 0.15f, from, c - wide * 0.5f, sill, glass, 0.3f, "Interior"); from = c + wide * 0.5f; }
            kit.Wall(world, "North wall", false, North + 0.15f, from, East, sill, glass, 0.3f, "Interior");
            kit.Wall(world, "North wall", false, North + 0.15f, West, East, sill + glass, High - sill - glass, 0.3f, "Interior");
            scenery.Place("Window frame", () =>
            {
                var k = new MeshKit();
                foreach (float s in new[] { -1f, 0f, 1f }) k.Bevel(new Vector3(s * (wide * 0.5f - 0.04f), glass * 0.5f, 0f), new Vector3(0.07f, glass, 0.09f), 0.01f);
                foreach (float y in new[] { 0.035f, glass - 0.035f }) k.Bevel(new Vector3(0f, y, 0f), new Vector3(wide, 0.07f, 0.09f), 0.01f);
                k.Bevel(new Vector3(0f, -0.02f, -0.2f), new Vector3(wide + 0.16f, 0.04f, 0.34f), 0.01f);
                return k;
            }, "DarkMetal", new Vector3(windows[0], sill, North + 0.12f));
            foreach (float c in windows.Skip(1)) scenery.Place("Window frame", null, "DarkMetal", new Vector3(c, sill, North + 0.12f));
            // Skirting keeps the wall and the floor apart
            scenery.Place("Skirting", () =>
            {
                var k = new MeshKit();
                k.Bevel(new Vector3(x, 0.06f, South + 0.012f), new Vector3(w, 0.12f, 0.024f), 0.005f); k.Bevel(new Vector3(x, 0.06f, North - 0.012f), new Vector3(w, 0.12f, 0.024f), 0.005f);
                k.Bevel(new Vector3(West + 0.012f, 0.06f, z), new Vector3(0.024f, 0.12f, d), 0.005f); k.Bevel(new Vector3(East - 0.012f, 0.06f, z), new Vector3(0.024f, 0.12f, d), 0.005f);
                return k;
            }, "DarkMetal", Vector3.zero);
        }

        static void Furniture(Scenery s)
        {
            // Bedroom
            s.Thing("vintage_day_bed", 60, new Vector3(-7.35f, 0f, 103.4f), 90f, 2f);
            s.Thing("painted_wooden_cabinet", 50, new Vector3(-5.7f, 0f, 104.7f), 180f, 0.85f);
            s.Thing("steel_frame_shelves_01", 160, new Vector3(-7.7f, 0f, 100.4f), 90f, 1.9f);
            s.Thing("cardboard_box_01", 10, new Vector3(-7.7f, 0.11f, 100.55f), 95f, 0.42f); s.Thing("cardboard_box_01", 10, new Vector3(-7.7f, 0.99f, 100.2f), 84f, 0.42f);
            s.Thing("potted_plant_04", 60, new Vector3(-5.7f, 0.845f, 104.7f), 20f, 0.3f);
            // Kitchen
            foreach (float x in new[] { -3.2f, -2.33f, 0.4f }) s.Thing("painted_wooden_cabinet", 50, new Vector3(x, 0f, South + 0.26f), 0f, 0.86f);
            s.Thing("wooden_table_02", 50, new Vector3(-0.95f, 0f, South + 0.5f), 0f, 1.2f);
            s.Thing("vintage_electric_kettle", 40, new Vector3(-2.35f, 0.852f, South + 0.26f), 30f, 0.28f);
            s.Thing("wall_clock", 50, new Vector3(-0.95f, 1.75f, South + 0.03f), 0f, 0.38f);
            s.Thing("SchoolChair_01", 50, new Vector3(-0.95f, 0f, South + 1.25f), 95f, 0.88f);
            // Radar room
            s.Thing("metal_office_desk", 60, new Vector3(3f, 0f, 104.5f), 180f, 1.6f);
            s.Thing("classic_laptop", 50, new Vector3(3.1f, 0.755f, 104.5f), 180f, 0.42f);
            s.Thing("SchoolChair_01", 50, new Vector3(3.05f, 0f, 103.7f), -98f, 0.88f);
            s.Thing("utility_box_01", 60, new Vector3(1.75f, 0f, 104.7f), 0f, 1.5f);
            // Team room
            s.Thing("sofa_02", 60, new Vector3(7.5f, 0f, 101.6f), -90f, 1.9f); s.Thing("sofa_02", 60, new Vector3(5.2f, 0f, South + 0.5f), 0f, 1.9f);
            s.Thing("modern_wooden_cabinet", 60, new Vector3(6.1f, 0f, 104.68f), 180f, 1.8f);
            s.Thing("potted_plant_04", 60, new Vector3(6.6f, 0.5f, 104.68f), 70f, 0.32f);
            s.Thing("wooden_table_02", 50, new Vector3(5.5f, 0f, 101.5f), 90f, 1.0f).transform.localScale *= 0.75f;
        }

        static Light Lamp(Scenery s, float x, float z)
        {
            GameObject shade = s.Thing("hanging_industrial_lamp", 60, new Vector3(x, 0f, z), 0f, 1.0f);
            shade.transform.position += Vector3.up * (High - shade.GetComponent<MeshRenderer>().bounds.max.y);
            var light = new GameObject("Lamp light").AddComponent<Light>();
            light.transform.position = new Vector3(x, High - 1.12f, z);
            light.type = LightType.Point; light.color = new Color(1f, 0.80f, 0.58f); light.intensity = 16f; light.range = 10f;
            return light;
        }

        static PhotoWall Wall(Scenery s)
        {
            string path = ArtTextures.Folder + "/PhotoPrint.mat";
            var paper = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (paper == null) AssetDatabase.CreateAsset(paper = new Material(Shader.Find("Universal Render Pipeline/Simple Lit")), path);
            Mesh sheet = s.Keep(Sheet());
            var root = new GameObject("Photo wall").AddComponent<PhotoWall>();
            var prints = new List<Object>();
            for (int i = 0; i < 8; i++)
            {
                var print = new GameObject($"Photo {i + 1}");
                print.transform.SetParent(root.transform, false);
                print.transform.SetPositionAndRotation(new Vector3(East - 0.012f, i < 4 ? 2.12f : 1.42f, 103.3f - i % 4 * 0.74f), Quaternion.Euler(0f, 90f, 0f));
                print.AddComponent<MeshFilter>().sharedMesh = sheet;
                var r = print.AddComponent<MeshRenderer>(); r.sharedMaterial = paper; r.shadowCastingMode = ShadowCastingMode.Off;
                print.SetActive(false);
                prints.Add(r);
            }
            SetAll(root, "prints", prints.ToArray());
            return root;
        }

        static Mesh Sheet() => new Mesh
        {
            name = "Photo sheet", vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(-0.5f, 0.5f), new Vector3(0.5f, 0.5f), new Vector3(0.5f, -0.5f) },
            uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, normals = Enumerable.Repeat(Vector3.back, 4).ToArray(), triangles = new[] { 0, 1, 2, 0, 2, 3 }
        };

        static readonly Color Plate = new Color(0.03f, 0.045f, 0.065f, 0.74f), Quiet = new Color(1f, 1f, 1f, 0.14f), Red = new Color(0.90f, 0.16f, 0.13f);

        static void Screens(Camera camera, Transform eye, Transform[] stops, PhotoWall wall)
        {
            var root = new GameObject("Base screen", typeof(Canvas), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            RectTransform content = Full("Content", root.transform);
            var group = content.gameObject.AddComponent<CanvasGroup>();
            Vector2 m = Vector2.one * 0.5f, low = new Vector2(0.5f, 0f), topLeft = Vector2.up, topRight = Vector2.one, right = new Vector2(1f, 0.5f), corner = Vector2.zero;
            Vector2 V(float x, float y) => new Vector2(x, y);

            // Home
            RectTransform home = Full("Home", content), glass = Full("Look area", home);
            AddImage(glass, null, 0f).raycastTarget = true;
            var walk = glass.gameObject.AddComponent<HomeCamera>();
            Set(walk, "eye", eye); Set(walk, "view", camera); SetAll(walk, "places", stops);
            RectTransform safe = Safe(home);
            RectTransform title = Words("Title", safe, "SILENT RADAR", 24, TextAnchor.MiddleLeft), line = Rect("Red line", safe);
            Place(title, topLeft, V(116f, -30f), V(200f, 34f), topLeft, V(116f, -28f), V(200f, 34f));
            Place(line, topLeft, V(44f, -50f), V(56f, 2f), topLeft, V(44f, -48f), V(56f, 2f));
            AddImage(line, null, 1f).color = Red;
            Button before = Key("Before", safe, "<", Plate), after = Key("After", safe, ">", Plate);
            RectTransform place = Words("Place", safe, "BEDROOM", 15, TextAnchor.MiddleCenter);
            Place(R(before), topLeft, V(40f, -88f), V(48f, 48f), topLeft, V(40f, -86f), V(48f, 48f));
            Place(place, topLeft, V(136f, -88f), V(136f, 44f), topLeft, V(136f, -86f), V(136f, 44f));
            Place(R(after), topLeft, V(232f, -88f), V(48f, 48f), topLeft, V(232f, -86f), V(48f, 48f));
            RectTransform card = Rect("Step", safe);
            Place(card, low, V(0f, 262f), V(328f, 142f), corner, V(182f, 86f), V(330f, 142f));
            AddImage(card, null, 1f).color = Plate;
            RectTransform stepWords = Words("Words", card, "", 16, TextAnchor.UpperLeft); Stretch(stepWords, 14f, 54f, 14f, 12f);
            Button stepDone = Key("Done", card, "Done", Color.white);
            RectTransform done = R(stepDone); done.anchorMin = done.anchorMax = V(1f, 0f); done.sizeDelta = V(110f, 44f); done.anchoredPosition = V(-63f, 29f);
            Button whatNow = Key("What now", safe, "What should I do now?", Color.white), add = Key("Add update", safe, "Add update", Plate), log = Key("My Log", safe, "My Log", Plate), mission = Key("Mission", safe, "Last Signal", Plate), training = Key("Training", safe, "Training", Plate);
            Place(R(whatNow), low, V(0f, 154f), V(328f, 54f), right, V(-138f, 112f), V(248f, 50f));
            Place(R(add), low, V(-84f, 95f), V(160f, 54f), right, V(-138f, 56f), V(248f, 50f));
            Place(R(log), low, V(84f, 95f), V(160f, 54f), right, V(-138f, 0f), V(248f, 50f));
            Place(R(mission), low, V(-84f, 36f), V(160f, 54f), right, V(-138f, -56f), V(248f, 50f));
            Place(R(training), low, V(84f, 36f), V(160f, 54f), right, V(-138f, -112f), V(248f, 50f));

            // Add an update
            RectTransform compose = Full("Add", content); Shade(compose, 0.88f); safe = Safe(compose);
            RectTransform addTitle = Words("Title", safe, "ADD UPDATE", 24, TextAnchor.MiddleCenter);
            Place(addTitle, m, V(0f, 286f), V(300f, 36f), m, V(-160f, 146f), V(300f, 32f));
            var types = new Button[HomeScreen.TypeNames.Length];
            for (int i = 0; i < types.Length; i++)
            {
                types[i] = Key(HomeScreen.TypeNames[i], safe, HomeScreen.TypeNames[i], Quiet, 13);
                float x = (i % 3 - 1) * 110f, y = i / 3 * 50f;
                if (i == 6) x = 0f;
                Place(R(types[i]), m, V(x, 236f - y), V(106f, 48f), m, V(-160f + (i == 6 ? 0f : (i % 3 - 1) * 101f), 102f - y), V(98f, 48f));
            }
            var feelings = new Button[HomeScreen.FeelingNames.Length];
            for (int i = 0; i < feelings.Length; i++)
            {
                feelings[i] = Key("Feeling " + HomeScreen.FeelingNames[i], safe, HomeScreen.FeelingNames[i], Quiet, 13);
                Place(R(feelings[i]), m, V((i - 2) * 66f, 78f), V(63f, 48f), m, V(-160f + (i - 2) * 61f, -56f), V(58f, 48f));
            }
            RectTransform box = Rect("Words", safe);
            Place(box, m, V(0f, -8f), V(328f, 108f), m, V(160f, 104f), V(300f, 100f));
            Image paper = AddImage(box, null, 1f); paper.color = new Color(1f, 1f, 1f, 0.10f); paper.raycastTarget = true;
            RectTransform typed = Label("Text", box, "", 16, TextAnchor.UpperLeft), hint = Label("Hint", box, "A few words, if you like", 16, TextAnchor.UpperLeft);
            Stretch(typed, 12f, 10f, 12f, 10f); Stretch(hint, 12f, 10f, 12f, 10f);
            hint.GetComponent<Text>().color = new Color(1f, 1f, 1f, 0.55f); typed.GetComponent<Text>().supportRichText = false;
            var input = box.gameObject.AddComponent<InputField>();
            input.textComponent = typed.GetComponent<Text>(); input.placeholder = hint.GetComponent<Text>(); input.lineType = InputField.LineType.MultiLineNewline; input.targetGraphic = paper;
            Button photosButton = Key("Add photos", safe, "Add photos", Quiet, 13);
            Place(R(photosButton), m, V(112f, -104f), V(104f, 52f), m, V(262f, 18f), V(96f, 50f));
            var slots = new Button[PlayerLog.MostPhotos];
            for (int i = 0; i < slots.Length; i++)
            {
                RectTransform slot = Rect($"Photo {i + 1}", safe);
                Place(slot, m, V(-138f + i * 55f, -104f), V(52f, 52f), m, V(34f + i * 51f, 18f), V(48f, 48f));
                slots[i] = slot.gameObject.AddComponent<Button>();
                slots[i].targetGraphic = slot.gameObject.AddComponent<RawImage>();
            }
            Button save = Key("Save", safe, "Save", Color.white), cancel = Key("Cancel", safe, "Cancel", Quiet);
            Place(R(save), m, V(0f, -170f), V(328f, 54f), m, V(160f, -46f), V(300f, 50f));
            Place(R(cancel), m, V(0f, -230f), V(328f, 50f), m, V(160f, -102f), V(300f, 50f));
            Place(Words("Private", safe, "Stays on this phone. Tap a photo to take it out.", 12, TextAnchor.MiddleCenter), m, V(0f, -274f), V(328f, 24f), m, V(-160f, -104f), V(300f, 24f));

            // The answer
            RectTransform answer = Full("Answer", content); Shade(answer, 0.80f); safe = Safe(answer);
            RectTransform speaker = Words("Speaker", safe, "", 13, TextAnchor.MiddleLeft), said = Words("Said", safe, "", 21, TextAnchor.UpperLeft), nextTitle = Words("Next title", safe, "", 13, TextAnchor.MiddleLeft), next = Words("Next", safe, "", 17, TextAnchor.UpperLeft);
            Place(speaker, m, V(0f, 190f), V(320f, 24f), m, V(-160f, 124f), V(290f, 24f));
            Place(said, m, V(0f, 98f), V(320f, 150f), m, V(-160f, 28f), V(290f, 160f));
            Place(nextTitle, m, V(0f, -8f), V(320f, 24f), m, V(160f, 124f), V(290f, 24f));
            Place(next, m, V(0f, -90f), V(320f, 130f), m, V(160f, 44f), V(290f, 130f));
            speaker.GetComponent<Text>().color = nextTitle.GetComponent<Text>().color = new Color(1f, 0.42f, 0.38f);
            Button answerDone = Key("Done", safe, "Done", Color.white), answerClose = Key("Close", safe, "Back to base", Quiet);
            Place(R(answerDone), m, V(0f, -192f), V(320f, 54f), m, V(160f, -58f), V(290f, 50f));
            Place(R(answerClose), m, V(0f, -252f), V(320f, 54f), m, V(160f, -114f), V(290f, 50f));

            // The log
            RectTransform diary = Full("Log", content); Shade(diary, 0.90f); safe = Safe(diary);
            Place(Words("Title", safe, "MY LOG", 24, TextAnchor.MiddleLeft), topLeft, V(76f, -34f), V(120f, 36f), topLeft, V(76f, -30f), V(120f, 36f));
            Button filter = Key("Filter", safe, "Show: all", Quiet, 14);
            Place(R(filter), topRight, V(-104f, -34f), V(176f, 48f), topRight, V(-104f, -30f), V(176f, 48f));
            RectTransform window = Rect("Window", safe); Stretch(window, 14f, 66f, 14f, 64f);
            window.gameObject.AddComponent<RectMask2D>();
            AddImage(window, null, 0f).raycastTarget = true;
            RectTransform list = Rect("List", window);
            list.anchorMin = Vector2.up; list.anchorMax = Vector2.one; list.pivot = V(0.5f, 1f); list.offsetMin = list.offsetMax = Vector2.zero;
            Column(list.gameObject, 14f);
            list.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = window.gameObject.AddComponent<ScrollRect>();
            scroll.content = list; scroll.viewport = window; scroll.horizontal = false; scroll.scrollSensitivity = 30f;

            RectTransform row = Rect("Row", list);
            Column(row.gameObject, 6f);
            Words("Day", row, "", 13, TextAnchor.LowerLeft).GetComponent<Text>().color = new Color(1f, 1f, 1f, 0.62f);
            Words("Head", row, "", 14, TextAnchor.MiddleLeft);
            Words("Text", row, "", 16, TextAnchor.UpperLeft).GetComponent<Text>().supportRichText = false;
            RectTransform strip = Rect("Photos", row); Across(strip.gameObject);
            for (int i = 0; i < PlayerLog.MostPhotos; i++) { RectTransform frame = Rect("Photo", strip); frame.gameObject.AddComponent<RawImage>().raycastTarget = false; Size(frame, 70f, 70f); }
            RectTransform keys = Rect("Keys", row); Across(keys.gameObject);
            Size(R(Key("Change", keys, "Change", Quiet, 13)), 96f, 48f); Size(R(Key("Delete", keys, "Delete", Quiet, 13)), 150f, 48f);
            Button more = Key("More", list, "Show more", Quiet, 14); Size(R(more), 0f, 48f);

            RectTransform empty = Words("Empty", safe, "Nothing here yet. Your updates stay on this phone.", 15, TextAnchor.MiddleCenter);
            Place(empty, m, Vector2.zero, V(300f, 60f), m, Vector2.zero, V(420f, 60f));
            Button logBack = Key("Back", safe, "Back", Color.white), deleteAll = Key("Delete all", safe, "Delete all", Quiet, 14);
            Place(R(logBack), low, V(-84f, 34f), V(160f, 50f), low, V(-130f, 33f), V(240f, 50f));
            Place(R(deleteAll), low, V(84f, 34f), V(160f, 50f), low, V(130f, 33f), V(240f, 50f));

            var screen = root.AddComponent<HomeScreen>();
            Set(screen, "walk", walk); Set(screen, "wall", wall); Set(screen, "picker", root.AddComponent<PhotoPicker>());
            SetAll(screen, "pages", new Object[] { home.gameObject, compose.gameObject, answer.gameObject, diary.gameObject });
            foreach (var (field, value) in new (string, Object)[]
            {
                ("before", before), ("after", after), ("whatNow", whatNow), ("addUpdate", add), ("openLog", log), ("mission", mission), ("training", training), ("placeName", T(place)), ("stepWords", T(stepWords)), ("card", card.gameObject), ("stepDone", stepDone),
                ("addTitle", T(addTitle)), ("words", input), ("addPhotos", photosButton), ("save", save), ("cancel", cancel), ("speaker", T(speaker)), ("answerWords", T(said)), ("nextTitle", T(nextTitle)), ("nextWords", T(next)),
                ("answerDone", answerDone), ("answerClose", answerClose), ("list", list), ("row", row.gameObject), ("empty", T(empty)), ("filter", filter), ("more", more), ("deleteAll", deleteAll), ("logBack", logBack)
            }) Set(screen, field, value);
            SetAll(screen, "types", types); SetAll(screen, "feelings", feelings); SetAll(screen, "photoSlots", slots);

            var direction = root.AddComponent<ScreenDirection>();
            Set(direction, "canvas", canvas); Set(direction, "content", group);
            SetAll(direction, "safeAreas", root.GetComponentsInChildren<SafeArea>(true));
            SetAll(direction, "rects", root.GetComponentsInChildren<TwoWayRect>(true));
            foreach (RectTransform page in new[] { compose, answer, diary }) page.gameObject.SetActive(false);

            static RectTransform R(Button b) => (RectTransform)b.transform;
            static Text T(RectTransform r) => r.GetComponent<Text>();
            static RectTransform Words(string name, Transform parent, string words, int size, TextAnchor align) { RectTransform r = Label(name, parent, words, size, align); Shadowed(r); return r; }
            static Button Key(string name, Transform parent, string words, Color fill, int size = 17)
            {
                Button b = Press(name, parent, words, fill, fill == Color.white ? Dark : Color.white);
                b.GetComponentInChildren<Text>().fontSize = size;
                return b;
            }
            static void Column(GameObject o, float gap) { var c = o.AddComponent<VerticalLayoutGroup>(); c.spacing = gap; c.childControlHeight = c.childControlWidth = c.childForceExpandWidth = true; c.childForceExpandHeight = false; }
            static void Across(GameObject o) { var c = o.AddComponent<HorizontalLayoutGroup>(); c.spacing = 8f; c.childControlHeight = c.childControlWidth = true; c.childForceExpandWidth = c.childForceExpandHeight = false; }
            static void Size(RectTransform r, float w, float h) { var e = r.gameObject.AddComponent<LayoutElement>(); if (w > 0f) e.minWidth = e.preferredWidth = w; e.minHeight = e.preferredHeight = h; }
        }
    }
}
