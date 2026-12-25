using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.EditorTools
{
    /// <summary>Counts how much of the screen every material fills from fixed places, and writes how it was made. Result: Logs/realism-audit.csv.</summary>
    public static class RealismAudit
    {
        const int Width = 540, Height = 1200;

        public static void Measure()
        {
            Game.Art.GraphicsLevel.Apply(0);
            var text = new StringBuilder("scene,view,direction,material,share,shader,mesh source,maps\n");
            Scene("mission", MapBuilder.ScenePath, new (string, Vector3, Vector3)[]
            {
                ("forest", new Vector3(0f, 1.66f, 5f), new Vector3(-12f, 1.6f, 35f)), ("yard", new Vector3(-8f, 1.66f, 64f), new Vector3(-21.4f, 6f, 114f)),
                ("door", new Vector3(-6f, 1.66f, 83f), new Vector3(-6f, 2.5f, 97f)), ("corridor", new Vector3(0f, 1.66f, 95f), new Vector3(0f, 1.5f, 115f)),
                ("control room", new Vector3(-12.5f, 5.66f, 92.5f), new Vector3(-15.6f, 5.3f, 108f)), ("roof", new Vector3(12f, 9.66f, 93f), new Vector3(-8f, 11f, 112f)),
                ("escape", new Vector3(-2f, 1.66f, 124f), new Vector3(0f, 1.5f, 152f))
            }, text);
            Scene("training room", FeelRoomBuilder.ScenePath, null, text);
            string file = Path.Combine(Application.dataPath, "../../Logs/realism-audit.csv");
            File.WriteAllText(file, text.ToString());
            Debug.Log("[Screenshots] audit written");
        }

        static void Scene(string scene, string path, (string name, Vector3 at, Vector3 look)[] views, StringBuilder text)
        {
            EditorSceneManager.OpenScene(path);
            Camera eye = Camera.main;
            foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) canvas.enabled = false;
            foreach (ParticleSystemRenderer p in Object.FindObjectsByType<ParticleSystemRenderer>(FindObjectsSortMode.None)) p.enabled = false;
            foreach (Transform gun in eye.transform) if (gun.name == "Pistol") gun.gameObject.SetActive(false);
            Shader shader = Shader.Find("Hidden/SilentRadar/AuditId");
            var keys = new List<string>();
            var notes = new Dictionary<string, string>();
            var paints = new Dictionary<string, Material>();
            foreach (Renderer part in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (part is ParticleSystemRenderer) continue;
                Mesh mesh = part is SkinnedMeshRenderer skin ? skin.sharedMesh : part.TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
                string source = mesh == null ? "none" : AssetDatabase.GetAssetPath(mesh);
                source = source.Contains("Mixamo") ? "licensed model" : source.Contains("Generated") || source == "" ? "code" : source.StartsWith("Library") ? "Unity shape" : Path.GetFileName(source);
                part.sharedMaterials = part.sharedMaterials.Select(m =>
                {
                    if (m == null) return m;
                    if (!paints.TryGetValue(m.name, out Material paint))
                    {
                        keys.Add(m.name);
                        int id = keys.Count;
                        paints[m.name] = paint = new Material(shader);
                        paint.SetVector("_Id", new Vector4((id % 16) * 16 / 255f, id / 16 % 16 * 16 / 255f, 128 / 255f, 1f));
                        string maps = string.Join(" ", m.GetTexturePropertyNames().Where(n => m.GetTexture(n) != null));
                        notes[m.name] = $"{m.shader.name},{source},{maps}";
                    }
                    return paint;
                }).ToArray();
            }
            views ??= new[] { ("start", eye.transform.position, eye.transform.position + eye.transform.forward * 10f) };
            var data = eye.GetUniversalAdditionalCameraData();
            data.renderPostProcessing = false;
            data.antialiasing = AntialiasingMode.None;
            eye.allowMSAA = false;
            eye.allowHDR = false;
            eye.clearFlags = CameraClearFlags.SolidColor;
            eye.backgroundColor = Color.black;
            foreach (var (name, at, look) in views)
                foreach (bool wide in new[] { false, true })
                {
                    int w = wide ? Height : Width, h = wide ? Width : Height;
                    var target = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
                    eye.targetTexture = target;
                    eye.aspect = w / (float)h;
                    eye.fieldOfView = wide ? 55f : 78f;
                    foreach (Game.Weapons.RifleView gun in eye.GetComponentsInChildren<Game.Weapons.RifleView>()) gun.Apply(wide);
                    eye.transform.position = at;
                    eye.transform.LookAt(look);
                    eye.Render();
                    RenderTexture.active = target;
                    var copy = new Texture2D(w, h, TextureFormat.RGBA32, false, true);
                    copy.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                    RenderTexture.active = null;
                    var count = new Dictionary<int, int>();
                    foreach (Color32 c in copy.GetPixels32())
                    {
                        int id = c.b < 64 ? 0 : Mathf.RoundToInt(c.r / 16f) + Mathf.RoundToInt(c.g / 16f) * 16;
                        count[id] = count.TryGetValue(id, out int n) ? n + 1 : 1;
                    }
                    foreach (var pair in count.OrderByDescending(p => p.Value))
                    {
                        string key = pair.Key == 0 ? "SKY" : pair.Key <= keys.Count ? keys[pair.Key - 1] : "?";
                        text.AppendLine($"{scene},{name},{(wide ? "landscape" : "portrait")},{key},{pair.Value * 100f / (w * h):0.00},{(notes.TryGetValue(key, out string note) ? note : ",,")}");
                    }
                    eye.targetTexture = null;
                    Object.DestroyImmediate(copy);
                    target.Release();
                }
        }
    }
}
