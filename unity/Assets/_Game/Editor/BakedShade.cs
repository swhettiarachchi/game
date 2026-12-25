using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// Bakes soft shade into the meshes: every vertex asks how much open space it sees. Stored in the alpha of the vertex colour,
    /// so it costs nothing on the phone. Large faces must have enough vertices (Blockout walls use Grid).
    /// </summary>
    public static class BakedShade
    {
        const int Layer = 31;
        static readonly Vector3[] Around = Directions(40);

        /// <summary>Reach is the longest distance that still shades. Darkest is the value of a fully closed corner.</summary>
        public static void Bake(IEnumerable<MeshFilter> parts, float reach, float darkest, IEnumerable<MeshFilter> blockers = null)
        {
            MeshFilter[] list = parts.Where(p => p != null && p.sharedMesh != null).ToArray();
            var holders = new List<GameObject>();
            foreach (MeshFilter part in blockers ?? list)
            {
                if (part.sharedMesh == null) continue;
                var holder = new GameObject("Shade blocker") { layer = Layer };
                holder.transform.SetPositionAndRotation(part.transform.position, part.transform.rotation);
                holder.transform.localScale = part.transform.lossyScale;
                holder.AddComponent<MeshCollider>().sharedMesh = part.sharedMesh;
                holders.Add(holder);
            }
            bool back = Physics.queriesHitBackfaces;
            Physics.queriesHitBackfaces = true;
            Physics.SyncTransforms();
            // The same mesh in several places gets the average of its places
            foreach (var same in list.GroupBy(p => p.sharedMesh))
            {
                Mesh mesh = same.Key;
                Vector3[] points = mesh.vertices, normals = mesh.normals;
                var open = new float[points.Length];
                MeshFilter[] places = same.Take(3).ToArray();
                foreach (MeshFilter place in places)
                    for (int i = 0; i < points.Length; i++)
                        open[i] += Open(place.transform.TransformPoint(points[i]), place.transform.TransformDirection(normals[i]).normalized, reach) / places.Length;
                Color32[] colours = mesh.colors32;
                if (colours.Length != points.Length) colours = Enumerable.Repeat(new Color32(255, 255, 255, 255), points.Length).ToArray();
                for (int i = 0; i < points.Length; i++) colours[i].a = (byte)Mathf.RoundToInt(255f * Mathf.Lerp(darkest, 1f, open[i]));
                mesh.colors32 = colours;
                EditorUtility.SetDirty(mesh);
            }
            Physics.queriesHitBackfaces = back;
            foreach (GameObject holder in holders) Object.DestroyImmediate(holder);
        }

        static float Open(Vector3 at, Vector3 normal, float reach)
        {
            if (normal == Vector3.zero) return 1f;
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, normal);
            float seen = 0f;
            Vector3 from = at + normal * (reach * 0.012f);
            foreach (Vector3 d in Around)
                seen += Physics.Raycast(from, turn * d, out RaycastHit hit, reach, 1 << Layer) ? Mathf.Pow(hit.distance / reach, 0.8f) : 1f;
            return seen / Around.Length;
        }

        /// <summary>Evenly spread, more of them straight up, as light falls on a surface.</summary>
        static Vector3[] Directions(int count)
        {
            var list = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                float r = Mathf.Sqrt((i + 0.5f) / count) * 0.985f, a = i * 2.399963f;
                list[i] = new Vector3(Mathf.Cos(a) * r, Mathf.Sqrt(1f - r * r), Mathf.Sin(a) * r);
            }
            return list;
        }
    }
}
