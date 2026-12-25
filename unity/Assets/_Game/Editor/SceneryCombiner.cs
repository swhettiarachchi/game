using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Game.EditorTools
{
    /// <summary>
    /// Joins static shapes that share a material and stand close together, when a scene is built or enters Play Mode.
    /// The saved scene keeps its separate objects, so nothing large goes into Git and every shape can still be changed.
    /// </summary>
    public sealed class SceneryCombiner : IProcessSceneWithReport
    {
        const float Chunk = 48f, TreeChunk = 110f; // metres: large enough to save draw calls, small enough to skip what is off screen
        static float Size(Material m) => m.name == "Pine" || m.name == "Bark" ? TreeChunk : Chunk; // few triangles, spread wide

        public int callbackOrder => 0;

        public void OnProcessScene(Scene scene, BuildReport report)
        {
            GameObject world = scene.GetRootGameObjects().FirstOrDefault(o => o.name == "World");
            if (world == null) return;
            var groups = new Dictionary<(Material, ShadowCastingMode, int, int, string), List<MeshFilter>>();
            foreach (MeshFilter part in world.GetComponentsInChildren<MeshFilter>())
            {
                var renderer = part.GetComponent<MeshRenderer>();
                if (!part.gameObject.isStatic || renderer == null || !renderer.enabled || part.sharedMesh == null || part.sharedMesh.subMeshCount != 1) continue;
                Vector3 centre = renderer.bounds.center;
                string layout = string.Join(",", part.sharedMesh.GetVertexAttributes().Select(a => a.attribute));
                var key = (renderer.sharedMaterial, renderer.shadowCastingMode, Mathf.FloorToInt(centre.x / Size(renderer.sharedMaterial)), Mathf.FloorToInt(centre.z / Size(renderer.sharedMaterial)), layout);
                if (!groups.TryGetValue(key, out List<MeshFilter> list)) groups[key] = list = new List<MeshFilter>();
                list.Add(part);
            }
            int before = 0, after = 0;
            foreach (var (key, parts) in groups)
            {
                before += parts.Count;
                after++;
                if (parts.Count == 1) continue;
                var mesh = new Mesh { name = $"{key.Item1.name} {key.Item3} {key.Item4}", indexFormat = parts.Sum(p => p.sharedMesh.vertexCount) > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                mesh.CombineMeshes(parts.Select(p => new CombineInstance { mesh = p.sharedMesh, transform = p.transform.localToWorldMatrix }).ToArray(), true, true);
                // Unity deletes the triangles when the index format changes later, and nothing warns about it.
                if (mesh.GetIndexCount(0) != parts.Sum(p => (long)p.sharedMesh.GetIndexCount(0))) throw new BuildFailedException($"{mesh.name} lost triangles while joining");
                var joined = new GameObject(mesh.name);
                joined.transform.SetParent(world.transform, false);
                joined.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = joined.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = key.Item1;
                renderer.shadowCastingMode = key.Item2;
                foreach (MeshFilter part in parts)
                {
                    Object.DestroyImmediate(part.GetComponent<MeshRenderer>());
                    Object.DestroyImmediate(part);
                }
            }
            Debug.Log($"[SceneryCombiner] {before} static shapes became {after}");
        }

        /// <summary>Lists which shapes cost the most triangles.</summary>
        public static void Report()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(MapBuilder.ScenePath);
            var text = new StringBuilder("[Triangles]\n");
            foreach (var group in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None).Where(f => f.sharedMesh != null).GroupBy(f => f.sharedMesh.name)
                         .Select(g => (g.Key, count: g.Count(), each: g.First().sharedMesh.triangles.Length / 3)).OrderByDescending(g => g.count * g.each).Take(24))
                text.AppendLine($"{group.Key}: {group.count} x {group.each} = {group.count * group.each}");
            text.AppendLine("[Materials] pieces after joining, shapes, triangles");
            foreach (var group in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Where(r => r.sharedMaterial != null).GroupBy(r => r.sharedMaterial.name)
                         .Select(g => (g.Key, moving: g.Count(r => !r.gameObject.isStatic), pieces: g.Where(r => r.gameObject.isStatic).Select(r => (Mathf.FloorToInt(r.bounds.center.x / Size(r.sharedMaterial)), Mathf.FloorToInt(r.bounds.center.z / Size(r.sharedMaterial)), r.shadowCastingMode)).Distinct().Count(), all: g.Count(), triangles: g.Sum(r => r.GetComponent<MeshFilter>().sharedMesh.triangles.Length / 3))).OrderByDescending(g => g.pieces + g.moving))
                text.AppendLine($"{group.Key}: {group.pieces} joined + {group.moving} moving, {group.all} shapes, {group.triangles}");
            Debug.Log(text);
        }
    }
}
