using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.EditorTools
{
    /// <summary>Builds one mesh from simple parts. Faces are flat unless a part says otherwise.</summary>
    public sealed class MeshKit
    {
        readonly List<Vector3> points = new List<Vector3>(), normals = new List<Vector3>();
        readonly List<Color32> colours = new List<Color32>();
        readonly List<Vector2> uvs = new List<Vector2>();
        readonly List<int> triangles = new List<int>();
        public Color32 Tint = new Color32(255, 255, 255, 255);
        /// <summary>For things in the hands: cut edges carry 1 in the uv, and the shader rubs them bright.</summary>
        public bool Wear;
        bool onEdge;
        public int Triangles => triangles.Count / 3;

        public Mesh ToMesh(string name)
        {
            var mesh = new Mesh { name = name, indexFormat = points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetColors(colours);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        public int Point(Vector3 p, Vector3 n, Vector2 uv = default)
        {
            points.Add(p); normals.Add(n); colours.Add(Tint); uvs.Add(Wear ? new Vector2(onEdge ? 1f : 0f, 0f) : uv);
            return points.Count - 1;
        }
        public void Index(int a, int b, int c) { triangles.Add(a); triangles.Add(b); triangles.Add(c); }

        /// <summary>Unity rounds very small vectors to zero, which made millimetre-sized faces glow white.</summary>
        static Vector3 Facing(Vector3 u, Vector3 v) => Vector3.Cross(u.normalized, v.normalized).normalized;

        /// <summary>Corners in clockwise order when seen from the front.</summary>
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Vector3 n = Facing(b - a, c - a);
            if (n == Vector3.zero) n = Facing(c - a, d - a);
            int i = Point(a, n, new Vector2(0f, 0f));
            Point(b, n, new Vector2(0f, 1f)); Point(c, n, new Vector2(1f, 1f)); Point(d, n, new Vector2(1f, 0f));
            Index(i, i + 1, i + 2); Index(i, i + 2, i + 3);
        }
        public void Triangle(Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 n = Facing(b - a, c - a);
            int i = Point(a, n); Point(b, n); Point(c, n);
            Index(i, i + 1, i + 2);
        }

        public void Box(Vector3 centre, Vector3 size) => Box(centre, size, Quaternion.identity);
        public void Box(Vector3 centre, Vector3 size, Quaternion turn)
        {
            Vector3 x = turn * Vector3.right * (size.x * 0.5f), y = turn * Vector3.up * (size.y * 0.5f), z = turn * Vector3.forward * (size.z * 0.5f);
            Side(x, y, z); Side(-x, y, -z); Side(y, z, x); Side(-y, z, -x); Side(z, y, -x); Side(-z, y, x);
            void Side(Vector3 outward, Vector3 up, Vector3 right)
            {
                Vector3 m = centre + outward;
                if (Vector3.Dot(Vector3.Cross(up, right), outward) < 0f) right = -right;
                Quad(m - right - up, m - right + up, m + right + up, m + right - up);
            }
        }

        /// <summary>A box with cut edges, which catch the low sun.</summary>
        public void Bevel(Vector3 centre, Vector3 size, float cut)
        {
            Vector3 h = size * 0.5f, i = h - Vector3.one * cut;
            for (int axis = 0; axis < 3; axis++)
                for (int s = -1; s <= 1; s += 2)
                {
                    int u = (axis + 1) % 3, v = (axis + 2) % 3;
                    Facing(Unit(axis, s), Corner(axis, s, u, -1, v, -1), Corner(axis, s, u, -1, v, 1), Corner(axis, s, u, 1, v, 1), Corner(axis, s, u, 1, v, -1));
                    onEdge = true;
                    for (int t = -1; t <= 1; t += 2) // edge between axis and u
                        Facing(Unit(axis, s) + Unit(u, t), Corner(axis, s, u, t, v, -1), Corner(axis, s, u, t, v, 1), Corner(u, t, axis, s, v, 1), Corner(u, t, axis, s, v, -1));
                    onEdge = false;
                }
            onEdge = true;
            for (int c = 0; c < 8; c++)
            {
                int x = (c & 1) * 2 - 1, y = (c & 2) - 1, z = (c & 4) / 2 - 1;
                Vector3 a = Corner(0, x, 1, y, 2, z), b = Corner(1, y, 0, x, 2, z), d = Corner(2, z, 0, x, 1, y);
                if (Vector3.Dot(Vector3.Cross(b - a, d - a), new Vector3(x, y, z)) > 0f) Triangle(a, b, d); else Triangle(a, d, b);
            }
            onEdge = false;
            Vector3 Unit(int axis, int s) { Vector3 r = Vector3.zero; r[axis] = s; return r; }
            Vector3 Corner(int axis, int s, int u, int su, int v, int sv)
            {
                Vector3 r = Vector3.zero; r[axis] = h[axis] * s; r[u] = i[u] * su; r[v] = i[v] * sv;
                return centre + r;
            }
            void Facing(Vector3 outward, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward) > 0f) Quad(a, b, c, d); else Quad(a, d, c, b);
            }
        }

        /// <summary>
        /// A flat shape with cut edges. The outline is drawn on the plane of right and up, and may be any shape whose middle sees every corner.
        /// It is pushed out by half to both sides along the third axis.
        /// </summary>
        public void Plate(Vector2[] outline, float half, float cut, Vector3 middle, Vector3 right, Vector3 up)
        {
            int n = outline.Length;
            Vector3 deep = Vector3.Cross(right, up);
            Vector2 centre = Vector2.zero;
            foreach (Vector2 p in outline) centre += p / n;
            var inner = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                Vector2 a = (outline[i] - outline[(i + n - 1) % n]).normalized, b = (outline[(i + 1) % n] - outline[i]).normalized;
                Vector2 na = new Vector2(-a.y, a.x), nb = new Vector2(-b.y, b.x);
                if (Vector2.Dot(na, centre - outline[i]) < 0f && Vector2.Dot(nb, centre - outline[i]) < 0f || Vector2.Dot(na + nb, centre - outline[i]) < 0f) { na = -na; nb = -nb; }
                inner[i] = outline[i] + (na + nb) * (cut / Mathf.Max(0.4f, 1f + Vector2.Dot(na, nb)));
            }
            Vector3 At(Vector2 p, float d) => middle + right * p.x + up * p.y + deep * d;
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                Vector3 outward = right * (outline[i] + outline[j] - centre * 2f).x + up * (outline[i] + outline[j] - centre * 2f).y;
                Turned(outward, At(outline[i], cut - half), At(outline[j], cut - half), At(outline[j], half - cut), At(outline[i], half - cut));
                foreach (int s in new[] { -1, 1 })
                {
                    onEdge = true;
                    Turned(outward.normalized + deep * s, At(outline[i], s * (half - cut)), At(outline[j], s * (half - cut)), At(inner[j], s * half), At(inner[i], s * half));
                    onEdge = false;
                    Vector3 a = At(centre, s * half), b = At(inner[i], s * half), c = At(inner[j], s * half);
                    if (Vector3.Dot(Vector3.Cross((b - a).normalized, (c - a).normalized), deep * s) > 0f) Triangle(a, b, c); else Triangle(a, c, b);
                }
            }
            void Turned(Vector3 outward, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
            {
                if (Vector3.Dot(Vector3.Cross((b - a).normalized, (c - a).normalized), outward) > 0f) Quad(a, b, c, d); else Quad(a, d, c, b);
            }
        }

        /// <summary>A bent tube through points, for cables and pipes.</summary>
        public void Hose(float radius, int sides, params Vector3[] points)
        {
            for (int i = 0; i < points.Length - 1; i++) Tube(points[i], points[i + 1], radius, radius, sides, i == 0 || i == points.Length - 2);
        }

        public void Beam(Vector3 from, Vector3 to, float thickness)
        {
            Vector3 line = to - from;
            if (line.sqrMagnitude < 1e-6f) return;
            Vector3 up = Mathf.Abs(line.normalized.y) > 0.98f ? Vector3.forward : Vector3.up;
            Box((from + to) * 0.5f, new Vector3(thickness, thickness, line.magnitude), Quaternion.LookRotation(line, up));
        }

        /// <summary>A smooth tube, or a cone when the two radii differ.</summary>
        public void Tube(Vector3 from, Vector3 to, float r0, float r1, int sides, bool caps = true)
        {
            Vector3 axis = (to - from).normalized;
            Vector3 u = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized, v = Vector3.Cross(axis, u);
            int first = points.Count;
            for (int i = 0; i <= sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides;
                Vector3 d = u * Mathf.Cos(a) + v * Mathf.Sin(a);
                Vector3 n = (d + axis * ((r0 - r1) / Vector3.Distance(from, to))).normalized;
                Point(from + d * r0, n); Point(to + d * r1, n);
            }
            for (int i = 0; i < sides; i++)
            {
                int k = first + i * 2;
                Index(k, k + 2, k + 1); Index(k + 1, k + 2, k + 3);
            }
            if (!caps) return;
            for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2f / sides, b = (i + 1) * Mathf.PI * 2f / sides;
                Vector3 d = u * Mathf.Cos(a) + v * Mathf.Sin(a), e = u * Mathf.Cos(b) + v * Mathf.Sin(b);
                Triangle(to, to + d * r1, to + e * r1);
                Triangle(from, from + e * r0, from + d * r0);
            }
        }

        public void Append(MeshKit other, Matrix4x4 place)
        {
            int first = points.Count;
            for (int i = 0; i < other.points.Count; i++)
            {
                points.Add(place.MultiplyPoint3x4(other.points[i]));
                normals.Add(place.inverse.transpose.MultiplyVector(other.normals[i]).normalized);
                colours.Add(other.colours[i]); uvs.Add(other.uvs[i]);
            }
            foreach (int t in other.triangles) triangles.Add(first + t);
        }
    }
}
