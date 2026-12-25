using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

namespace Game.EditorTools
{
    /// <summary>
    /// Visits the whole game and photographs it: every place a player can stand on a 3 metre grid, every thing and every person.
    /// Settings come from the environment: TOUR = walk or things, TOUR_SCENE, TOUR_LEVEL (0 low, 1 medium, 2 high), TOUR_STEP (metres).
    /// Pictures are joined to sheets in Screenshots/tour; index.csv says what each row shows and which rows look suspicious.
    /// </summary>
    public static class GameTour
    {
        static string Env(string name, string otherwise) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } v ? v : otherwise;
        static readonly CultureInfo Plain = CultureInfo.InvariantCulture;

        public static void Run()
        {
            string kind = Env("TOUR", "walk"), scene = Env("TOUR_SCENE", "LastSignal");
            int level = int.Parse(Env("TOUR_LEVEL", "1"));
            Game.Art.GraphicsLevel.Apply(level);
            EditorSceneManager.OpenScene($"Assets/_Game/Scenes/{scene}.unity");
            string folder = Path.Combine(Application.dataPath, "../../Screenshots/tour", $"{scene}_{kind}_{level}");
            Directory.CreateDirectory(folder);
            foreach (Camera c in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                foreach (Renderer r in c.GetComponentsInChildren<Renderer>()) if (r is not ParticleSystemRenderer) r.enabled = false; // the player's own hands and gun
                c.enabled = false;
            }
            foreach (Canvas c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) c.enabled = false;
            foreach (ParticleSystem p in UnityEngine.Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) p.Simulate(14f, true, true);
            try
            {
                if (kind == "walk") Walk(folder, float.Parse(Env("TOUR_STEP", "3"), Plain)); else Things(folder);
            }
            finally { Game.Art.GraphicsLevel.Apply(1); }
        }

        static void Walk(string folder, float step)
        {
            NavMeshTriangulation floor = NavMesh.CalculateTriangulation();
            var bounds = new Bounds(floor.vertices[0], Vector3.zero);
            foreach (Vector3 v in floor.vertices) bounds.Encapsulate(v);
            Vector3 start = UnityEngine.Object.FindFirstObjectByType<Game.Player.PlayerMotor>().transform.position;
            if (!NavMesh.SamplePosition(start, out NavMeshHit from, 3f, NavMesh.AllAreas)) throw new InvalidOperationException($"No floor near the player at {start}");
            Debug.Log($"[Tour] start {start}, floor {from.position}, mesh {bounds}");
            using var book = new Book(folder, 320, 180, 6, 10);
            int skip = int.Parse(Env("TOUR_SKIP", "0")), take = int.Parse(Env("TOUR_TAKE", "100000")), place = 0;
            int cut = 0; var lost = new StringBuilder();
            var path = new NavMeshPath();
            for (float z = bounds.min.z + step * 0.5f; z < bounds.max.z; z += step)
                for (float x = bounds.min.x + step * 0.5f; x < bounds.max.x; x += step)
                {
                    var seen = new List<float>();
                    for (float y = bounds.min.y; y < bounds.max.y + 1f; y += 0.5f)
                    {
                        if (!NavMesh.SamplePosition(new Vector3(x, y, z), out NavMeshHit hit, 0.6f, NavMesh.AllAreas)) continue;
                        if (new Vector2(hit.position.x - x, hit.position.z - z).magnitude > 0.3f || seen.Any(s => Mathf.Abs(s - hit.position.y) < 1f)) continue;
                        seen.Add(hit.position.y);
                        bool reach = NavMesh.CalculatePath(from.position, hit.position, NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete;
                        if (!reach) { cut++; lost.Append($" ({hit.position.x:0},{hit.position.y:0.0},{hit.position.z:0})"); continue; }
                        if (place++ < skip || place > skip + take) continue;
                        Vector3 eye = hit.position + Vector3.up * 1.62f;
                        var turns = new[] { Quaternion.identity, Quaternion.Euler(0, 90, 0), Quaternion.Euler(0, 180, 0), Quaternion.Euler(0, 270, 0), Quaternion.Euler(80, 0, 0), Quaternion.Euler(-80, 0, 0) };
                        var notes = new List<string>();
                        for (int i = 0; i < 6; i++) notes.Add(book.Shoot(eye, turns[i], 60f));
                        book.Row(string.Format(Plain, "{0:0.0};{1:0.0};{2:0.0};{3};{4}", hit.position.x, hit.position.y, hit.position.z, reach ? "" : "cut off", string.Join(" ", notes)));
                    }
                }
            Debug.Log($"[Tour] walk: {book.Rows} of {place} places, {book.Pictures} pictures, {book.Strange} suspicious, {cut} places without a way from the start:{lost}");
        }

        static void Things(string folder)
        {
            using var book = new Book(folder, 240, 240, 8, 5);
            // People in every move, from four sides, far and near
            string[] moves = Directory.GetFiles(SoldierImport.Folder + "/Moves", "*.fbx").Select(Path.GetFileNameWithoutExtension).OrderBy(n => n).ToArray();
            Animator[] standing = UnityEngine.Object.FindObjectsByType<Animator>(FindObjectsSortMode.None);
            var far = new Vector3(0f, 200f, 0f);
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane); // only a stand for the picture, never saved
            floor.transform.position = far; floor.transform.localScale = Vector3.one * 3f;
            foreach (string body in Env("TOUR_WHO", "Ally Enemy map").Split(' ').Where(w => w != "map"))
            {
                Animator model = standing.FirstOrDefault(a => a.name.StartsWith(body));
                if (model == null) continue;
                foreach (string move in moves)
                {
                    GameObject person = UnityEngine.Object.Instantiate(model.gameObject);
                    person.transform.SetPositionAndRotation(far, Quaternion.identity);
                    Soldiers.Pose(person, move, 0.4f);
                    Orbit(book, person.transform, far + Vector3.up * 0.95f, 2.6f, 5.5f, $"{body} {move}");
                    UnityEngine.Object.DestroyImmediate(person);
                }
            }
            UnityEngine.Object.DestroyImmediate(floor);
            if (!Env("TOUR_WHO", "map").Contains("map")) { Debug.Log($"[Tour] people: {book.Rows} moves, {book.Pictures} pictures, {book.Strange} suspicious"); return; }
            // One of every kind of thing in the map
            var done = new HashSet<string>();
            foreach (Transform t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.InstanceID))
            {
                string kind = System.Text.RegularExpressions.Regex.Replace(t.name, @"[\s\d.\-]+$", "");
                if (kind.Length == 0 || done.Contains(kind) || t.GetComponentInParent<Animator>() != null || t.GetComponentInParent<Canvas>() != null || t.GetComponentInParent<Camera>() != null || kind.StartsWith("Shadow")) continue;
                Renderer own = t.GetComponent<MeshRenderer>(); Collider solid = t.GetComponent<Collider>();
                if (own == null && (solid == null || solid.isTrigger)) continue;
                Bounds b = own != null ? own.bounds : solid.bounds;
                float size = b.extents.magnitude;
                if (size < 0.1f || size > 12f) continue;
                done.Add(kind);
                Orbit(book, t, b.center, size * 1.7f + 0.5f, size * 3.4f + 1f, kind);
            }
            Debug.Log($"[Tour] things: {book.Rows} things and moves, {book.Pictures} pictures, {book.Strange} suspicious");
        }

        static void Orbit(Book book, Transform thing, Vector3 centre, float near, float far, string name)
        {
            var notes = new List<string>();
            foreach (float distance in new[] { near, far })
                for (int side = 0; side < 4; side++)
                {
                    Quaternion way = Quaternion.Euler(12f, thing.eulerAngles.y + 180f + side * 90f, 0f);
                    notes.Add(book.Shoot(centre - way * Vector3.forward * distance, way, 45f));
                }
            book.Row(string.Format(Plain, "{0};{1:0.0};{2:0.0};{3:0.0};{4}", name, centre.x, centre.y, centre.z, string.Join(" ", notes)));
        }

        /// <summary>Joins pictures to sheets and measures each one.</summary>
        sealed class Book : IDisposable
        {
            readonly string folder; readonly int w, h, columns, rows;
            readonly RenderTexture target; readonly Texture2D small, sheet; readonly Camera camera; readonly GameObject holder;
            readonly StringBuilder index = new StringBuilder("sheet;row;where;;;;notes\n");
            int column, row, number; readonly int first;
            public int Rows, Pictures, Strange;

            public Book(string folder, int w, int h, int columns, int rows)
            {
                (this.folder, this.w, this.h, this.columns, this.rows) = (folder, w, h, columns, rows);
                number = first = int.Parse(Env("TOUR_SHEET", "0"));
                if (first == 0) foreach (string old in Directory.GetFiles(folder)) File.Delete(old);
                target = new RenderTexture(w, h, 24) { antiAliasing = 4 };
                small = new Texture2D(w, h, TextureFormat.RGB24, false);
                sheet = new Texture2D(w * columns, h * rows, TextureFormat.RGB24, false);
                target.hideFlags = small.hideFlags = sheet.hideFlags = HideFlags.HideAndDontSave; // memory cleaning would take them away
                holder = new GameObject("Tour camera");
                camera = holder.AddComponent<Camera>();
                camera.nearClipPlane = 0.05f; camera.farClipPlane = 1200f; camera.clearFlags = CameraClearFlags.Skybox; camera.targetTexture = target;
                camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
                DynamicGI.UpdateEnvironment();
                camera.Render(); // the first picture after loading has wrong light
            }

            public string Shoot(Vector3 at, Quaternion way, float lens)
            {
                holder.transform.SetPositionAndRotation(at, way);
                camera.fieldOfView = lens;
                camera.Render();
                RenderTexture.active = target;
                small.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                Color32[] p = small.GetPixels32();
                sheet.SetPixels32(column * w, (rows - 1 - row) * h, w, h, p);
                column++; Pictures++;
                int pink = 0, black = 0, white = 0; double sum = 0, square = 0;
                foreach (Color32 c in p)
                {
                    if (c.r > 200 && c.b > 200 && c.g < 60) pink++;
                    int light = c.r + c.g + c.b;
                    if (light < 18) black++; if (light > 750) white++;
                    sum += light; square += (double)light * light;
                }
                double n = p.Length, mean = sum / n, spread = Math.Sqrt(Math.Max(0, square / n - mean * mean));
                string note = pink > n * 0.002 ? "PINK" : black > n * 0.35 ? "BLACK" : white > n * 0.35 ? "WHITE" : spread < 9 ? "EMPTY" : "ok";
                if (note != "ok") Strange++;
                return note;
            }

            public void Row(string text)
            {
                index.AppendLine($"{number};{row + 1};{text}");
                column = 0; Rows++;
                if (++row == rows) Finish();
            }

            void Finish()
            {
                if (row == 0) return;
                sheet.Apply(false);
                byte[] jpg = sheet.EncodeToJPG(82);
                string path = Path.Combine(folder, $"sheet_{number:000}.jpg");
                Retry.Write(() => File.WriteAllBytes(path, jpg));
                number++; row = 0;
                sheet.SetPixels32(new Color32[sheet.width * sheet.height]);
                GC.Collect();
                EditorUtility.UnloadUnusedAssetsImmediate();
            }

            public void Dispose()
            {
                Finish();
                Retry.Write(() => File.WriteAllText(Path.Combine(folder, $"index_{first:000}.csv"), index.ToString()));
                RenderTexture.active = null; camera.targetTexture = null;
                foreach (UnityEngine.Object o in new UnityEngine.Object[] { holder, target, small, sheet }) UnityEngine.Object.DestroyImmediate(o);
            }
        }
    }
}
