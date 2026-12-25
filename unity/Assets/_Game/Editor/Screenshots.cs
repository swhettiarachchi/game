using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.EditorTools
{
    /// <summary>Renders 1080x2400 pictures from fixed cameras. Needs a graphics device, so never use -nographics.</summary>
    public static class Screenshots
    {
        static readonly (string name, Vector3 position, Vector3 lookAt)[] Shots =
        {
            ("01_forest_start", new Vector3(0f, 1.66f, 5f), new Vector3(-12f, 1.6f, 35f)),
            ("02_yard", new Vector3(-8f, 1.66f, 64f), new Vector3(-21.4f, 6f, 114f)),
            ("03_main_door", new Vector3(-6f, 1.66f, 83f), new Vector3(-6f, 2.5f, 97f)),
            ("04_corridor", new Vector3(0f, 1.66f, 95f), new Vector3(0f, 1.5f, 115f)),
            ("05_inside_stairs", new Vector3(13f, 1.66f, 110.6f), new Vector3(15f, 3f, 118f)),
            ("06_control_room", new Vector3(-12.5f, 5.66f, 92.5f), new Vector3(-15.6f, 5.3f, 108f)),
            ("07_roof", new Vector3(12f, 9.66f, 93f), new Vector3(-8f, 11f, 112f)),
            ("08_escape", new Vector3(-2f, 1.66f, 124f), new Vector3(0f, 1.5f, 152f)),
            ("09_escape_look_back", new Vector3(6f, 1.66f, 160f), new Vector3(-6f, 8f, 118f)),
            ("10_overview", new Vector3(-55f, 55f, -25f), new Vector3(0f, 0f, 80f)),
            ("11_ridge", Scenery.RidgeTop + new Vector3(0f, 1.9f, 0f), Scenery.RidgeTop + new Vector3(-15.2f, -4.6f, 45f)),
            ("12_car", new Vector3(-3.2f, 1.6f, 82.5f), new Vector3(3f, 0.9f, 87f)),
            ("15_allied_squad", Soldiers.AlliedAt + new Vector3(-1.1f, 1.05f, 3.5f), Soldiers.AlliedAt + new Vector3(0.1f, 1.30f, 0f)),
            ("16_enemy_squad", Soldiers.EnemyAt + new Vector3(0.6f, 1.05f, -3.5f), Soldiers.EnemyAt + new Vector3(0f, 1.30f, 0f)),
            ("20_container", new Vector3(-7.5f, 1.66f, 53.6f), new Vector3(-12f, 1.3f, 57f)),
            ("21_fence", new Vector3(-7.5f, 1.66f, 39.5f), new Vector3(-16f, 1.5f, 34f)),
            ("22_front_wall", new Vector3(8f, 1.66f, 80.5f), new Vector3(13f, 3.6f, 90f)),
            ("23_alley", new Vector3(21.6f, 1.66f, 92f), new Vector3(18.6f, 2.6f, 106f)),
            ("24_server_room", new Vector3(-4f, 1.66f, 100f), new Vector3(-16f, 1.1f, 110f)),
            ("25_office", new Vector3(6f, 1.66f, 100.5f), new Vector3(14f, 1.0f, 108f)),
            ("26_hall", new Vector3(8f, 1.66f, 94.4f), new Vector3(-6f, 1.2f, 93f)),
            ("27_upper_room", new Vector3(11f, 5.66f, 100f), new Vector3(17f, 5f, 107f))
        };

        public static void Capture() => Capture("look", 1);

        /// <summary>The same pictures at the low graphics level.</summary>
        public static void CaptureLow() => Capture("low", 0);

        static void Capture(string folderName, int level)
        {
            Game.Art.GraphicsLevel.Apply(level);
            EditorSceneManager.OpenScene(MapBuilder.ScenePath);
            foreach (Animator a in Object.FindObjectsByType<Animator>(FindObjectsSortMode.None))
            {
                Transform hand = a.GetBoneTransform(HumanBodyBones.RightHand), chest = a.GetBoneTransform(HumanBodyBones.Chest);
                Debug.Log($"[Screenshots] {a.name}: hand {Vector3.Distance(hand.position, chest.position):0.00} m from the chest");
            }
            string folder = Path.Combine(Application.dataPath, "../../Screenshots", folderName);
            Directory.CreateDirectory(folder);
            var target = new RenderTexture(1080, 2400, 24) { antiAliasing = level == 0 ? 2 : 4 };
            var picture = new Texture2D(1080, 2400, TextureFormat.RGB24, false);
            var holder = new GameObject("Screenshot camera");
            var camera = holder.AddComponent<Camera>();
            camera.fieldOfView = 78f;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 1200f;
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            Transform snow = GameObject.Find("Snowfall").transform;
            foreach (ParticleSystem p in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) p.Simulate(14f, true, true);
            camera.targetTexture = target;
            DynamicGI.UpdateEnvironment();
            camera.Render(); // warm-up: the first render after loading has wrong ambient light
            GameObject own = Object.FindFirstObjectByType<Game.Player.PlayerMotor>().GetComponentsInChildren<Transform>().First(t => t.name == "Rifle").gameObject; // soldiers carry a "Rifle" too
            GameObject rifle = Object.Instantiate(own, holder.transform, false);
            own.SetActive(false);
            foreach (Transform t in own.transform.parent) if (t.name == "Pistol") t.gameObject.SetActive(false);
            string only = System.Environment.GetEnvironmentVariable("LOOK_ONLY"); // for example "15,16": this PC can run out of memory on a full set
            foreach (var (name, position, lookAt) in Shots)
            {
                if (!string.IsNullOrEmpty(only) && !only.Split(',').Any(name.StartsWith)) continue;
                camera.fieldOfView = name.StartsWith("11") || name.StartsWith("15") || name.StartsWith("16") ? 64f : 78f; // the ridge shot uses a longer lens, like a film camera
                rifle.SetActive(!name.StartsWith("1") && !name.StartsWith("2"));
                holder.transform.position = position;
                holder.transform.LookAt(lookAt);
                snow.position = position + holder.transform.forward * 7f + Vector3.up * 5f;
                snow.GetComponent<ParticleSystem>().Simulate(9f, true, true);
                camera.Render();
                RenderTexture.active = target;
                picture.ReadPixels(new Rect(0, 0, 1080, 2400), 0, 0);
                picture.Apply();
                byte[] png = picture.EncodeToPNG();
                Retry.Write(() => File.WriteAllBytes(Path.Combine(folder, name + ".png"), png));
            }
            RenderTexture.active = null;
            camera.targetTexture = null;
            Object.DestroyImmediate(holder);
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(picture);
            Game.Art.GraphicsLevel.Apply(1);
            Debug.Log($"[Screenshots] {Shots.Length} saved");
        }
    }
}
