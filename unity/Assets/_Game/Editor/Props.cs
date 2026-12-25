using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Game.EditorTools
{
    /// <summary>Original prop shapes. Every shape stands on y = 0 and is centred on x and z.</summary>
    public static class Props
    {
        /// <summary>Ribbed cargo container, long side on X.</summary>
        /// <summary>The bare steel on the door end: lock bars with cams and guides, handles, hinges and the rubber between the doors.</summary>
        public static MeshKit ContainerFittings(float length, float width, float height)
        {
            var k = new MeshKit();
            float x = length * 0.5f, door = (width - 0.32f) * 0.5f;
            foreach (int side in new[] { -1, 1 })
            {
                foreach (float at in new[] { 0.26f, 0.76f })
                {
                    float z = side * door * at;
                    k.Tube(new Vector3(x + 0.03f, 0.10f, z), new Vector3(x + 0.03f, height - 0.10f, z), 0.021f, 0.021f, 8);
                    foreach (float y in new[] { 0.10f, height - 0.10f }) k.Box(new Vector3(x + 0.025f, y, z), new Vector3(0.07f, 0.09f, 0.13f));
                    foreach (float y in new[] { 0.55f, 1.55f, height - 0.55f }) k.Box(new Vector3(x + 0.01f, y, z), new Vector3(0.08f, 0.06f, 0.11f));
                    k.Box(new Vector3(x + 0.055f, 1.12f, z - side * 0.17f), new Vector3(0.022f, 0.045f, 0.40f));
                    k.Box(new Vector3(x + 0.03f, 1.12f, z - side * 0.33f), new Vector3(0.05f, 0.14f, 0.07f));
                }
                foreach (float y in new[] { 0.42f, 1.0f, 1.62f, height - 0.42f }) k.Box(new Vector3(x - 0.005f, y, side * (door + 0.02f)), new Vector3(0.05f, 0.14f, 0.12f));
            }
            return k;
        }

        public static MeshKit Container(float length, float width, float height)
        {
            var k = new MeshKit();
            const float post = 0.16f, rail = 0.13f, deep = 0.045f;
            float hx = length * 0.5f, hz = width * 0.5f;
            foreach (int x in new[] { -1, 1 })
                foreach (int z in new[] { -1, 1 })
                {
                    k.Box(new Vector3(x * (hx - post * 0.5f), height * 0.5f, z * (hz - post * 0.5f)), new Vector3(post, height, post));
                    foreach (float y in new[] { 0.07f, height - 0.07f })
                        k.Box(new Vector3(x * (hx - 0.09f), y, z * (hz - 0.08f)), new Vector3(0.2f, 0.15f, 0.18f));
                }
            foreach (int z in new[] { -1, 1 })
            {
                k.Box(new Vector3(0f, rail * 0.5f + 0.02f, z * (hz - 0.05f)), new Vector3(length - 0.2f, rail, 0.1f));
                k.Box(new Vector3(0f, height - rail * 0.5f, z * (hz - 0.05f)), new Vector3(length - 0.2f, rail, 0.1f));
                Ribs(new Vector3(-(hx - post), 0f, z * (hz - 0.03f)), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, z), length - post * 2f);
            }
            // Closed end, then the doors with their lock bars
            Ribs(new Vector3(-(hx - 0.03f), 0f, -(hz - post)), new Vector3(0f, 0f, 1f), Vector3.left, width - post * 2f);
            float door = (width - post * 2f) * 0.5f;
            foreach (int side in new[] { -1, 1 })
            {
                k.Bevel(new Vector3(hx - 0.06f, height * 0.5f, side * door * 0.5f), new Vector3(0.06f, height - 0.3f, door - 0.02f), 0.015f);
            }
            k.Box(new Vector3(0f, height - 0.05f, 0f), new Vector3(length - 0.1f, 0.05f, width - 0.1f));
            foreach (int z in new[] { -1, 1 }) k.Box(new Vector3(hx - 0.05f, z < 0 ? 0.08f : height - 0.08f, 0f), new Vector3(0.1f, 0.15f, width - 0.2f));
            return k;

            void Ribs(Vector3 start, Vector3 along, Vector3 outward, float run)
            {
                int count = RoundToInt(run / 0.29f);
                float step = run / count;
                float low = 0.14f, high = height - 0.12f;
                Vector3 previous = start - outward * deep;
                for (int i = 0; i < count; i++)
                {
                    float at = i * step;
                    foreach (var (f, d) in new[] { (0.18f, deep), (0.36f, 0f), (0.72f, 0f), (0.90f, deep) })
                        Panel(start + along * (at + f * step) - outward * d);
                }
                Panel(start + along * run - outward * deep);

                void Panel(Vector3 next)
                {
                    Vector3 a = previous + Vector3.up * low, b = previous + Vector3.up * high, c = next + Vector3.up * high, d = next + Vector3.up * low;
                    if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward) > 0f) k.Quad(a, b, c, d); else k.Quad(d, c, b, a);
                    previous = next;
                }
            }
        }

        /// <summary>Military case with bands, latches and handles, long side on X.</summary>
        public static MeshKit Crate(float w, float h, float d)
        {
            var k = new MeshKit();
            k.Bevel(new Vector3(0f, h * 0.36f, 0f), new Vector3(w - 0.05f, h * 0.70f, d - 0.05f), 0.02f);
            k.Bevel(new Vector3(0f, h * 0.86f, 0f), new Vector3(w - 0.02f, h * 0.27f, d - 0.02f), 0.035f);
            foreach (int s in new[] { -1, 1 })
            {
                k.Bevel(new Vector3(s * w * 0.34f, h * 0.5f, 0f), new Vector3(0.07f, h - 0.005f, d), 0.012f);
                k.Box(new Vector3(s * w * 0.34f, 0.04f, 0f), new Vector3(0.12f, 0.08f, d - 0.02f));
                foreach (int z in new[] { -1, 1 })
                {
                    k.Box(new Vector3(s * w * 0.18f, h * 0.71f, z * d * 0.5f), new Vector3(0.09f, 0.15f, 0.035f));
                    k.Box(new Vector3(s * w * 0.18f, h * 0.75f, z * (d * 0.5f + 0.015f)), new Vector3(0.05f, 0.04f, 0.03f));
                }
                k.Box(new Vector3(s * w * 0.5f, h * 0.5f, 0f), new Vector3(0.03f, 0.04f, 0.26f));
                foreach (int z in new[] { -1, 1 }) k.Box(new Vector3(s * w * 0.5f, h * 0.46f, z * 0.13f), new Vector3(0.04f, 0.1f, 0.03f));
            }
            return k;
        }

        public static MeshKit Pallet(float w, float d)
        {
            var k = new MeshKit();
            for (int i = 0; i < 6; i++) k.Box(new Vector3((i / 5f - 0.5f) * (w - 0.12f), 0.13f, 0f), new Vector3(0.11f, 0.025f, d));
            foreach (float z in new[] { -0.44f, 0f, 0.44f }) k.Box(new Vector3(0f, 0.06f, z * d), new Vector3(w, 0.115f, 0.09f));
            return k;
        }

        /// <summary>Road barrier with sloped sides, long side on X.</summary>
        public static MeshKit Barrier(float length, float height, float depth)
        {
            var k = new MeshKit();
            float d = depth * 0.5f, l = length * 0.5f - 0.01f;
            var side = new[] { new Vector2(d, 0f), new Vector2(d, 0.10f), new Vector2(d * 0.60f, 0.38f), new Vector2(d * 0.42f, height - 0.04f), new Vector2(d * 0.32f, height) };
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < side.Length - 1; i++)
                {
                    Vector3 a = new Vector3(-l, side[i].y, s * side[i].x), b = new Vector3(-l, side[i + 1].y, s * side[i + 1].x), c = new Vector3(l, b.y, b.z), e = new Vector3(l, a.y, a.z);
                    if (s < 0) k.Quad(a, b, c, e); else k.Quad(e, c, b, a);
                    Vector3 f = new Vector3(s * l, side[i].y, side[i].x), g = new Vector3(s * l, side[i + 1].y, side[i + 1].x);
                    Vector3 f2 = new Vector3(f.x, f.y, -f.z), g2 = new Vector3(g.x, g.y, -g.z);
                    if (s > 0) k.Quad(f2, g2, g, f); else k.Quad(f, g, g2, f2);
                }
            }
            float top = side[4].x;
            k.Quad(new Vector3(-l, height, -top), new Vector3(-l, height, top), new Vector3(l, height, top), new Vector3(l, height, -top));
            return k;
        }

        /// <summary>A rock that fills its box, with broken faces and soft normals.</summary>
        public static MeshKit Rock(float w, float h, float d, int seed)
        {
            const int n = 10;
            var k = new MeshKit();
            var place = new Dictionary<Vector3Int, int>();
            var points = new List<Vector3>();
            var faces = new List<int>();
            for (int axis = 0; axis < 3; axis++)
                for (int s = -1; s <= 1; s += 2)
                {
                    if (axis == 1 && s < 0) continue;
                    for (int i = 0; i < n; i++)
                        for (int j = 0; j < n; j++)
                        {
                            int a = At(i, j), b = At(i + 1, j), c = At(i + 1, j + 1), e = At(i, j + 1);
                            if (s > 0) faces.AddRange(new[] { a, b, c, a, c, e }); else faces.AddRange(new[] { a, c, b, a, e, c });
                        }
                    int At(int i, int j)
                    {
                        Vector3Int key = Vector3Int.zero;
                        key[axis] = s * n; key[(axis + 1) % 3] = i * 2 - n; key[(axis + 2) % 3] = j * 2 - n;
                        if (place.TryGetValue(key, out int index)) return index;
                        points.Add(Push((Vector3)key / n));
                        return place[key] = points.Count - 1;
                    }
                }
            var normals = new Vector3[points.Count];
            for (int t = 0; t < faces.Count; t += 3)
            {
                Vector3 normal = Vector3.Cross(points[faces[t + 1]] - points[faces[t]], points[faces[t + 2]] - points[faces[t]]);
                for (int c = 0; c < 3; c++) normals[faces[t + c]] += normal;
            }
            for (int i = 0; i < points.Count; i++) k.Point(points[i], normals[i].normalized);
            for (int t = 0; t < faces.Count; t += 3) k.Index(faces[t], faces[t + 1], faces[t + 2]);
            return k;

            Vector3 Push(Vector3 cube)
            {
                var upper = new Vector3(cube.x, Max(cube.y, 0f), cube.z); // straight foot, so no rock hangs over the snow
                Vector3 round = Vector3.Lerp(upper, upper.normalized * 1.12f, 0.62f);
                float o = seed * 13.7f;
                float big = Noise(round * 1.1f, o) - 0.5f, step = Noise(round * 2.6f, o + 40f) - 0.5f, fine = Noise(round * 6f, o + 80f) - 0.5f;
                float ledge = Round(step * 5f) / 5f; // flat broken faces instead of a smooth potato
                Vector3 p = round * (0.97f + big * 0.42f + Lerp(step, ledge, 0.6f) * 0.30f + fine * 0.08f);
                float foot = 1f + (1f - cube.y) * 0.09f;
                p.x *= foot; p.z *= foot;
                return new Vector3(p.x * w * 0.5f, (cube.y < 0f ? cube.y : p.y) * h * 0.5f + h * 0.5f - 0.08f, p.z * d * 0.5f);
            }
        }

        static float Noise(Vector3 p, float o) =>
            (PerlinNoise(p.x + o + 50f, p.y + 50f) + PerlinNoise(p.y + 50f, p.z + o + 50f) + PerlinNoise(p.z + 50f, p.x + o + 90f)) / 3f;

        /// <summary>Snowy pine: drooping rings of ragged branches.</summary>
        public static MeshKit Pine(float height, int seed, int tiers, int points)
        {
            var k = new MeshKit();
            var random = new System.Random(seed);
            for (int t = 0; t < tiers; t++)
            {
                float f = t / (float)(tiers - 1);
                float y = Lerp(height * 0.16f, height * 0.93f, f), reach = Lerp(height * 0.215f, height * 0.035f, Pow(f, 0.85f));
                float drop = reach * 0.50f, lift = height * 0.085f, spin = Next() * 6.28f;
                var top = new Vector3((Next() - 0.5f) * 0.05f, y + lift, (Next() - 0.5f) * 0.05f);
                for (int i = 0; i < points; i++)
                {
                    float a = spin + i * PI * 2f / points, half = PI / points, r = reach * (0.72f + Next() * 0.46f);
                    Vector3 tip = new Vector3(Cos(a) * r, y - drop * (0.7f + Next() * 0.5f), Sin(a) * r);
                    Vector3 left = new Vector3(Cos(a - half) * r * 0.50f, y - drop * 0.12f, Sin(a - half) * r * 0.50f);
                    Vector3 right = new Vector3(Cos(a + half) * r * 0.50f, y - drop * 0.12f, Sin(a + half) * r * 0.50f);
                    Vector3 spine = Vector3.Lerp(top, tip, 0.55f) + Vector3.up * reach * 0.10f;
                    k.Triangle(top, spine, left); k.Triangle(top, right, spine);
                    k.Triangle(spine, tip, left); k.Triangle(spine, right, tip);
                }
            }
            return k;
            float Next() => (float)random.NextDouble();
        }

        /// <summary>Ball of flat triangles. Vertex colour marks the edges, so the shader can draw thin struts.</summary>
        public static MeshKit Dome(float radius)
        {
            var k = new MeshKit();
            float g = (1f + Sqrt(5f)) * 0.5f;
            var v = new[] { new Vector3(-1, g, 0), new Vector3(1, g, 0), new Vector3(-1, -g, 0), new Vector3(1, -g, 0), new Vector3(0, -1, g), new Vector3(0, 1, g), new Vector3(0, -1, -g), new Vector3(0, 1, -g), new Vector3(g, 0, -1), new Vector3(g, 0, 1), new Vector3(-g, 0, -1), new Vector3(-g, 0, 1) };
            int[] f = { 0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11, 1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8, 3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9, 4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1 };
            for (int i = 0; i < f.Length; i += 3) Split(v[f[i]].normalized, v[f[i + 1]].normalized, v[f[i + 2]].normalized, 2);
            return k;

            void Split(Vector3 a, Vector3 b, Vector3 c, int depth)
            {
                if (depth > 0)
                {
                    Vector3 ab = (a + b).normalized, bc = (b + c).normalized, ca = (c + a).normalized;
                    Split(a, ab, ca, depth - 1); Split(ab, b, bc, depth - 1); Split(ca, bc, c, depth - 1); Split(ab, bc, ca, depth - 1);
                    return;
                }
                Vector3 flat = (a + b + c).normalized;
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), flat) < 0f) (b, c) = (c, b);
                k.Tint = new Color32(255, 0, 0, 255); int i = k.Point(a * radius, Vector3.Lerp(flat, a, 0.55f).normalized);
                k.Tint = new Color32(0, 255, 0, 255); k.Point(b * radius, Vector3.Lerp(flat, b, 0.55f).normalized);
                k.Tint = new Color32(0, 0, 255, 255); k.Point(c * radius, Vector3.Lerp(flat, c, 0.55f).normalized);
                k.Index(i, i + 1, i + 2);
            }
        }

        /// <summary>Lattice radio mast.</summary>
        public static MeshKit Mast(float height, float foot, float head)
        {
            var k = new MeshKit();
            int bays = RoundToInt(height / 1.4f);
            for (int b = 0; b < bays; b++)
            {
                float y0 = height * b / bays, y1 = height * (b + 1) / bays, r0 = Lerp(foot, head, b / (float)bays), r1 = Lerp(foot, head, (b + 1) / (float)bays);
                for (int s = 0; s < 4; s++)
                {
                    Vector3 a = Corner(s, r0, y0), c = Corner(s, r1, y1);
                    k.Beam(a, c, 0.075f);
                    k.Beam(c, Corner(s + 1, r1, y1), 0.045f);
                    k.Beam(b % 2 == 0 ? a : Corner(s + 1, r0, y0), b % 2 == 0 ? Corner(s + 1, r1, y1) : c, 0.04f);
                }
            }
            foreach (float a in new[] { 0.3f, 2.4f, 4.5f })
                k.Box(new Vector3(Cos(a) * (head + 0.18f), height * 0.9f, Sin(a) * (head + 0.18f)), new Vector3(0.16f, 1.6f, 0.16f));
            k.Tube(new Vector3(0f, height, 0f), new Vector3(0f, height + 2.4f, 0f), 0.03f, 0.015f, 5);
            return k;
            static Vector3 Corner(int s, float r, float y) => new Vector3((s & 3) == 0 || (s & 3) == 3 ? -r : r, y, (s & 3) < 2 ? -r : r);
        }

        /// <summary>Handrail from a to b, with posts.</summary>
        public static void Rail(MeshKit k, Vector3 a, Vector3 b, float height)
        {
            int posts = Max(1, RoundToInt(Vector3.Distance(a, b) / 1.5f));
            for (int i = 0; i <= posts; i++)
            {
                Vector3 p = Vector3.Lerp(a, b, i / (float)posts);
                k.Tube(p, p + Vector3.up * height, 0.028f, 0.028f, 6, false);
            }
            foreach (float y in new[] { 0.52f, 1f }) k.Tube(a + Vector3.up * height * y, b + Vector3.up * height * y, 0.03f, 0.03f, 6);
        }

        public static MeshKit LampPost(float height, out Vector3[] heads)
        {
            var k = new MeshKit();
            k.Tube(Vector3.zero, new Vector3(0f, 0.35f, 0f), 0.2f, 0.17f, 8);
            k.Tube(Vector3.zero, new Vector3(0f, height, 0f), 0.09f, 0.06f, 8);
            k.Beam(new Vector3(-0.75f, height - 0.1f, 0f), new Vector3(0.75f, height - 0.1f, 0f), 0.07f);
            heads = new[] { new Vector3(-0.6f, height + 0.12f, -0.08f), new Vector3(0.6f, height + 0.12f, -0.08f), new Vector3(-0.6f, height - 0.40f, -0.08f), new Vector3(0.6f, height - 0.40f, -0.08f) };
            foreach (Vector3 h in heads) k.Bevel(h, new Vector3(0.52f, 0.34f, 0.2f), 0.03f);
            return k;
        }

        public static MeshKit LampFaces(Vector3[] heads)
        {
            var k = new MeshKit();
            foreach (Vector3 h in heads) k.Box(h + new Vector3(0f, 0f, -0.1f), new Vector3(0.42f, 0.25f, 0.03f));
            return k;
        }

        public static void Tower(out MeshKit frame, out MeshKit glass, out MeshKit rail)
        {
            frame = new MeshKit(); glass = new MeshKit(); rail = new MeshKit();
            const float deck = 6.2f, foot = 1.75f, top = 1.45f;
            for (int s = 0; s < 4; s++)
                for (int b = 0; b < 3; b++)
                {
                    Vector3 a = Leg(s, b / 3f), c = Leg(s, (b + 1) / 3f), d = Leg(s + 1, b / 3f), e = Leg(s + 1, (b + 1) / 3f);
                    frame.Beam(a, c, 0.2f); frame.Beam(c, e, 0.1f); frame.Beam(a, e, 0.09f); frame.Beam(d, c, 0.09f);
                }
            frame.Box(new Vector3(0f, deck, 0f), new Vector3(4.2f, 0.18f, 4.2f));
            frame.Bevel(new Vector3(0f, deck + 0.6f, 0f), new Vector3(2.9f, 1.05f, 2.9f), 0.03f);
            frame.Bevel(new Vector3(0f, deck + 2.45f, 0f), new Vector3(3.7f, 0.22f, 3.7f), 0.05f);
            foreach (int x in new[] { -1, 0, 1 })
                foreach (int z in new[] { -1, 0, 1 })
                    if (x != 0 || z != 0) frame.Box(new Vector3(x * 1.4f, deck + 1.72f, z * 1.4f), new Vector3(0.12f, 1.3f, 0.12f));
            glass.Box(new Vector3(0f, deck + 1.72f, 0f), new Vector3(2.7f, 1.2f, 2.7f));
            for (int s = 0; s < 4; s++) Rail(rail, Quaternion.Euler(0f, s * 90f, 0f) * new Vector3(-2f, deck + 0.1f, -2f), Quaternion.Euler(0f, s * 90f, 0f) * new Vector3(-2f, deck + 0.1f, 2f), 1f);

            Vector3 Leg(int s, float f)
            {
                float r = Lerp(foot, top, f);
                return new Vector3((s & 3) == 0 || (s & 3) == 3 ? -r : r, f * deck, (s & 3) < 2 ? -r : r);
            }
        }

        /// <summary>Roof unit with a grille and feet.</summary>
        public static MeshKit AirUnit(float w, float h, float d)
        {
            var k = new MeshKit();
            k.Bevel(new Vector3(0f, h * 0.5f + 0.1f, 0f), new Vector3(w, h, d), 0.03f);
            for (int i = 0; i < 7; i++) k.Box(new Vector3(0f, 0.25f + i * (h - 0.3f) / 6f, -d * 0.5f), new Vector3(w * 0.8f, 0.05f, 0.05f), Quaternion.Euler(30f, 0f, 0f));
            foreach (int x in new[] { -1, 1 }) k.Box(new Vector3(x * w * 0.4f, 0.05f, 0f), new Vector3(0.1f, 0.12f, d));
            k.Tube(new Vector3(0f, h + 0.1f, 0f), new Vector3(0f, h + 0.22f, 0f), Min(w, d) * 0.36f, Min(w, d) * 0.36f, 14);
            return k;
        }
    }
}
