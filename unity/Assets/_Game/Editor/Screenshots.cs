using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Renders 1080x2400 pictures from fixed cameras. Needs a graphics device, so never use -nographics.</summary>
    public static class Screenshots
    {
        static readonly (string name, Vector3 position, Vector3 lookAt)[] Shots =
        {
            ("01_forest_start", new Vector3(0f, 1.66f, 5f), new Vector3(-12f, 1.6f, 35f)),
            ("02_yard", new Vector3(-12f, 1.66f, 37f), new Vector3(0f, 4f, 90f)),
            ("03_main_door", new Vector3(-6f, 1.66f, 83f), new Vector3(-6f, 2.5f, 97f)),
            ("04_corridor", new Vector3(0f, 1.66f, 95f), new Vector3(0f, 1.5f, 115f)),
            ("05_inside_stairs", new Vector3(13f, 1.66f, 110.6f), new Vector3(15f, 3f, 118f)),
            ("06_control_room", new Vector3(4f, 5.66f, 110f), new Vector3(-7f, 5.2f, 90f)),
            ("07_roof", new Vector3(12f, 9.66f, 93f), new Vector3(-8f, 11f, 112f)),
            ("08_escape", new Vector3(-2f, 1.66f, 124f), new Vector3(0f, 1.5f, 152f)),
            ("09_escape_look_back", new Vector3(6f, 1.66f, 160f), new Vector3(-6f, 8f, 118f)),
            ("10_overview", new Vector3(-55f, 55f, -25f), new Vector3(0f, 0f, 80f))
        };

        public static void Capture()
        {
            EditorSceneManager.OpenScene(MapBuilder.ScenePath);
            string folder = Path.Combine(Application.dataPath, "../../Screenshots/phase1");
            Directory.CreateDirectory(folder);
            var target = new RenderTexture(1080, 2400, 24) { antiAliasing = 4 };
            var picture = new Texture2D(1080, 2400, TextureFormat.RGB24, false);
            var holder = new GameObject("Screenshot camera");
            var camera = holder.AddComponent<Camera>();
            camera.fieldOfView = 78f;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 600f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = RenderSettings.fogColor;
            camera.targetTexture = target;
            DynamicGI.UpdateEnvironment();
            camera.Render(); // warm-up: the first render after loading has wrong ambient light
            foreach (var (name, position, lookAt) in Shots)
            {
                holder.transform.position = position;
                holder.transform.LookAt(lookAt);
                camera.Render();
                RenderTexture.active = target;
                picture.ReadPixels(new Rect(0, 0, 1080, 2400), 0, 0);
                picture.Apply();
                File.WriteAllBytes(Path.Combine(folder, name + ".png"), picture.EncodeToPNG());
            }
            RenderTexture.active = null;
            camera.targetTexture = null;
            Object.DestroyImmediate(holder);
            Object.DestroyImmediate(target);
            Object.DestroyImmediate(picture);
            Debug.Log($"[Screenshots] {Shots.Length} saved");
        }
    }
}
