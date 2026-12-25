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
    /// <summary>
    /// Takes the pictures for the interface from our own 3D models with real light, so no button looks like a cartoon.
    /// Writes design/icons/photo. tools/icons.js then adds the thin lines and makes the final files.
    /// </summary>
    public static class IconStudio
    {
        const int Layer = 30, Fine = 4;
        const string Library = ArtTextures.Folder + "/IconMeshes.asset";
        static readonly Vector3 Stage = new Vector3(0f, 60f, -300f);

        public static void Photograph()
        {
            Game.Art.GraphicsLevel.Apply(1);
            EditorSceneManager.OpenScene(FeelRoomBuilder.ScenePath);
            Transform eye = Camera.main.transform, rifle = eye.Find("Rifle"), pistol = eye.Find("Pistol");
            var scenery = new Scenery(Blockout.Group("Icon stage"), new Game.Mission.MapData(), Library);
            foreach (Light other in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) other.enabled = false;
            RenderSettings.fog = false;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Color.white * 0.75f;
            RenderSettings.ambientEquatorColor = Color.white * 0.32f;
            RenderSettings.ambientGroundColor = Color.white * 0.10f;
            var lamp = new GameObject("Icon lamp").AddComponent<Light>();
            lamp.type = LightType.Directional;
            lamp.shadows = LightShadows.None;
            lamp.intensity = 2.6f;
            RenderSettings.sun = lamp;

            string folder = Path.Combine(Application.dataPath, "../../design/icons/photo");
            Directory.CreateDirectory(folder);
            Quaternion side = Quaternion.LookRotation(Vector3.left);
            Take("card rifle", Copy(rifle, t => !Hand(t)), side, 512, 192, 0.96f);
            Take("card pistol", Copy(pistol, t => !Hand(t)), side, 512, 192, 0.80f);
            Take("magazine", Copy(rifle.Find("Rifle magazine"), t => true), Quaternion.LookRotation(new Vector3(-1f, -0.15f, 0.45f)), 256, 256, 0.96f);
            Transform grenade = Resources.FindObjectsOfTypeAll<GameObject>().First(g => g.name == "Grenade" && g.scene.IsValid() && g.GetComponent<MeshRenderer>() != null).transform;
            Take("grenade", Copy(grenade, t => true), Quaternion.LookRotation(new Vector3(-0.25f, -0.18f, 1f)), 256, 256, 0.96f);
            Transform round = Blockout.Group("Round");
            scenery.Place("Icon round", Round, "Brass", Vector3.zero, 0f, round);
            Take("round", round, Quaternion.LookRotation(Vector3.forward) , 256, 256, 0.98f);
            foreach (var (name, move, time, turn) in new[] { ("crouch", "idle crouching aiming", 0.3f, 72f), ("stand", "idle aiming", 0.1f, 76f), ("jump", "jump loop", 0.4f, 76f), ("sprint", "sprint forward", 0.30f, 78f) })
            {
                Transform person = Soldiers.Model(scenery, rifle, "Ally", move, time);
                foreach (MeshRenderer pack in person.GetComponentsInChildren<MeshRenderer>().Where(r => r.name.Contains("Backpack")).ToArray()) UnityEngine.Object.DestroyImmediate(pack.gameObject);
                Take(name, person, Quaternion.Euler(4f, 180f + turn, 0f), 256, 256, 0.97f);
            }
            AssetDatabase.DeleteAsset(Library);
            Debug.Log("[Screenshots] icon pictures done");

            static bool Hand(Transform t) => t.name.StartsWith("Glove") || t.name.StartsWith("Sleeve");

            // View is the direction the camera looks
            void Take(string name, Transform what, Quaternion view, int width, int height, float fill)
            {
                what.position = Stage;
                Physics.SyncTransforms();
                foreach (Transform t in what.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Layer;
                foreach (LODGroup group in what.GetComponentsInChildren<LODGroup>()) group.ForceLOD(0);
                // Exact size on the picture, from the real points
                Quaternion back = Quaternion.Inverse(view);
                Vector3 low = Vector3.one * 1e6f, high = -low;
                var baked = new Mesh();
                foreach (Renderer part in what.GetComponentsInChildren<Renderer>())
                {
                    if (!part.enabled || part.name.Contains("far", StringComparison.OrdinalIgnoreCase)) continue;
                    Mesh mesh;
                    Matrix4x4 to = part.localToWorldMatrix;
                    if (part is SkinnedMeshRenderer skin) { skin.BakeMesh(baked, true); mesh = baked; } else mesh = part.GetComponent<MeshFilter>().sharedMesh;
                    foreach (Vector3 p in mesh.vertices) { Vector3 q = back * to.MultiplyPoint3x4(p); low = Vector3.Min(low, q); high = Vector3.Max(high, q); }
                }
                Vector3 middle = view * ((low + high) * 0.5f), size = high - low;
                var holder = new GameObject("Icon camera");
                var camera = holder.AddComponent<Camera>();
                camera.orthographic = true;
                camera.orthographicSize = Mathf.Max(size.y, size.x * height / width) * 0.5f / fill;
                camera.nearClipPlane = 0.01f;
                camera.farClipPlane = 20f;
                camera.cullingMask = 1 << Layer;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.transform.SetPositionAndRotation(middle - view * Vector3.forward * (size.z * 0.5f + 1f), view);
                lamp.transform.rotation = view * Quaternion.Euler(48f, 34f, 0f);
                var target = new RenderTexture(width * Fine, height * Fine, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
                camera.targetTexture = target;
                Color[] dark = Shoot(Color.black), light = Shoot(Color.white);
                UnityEngine.Object.DestroyImmediate(holder);
                what.gameObject.SetActive(false);

                // How much of the background is seen gives the shape. Tones are spread from grey to white, so it reads on dark glass.
                var alpha = new float[width * height];
                var tone = new float[width * height];
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        float a = 0f, t = 0f;
                        for (int j = 0; j < Fine; j++)
                            for (int i = 0; i < Fine; i++)
                            {
                                int at = (y * Fine + j) * width * Fine + x * Fine + i;
                                float cover = Mathf.Clamp01(1f - (light[at].g - dark[at].g));
                                a += cover; t += dark[at].grayscale;
                            }
                        alpha[y * width + x] = a / (Fine * Fine);
                        tone[y * width + x] = a > 0.01f ? t / a : 0f;
                    }
                float[] sorted = tone.Where((_, i) => alpha[i] > 0.9f).OrderBy(t => t).ToArray();
                if (sorted.Length < 200) throw new InvalidOperationException($"The picture '{name}' is empty");
                float bottom = sorted[sorted.Length * 4 / 100], top = sorted[sorted.Length * 95 / 100];
                var picture = new Texture2D(width, height, TextureFormat.RGBA32, false);
                for (int i = 0; i < alpha.Length; i++)
                {
                    float t = Mathf.Lerp(0.30f, 1f, Mathf.Pow(Mathf.InverseLerp(bottom, top, tone[i]), 0.62f));
                    picture.SetPixel(i % width, i / width, new Color(t, t, t, alpha[i]));
                }
                File.WriteAllBytes(Path.Combine(folder, name + ".png"), picture.EncodeToPNG());

                Color[] Shoot(Color behind)
                {
                    camera.backgroundColor = behind;
                    var request = new UniversalRenderPipeline.SingleCameraRequest { destination = target };
                    RenderPipeline.SubmitRenderRequest(camera, request);
                    RenderTexture.active = target;
                    var copy = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
                    copy.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                    RenderTexture.active = null;
                    Color[] all = copy.GetPixels();
                    UnityEngine.Object.DestroyImmediate(copy);
                    return all;
                }
            }

            static Transform Copy(Transform from, Func<Transform, bool> wanted)
            {
                Transform copy = UnityEngine.Object.Instantiate(from.gameObject).transform;
                copy.gameObject.SetActive(true);
                copy.rotation = Quaternion.identity;
                foreach (MonoBehaviour script in copy.GetComponentsInChildren<MonoBehaviour>(true)) UnityEngine.Object.DestroyImmediate(script);
                foreach (MeshRenderer part in copy.GetComponentsInChildren<MeshRenderer>(true))
                {
                    part.enabled = true;
                    if (!wanted(part.transform)) UnityEngine.Object.DestroyImmediate(part.gameObject);
                }
                return copy;
            }

            // A real cartridge: rim, groove, body, shoulder, neck and a pointed bullet
            static MeshKit Round()
            {
                var k = new MeshKit();
                (float y, float r)[] line = { (0f, 0.0045f), (0.0004f, 0.0048f), (0.0014f, 0.0048f), (0.0016f, 0.0041f), (0.0028f, 0.0041f), (0.0032f, 0.0048f), (0.0340f, 0.0045f), (0.0372f, 0.0032f), (0.0440f, 0.0032f), (0.0441f, 0.00285f), (0.0490f, 0.00275f), (0.0530f, 0.0021f), (0.0560f, 0.0012f), (0.0575f, 0.0003f) };
                for (int i = 0; i < line.Length - 1; i++) k.Tube(new Vector3(0f, line[i].y, 0f), new Vector3(0f, line[i + 1].y, 0f), line[i].r, line[i + 1].r, 32, false);
                return k;
            }
        }
    }
}
