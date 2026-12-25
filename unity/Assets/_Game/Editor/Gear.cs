using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Game.EditorTools
{
    /// <summary>Our own rifle, gloved arms and helicopter. None of them follows a real product.</summary>
    public static class Gear
    {
        static readonly Quaternion AlongZ = Quaternion.identity;

        /// <summary>A smooth skin through oval rings. Each ring is centre, half width, half height, squareness.</summary>
        public static void Loft(MeshKit k, (Vector3 c, float w, float h, float square)[] rings, int sides, float fold = 0f, int seed = 0)
        {
            var p = new Vector3[rings.Length, sides + 1];
            for (int r = 0; r < rings.Length; r++)
            {
                Vector3 line = rings[Min(r + 1, rings.Length - 1)].c - rings[Max(r - 1, 0)].c;
                Quaternion turn = Quaternion.LookRotation(line, Abs(line.normalized.y) > 0.95f ? Vector3.forward : Vector3.up);
                for (int s = 0; s <= sides; s++)
                {
                    float a = (s % sides) * PI * 2f / sides, x = Cos(a), y = Sin(a), power = Lerp(1f, 0.45f, rings[r].square);
                    x = Sign(x) * Pow(Abs(x), power); y = Sign(y) * Pow(Abs(y), power);
                    float swell = 1f + fold * (PerlinNoise(r * 0.62f + seed, (s % sides) * 0.42f + seed) - 0.5f + 0.35f * Sin(r * 1.9f + 2f * Sin(a + seed)));
                    p[r, s] = rings[r].c + turn * new Vector3(x * rings[r].w * swell, y * rings[r].h * swell, 0f);
                }
            }
            var index = new int[rings.Length, sides + 1];
            for (int r = 0; r < rings.Length; r++)
                for (int s = 0; s <= sides; s++)
                {
                    Vector3 around = p[r, (s + 1) % sides] - p[r, (s + sides - 1) % sides], along = p[Min(r + 1, rings.Length - 1), s] - p[Max(r - 1, 0), s];
                    index[r, s] = k.Point(p[r, s], Vector3.Cross(around.normalized, along.normalized).normalized);
                }
            for (int r = 0; r < rings.Length - 1; r++)
                for (int s = 0; s < sides; s++)
                {
                    k.Index(index[r, s], index[r, s + 1], index[r + 1, s]);
                    k.Index(index[r + 1, s], index[r, s + 1], index[r + 1, s + 1]);
                }
            for (int end = 0; end < 2; end++)
            {
                int r = end == 0 ? 0 : rings.Length - 1;
                for (int s = 0; s < sides; s++)
                    if (end == 0) k.Triangle(rings[r].c, p[r, s + 1], p[r, s]); else k.Triangle(rings[r].c, p[r, s], p[r, s + 1]);
            }
        }

        static void Limb(MeshKit k, float width, params Vector3[] joints)
        {
            for (int i = 0; i < joints.Length - 1; i++)
            {
                k.Tube(joints[i], joints[i + 1], width, width * 0.95f, 10, false);
                Ball(k, joints[i + 1], width * (i == joints.Length - 2 ? 0.98f : 1.04f));
            }
            Ball(k, joints[0], width);
        }

        public static void Ball(MeshKit k, Vector3 centre, float radius)
        {
            const int rings = 6, sides = 10;
            int first = -1;
            for (int r = 0; r <= rings; r++)
                for (int s = 0; s <= sides; s++)
                {
                    float a = r * PI / rings, b = s * PI * 2f / sides;
                    var n = new Vector3(Sin(a) * Cos(b), Cos(a), Sin(a) * Sin(b));
                    int i = k.Point(centre + n * radius, n);
                    if (first < 0) first = i;
                }
            for (int r = 0; r < rings; r++)
                for (int s = 0; s < sides; s++)
                {
                    int i = first + r * (sides + 1) + s, down = i + sides + 1;
                    k.Index(i, i + 1, down); k.Index(i + 1, down + 1, down);
                }
        }

        /// <summary>The rifle points along +Z. Zero is the top rear of the receiver.</summary>
        public static Transform Rifle(Scenery scenery, Transform eye)
        {
            Transform weapon = Blockout.Group("Rifle", eye);
            Part("Rifle metal", "GunMetal", k =>
            {
                k.Tube(new Vector3(0f, -0.030f, 0.30f), new Vector3(0f, -0.030f, 0.66f), 0.0105f, 0.0095f, 14);
                k.Tube(new Vector3(0f, -0.030f, 0.63f), new Vector3(0f, -0.030f, 0.71f), 0.0165f, 0.0165f, 14);
                for (int i = 0; i < 3; i++) k.Box(new Vector3(0f, -0.030f, 0.650f + i * 0.02f), new Vector3(0.036f, 0.012f, 0.008f));
                // Rail along the top, tooth by tooth
                k.Box(new Vector3(0f, 0.004f, 0.24f), new Vector3(0.020f, 0.008f, 0.60f));
                for (int i = 0; i < 38; i++) k.Bevel(new Vector3(0f, 0.0105f, -0.05f + i * 0.0155f), new Vector3(0.024f, 0.007f, 0.0085f), 0.0015f);
                // Folding front sight with two round ears
                k.Bevel(new Vector3(0f, 0.016f, 0.50f), new Vector3(0.022f, 0.008f, 0.040f), 0.002f);
                foreach (int s in new[] { -1, 1 }) k.Beam(new Vector3(s * 0.009f, 0.019f, 0.485f), new Vector3(s * 0.009f, 0.019f, 0.515f), 0.0045f); // folded low, so it never covers the target
                // Sight base, side knobs, bolt, pins
                k.Bevel(new Vector3(0f, 0.022f, 0.115f), new Vector3(0.036f, 0.018f, 0.085f), 0.003f);
                k.Tube(new Vector3(0.016f, 0.024f, 0.135f), new Vector3(0.030f, 0.024f, 0.135f), 0.010f, 0.010f, 12);
                k.Tube(new Vector3(-0.030f, 0.024f, 0.095f), new Vector3(-0.016f, 0.024f, 0.095f), 0.007f, 0.007f, 12);
                k.Bevel(new Vector3(-0.024f, -0.022f, 0.045f), new Vector3(0.004f, 0.020f, 0.085f), 0.0015f);
                k.Tube(new Vector3(-0.044f, -0.012f, 0.085f), new Vector3(-0.022f, -0.012f, 0.085f), 0.0055f, 0.0055f, 10);
                foreach (var (y, z) in new[] { (-0.052f, 0.115f), (-0.060f, -0.045f), (-0.048f, 0.02f) }) k.Tube(new Vector3(-0.027f, y, z), new Vector3(0.027f, y, z), 0.0045f, 0.0045f, 10);
                k.Tube(new Vector3(0f, -0.032f, -0.24f), new Vector3(0f, -0.032f, -0.07f), 0.014f, 0.014f, 12);
            });
            Part("Rifle body", "GunBody", k =>
            {
                // Two-part receiver with a sloped lower half: our own outline
                k.Bevel(new Vector3(0f, -0.020f, 0.045f), new Vector3(0.046f, 0.044f, 0.25f), 0.006f);
                k.Bevel(new Vector3(0f, -0.056f, 0.020f), new Vector3(0.040f, 0.040f, 0.19f), 0.006f);
                k.Bevel(new Vector3(0f, -0.080f, 0.092f), new Vector3(0.042f, 0.052f, 0.078f), 0.006f);
                // Six-sided handguard with cut slots
                Loft(k, new[] { (new Vector3(0f, -0.028f, 0.165f), 0.029f, 0.030f, 0.55f), (new Vector3(0f, -0.028f, 0.18f), 0.031f, 0.032f, 0.55f), (new Vector3(0f, -0.028f, 0.49f), 0.028f, 0.029f, 0.55f), (new Vector3(0f, -0.028f, 0.50f), 0.024f, 0.025f, 0.55f) }, 16);
                for (int i = 0; i < 7; i++) foreach (int s in new[] { -1, 1 }) k.Bevel(new Vector3(s * 0.030f, -0.028f, 0.205f + i * 0.042f), new Vector3(0.006f, 0.012f, 0.030f), 0.002f);
            });
            Part("Rifle magazine", "GunBody", k =>
            {
                for (int i = 0; i < 6; i++) k.Bevel(new Vector3(0f, -0.115f - i * 0.024f, 0.095f + i * i * 0.0017f), new Vector3(0.026f, 0.027f, 0.062f), 0.003f);
                k.Bevel(new Vector3(0f, -0.254f, 0.139f), new Vector3(0.032f, 0.012f, 0.070f), 0.003f);
            });
            Part("Rifle grip", "GunBody", k =>
            {
                k.Box(new Vector3(0f, -0.105f, -0.035f), new Vector3(0.034f, 0.105f, 0.044f), Quaternion.Euler(18f, 0f, 0f)); // grip
                k.Beam(new Vector3(0f, -0.100f, 0.052f), new Vector3(0f, -0.100f, -0.012f), 0.006f);
                k.Bevel(new Vector3(0f, -0.045f, -0.225f), new Vector3(0.036f, 0.080f, 0.13f), 0.010f); // stock
                k.Bevel(new Vector3(0f, -0.055f, -0.297f), new Vector3(0.038f, 0.125f, 0.022f), 0.006f);
                // Window sight: one thin hood, open in the middle
                for (int i = 0; i < 24; i++)
                {
                    Vector3 p = Hoop(i), q = Hoop(i + 1), back = Vector3.forward * 0.034f;
                    Vector3 centre = new Vector3(0f, 0.056f, 0.10f), P = centre + (p - centre) * 1.17f, Q = centre + (q - centre) * 1.17f;
                    k.Quad(p, P, Q, q); k.Quad(q + back, Q + back, P + back, p + back);
                    k.Quad(P, P + back, Q + back, Q); k.Quad(q, q + back, p + back, p);
                }
                static Vector3 Hoop(int i)
                {
                    float a = -i * PI * 2f / 24f, x = Cos(a), y = Sin(a);
                    return new Vector3(Sign(x) * Pow(Abs(x), 0.6f) * 0.021f, 0.056f + Sign(y) * Pow(Abs(y), 0.6f) * 0.024f, 0.10f);
                }
            });
            Transform left = Blockout.Group("Left arm", weapon);
            Part("Glove left", "Glove", k =>
            {
                // Left hand holds the handguard from below
                Loft(k, new[] { (new Vector3(-0.058f, -0.125f, 0.235f), 0.030f, 0.026f, 0.2f), (new Vector3(-0.045f, -0.098f, 0.285f), 0.043f, 0.026f, 0.3f), (new Vector3(-0.030f, -0.080f, 0.330f), 0.047f, 0.023f, 0.35f), (new Vector3(-0.020f, -0.072f, 0.375f), 0.043f, 0.018f, 0.3f) }, 16, 0.10f, 3);
                for (int i = 0; i < 4; i++)
                {
                    float z = 0.300f + i * 0.0235f;
                    Limb(k, 0.0115f, new Vector3(-0.012f, -0.074f, z), new Vector3(0.026f, -0.070f, z + 0.004f), new Vector3(0.043f, -0.044f, z + 0.006f), new Vector3(0.036f, -0.020f, z + 0.006f));
                }
                Limb(k, 0.0118f, new Vector3(-0.054f, -0.092f, 0.295f), new Vector3(-0.049f, -0.060f, 0.322f), new Vector3(-0.038f, -0.036f, 0.350f));
            }, left);
            Part("Glove right", "Glove", k =>
            {
                // Right hand holds the grip
                Loft(k, new[] { (new Vector3(0.045f, -0.165f, -0.130f), 0.029f, 0.030f, 0.2f), (new Vector3(0.036f, -0.130f, -0.090f), 0.030f, 0.042f, 0.3f), (new Vector3(0.026f, -0.100f, -0.055f), 0.026f, 0.044f, 0.3f), (new Vector3(0.022f, -0.092f, -0.028f), 0.018f, 0.036f, 0.3f) }, 16, 0.10f, 9);
                for (int i = 0; i < 3; i++)
                {
                    float y = -0.088f - i * 0.0225f, z = -0.010f - i * 0.008f;
                    Limb(k, 0.0112f, new Vector3(0.028f, y, z - 0.025f), new Vector3(0.024f, y, z + 0.010f), new Vector3(-0.004f, y, z + 0.020f), new Vector3(-0.024f, y, z + 0.002f));
                }
                Limb(k, 0.0105f, new Vector3(0.030f, -0.068f, -0.030f), new Vector3(0.030f, -0.062f, 0.012f), new Vector3(0.024f, -0.066f, 0.048f));
                Limb(k, 0.0125f, new Vector3(0.020f, -0.066f, -0.075f), new Vector3(-0.012f, -0.052f, -0.066f), new Vector3(-0.030f, -0.052f, -0.036f));
            });
            Part("Sleeve left", "Sleeve", k => Arm(k, new Vector3(-0.300f, -0.400f, -0.240f), new Vector3(-0.060f, -0.128f, 0.232f), 0.082f, 0.040f, 21), left);
            Part("Sleeve right", "Sleeve", k => Arm(k, new Vector3(0.200f, -0.420f, -0.460f), new Vector3(0.047f, -0.170f, -0.135f), 0.078f, 0.040f, 57));
            var pose = weapon.gameObject.AddComponent<Game.Weapons.RifleView>();
            var data = new UnityEditor.SerializedObject(pose);
            data.FindProperty("portraitPosition").vector3Value = new Vector3(0.105f, -0.150f, 0.205f);
            data.FindProperty("portraitAngles").vector3Value = new Vector3(-2.5f, -5f, 2f);
            data.FindProperty("landscapePosition").vector3Value = new Vector3(0.170f, -0.150f, 0.300f);
            data.FindProperty("landscapeAngles").vector3Value = new Vector3(-1.5f, -6f, 2f);
            data.ApplyModifiedPropertiesWithoutUndo();
            pose.Apply(false);
            return weapon;

            static void Arm(MeshKit k, Vector3 elbow, Vector3 wrist, float thick, float thin, int seed)
            {
                const int n = 26;
                var rings = new (Vector3, float, float, float)[n];
                for (int i = 0; i < n; i++)
                {
                    float t = i / (n - 1f), r = Lerp(thick, thin, Pow(t, 1.15f));
                    if (i >= n - 3) r = thin * 1.12f; // stitched cuff
                    rings[i] = (Vector3.Lerp(elbow, wrist, t) - Vector3.up * Sin(t * PI) * 0.018f, r, r, 0f);
                }
                Loft(k, rings, 28, 0.17f, seed);
            }

            void Part(string name, string material, Action<MeshKit> build, Transform parent = null)
            {
                GameObject part = scenery.Place(name, () => { var k = new MeshKit(); build(k); return k; }, material, Vector3.zero, 0f, parent != null ? parent : weapon, false);
                part.transform.localPosition = Vector3.zero;
                part.transform.localRotation = AlongZ;
            }
        }

        /// <summary>Transport helicopter with a high tail and five blades. The nose points along +Z.</summary>
        public static Transform Helicopter(Scenery scenery, Transform parent, Vector3 at, float turn)
        {
            Transform craft = Blockout.Group("Helicopter", parent);
            Part("Helicopter body", "HeliBody", k =>
            {
                Loft(k, new[]
                {
                    (new Vector3(0f, 0.95f, 6.1f), 0.25f, 0.22f, 0.2f), (new Vector3(0f, 1.05f, 5.8f), 0.70f, 0.55f, 0.3f), (new Vector3(0f, 1.30f, 4.9f), 1.02f, 0.92f, 0.4f),
                    (new Vector3(0f, 1.52f, 3.9f), 1.16f, 1.16f, 0.5f), (new Vector3(0f, 1.60f, 2.6f), 1.20f, 1.25f, 0.6f), (new Vector3(0f, 1.60f, -1.4f), 1.20f, 1.25f, 0.6f),
                    (new Vector3(0f, 1.78f, -2.8f), 0.98f, 1.02f, 0.5f), (new Vector3(0f, 2.10f, -4.2f), 0.52f, 0.62f, 0.3f), (new Vector3(0f, 2.35f, -7.6f), 0.27f, 0.34f, 0.2f), (new Vector3(0f, 2.55f, -9.0f), 0.18f, 0.26f, 0.2f)
                }, 24);
                foreach (int s in new[] { -1, 1 })
                {
                    Loft(k, new[] { (new Vector3(s * 0.62f, 3.02f, 2.6f), 0.24f, 0.20f, 0.2f), (new Vector3(s * 0.62f, 3.05f, 2.3f), 0.38f, 0.33f, 0.2f), (new Vector3(s * 0.62f, 3.05f, -0.8f), 0.36f, 0.32f, 0.2f), (new Vector3(s * 0.62f, 2.98f, -1.7f), 0.20f, 0.20f, 0.2f) }, 14);
                    k.Beam(new Vector3(s * 1.1f, 0.7f, 2.4f), new Vector3(s * 1.55f, -0.05f, 2.2f), 0.13f);
                    k.Bevel(new Vector3(s * 0.95f, 2.35f, -8.2f), new Vector3(1.7f, 0.07f, 0.75f), 0.02f);
                    k.Box(new Vector3(s * 1.215f, 1.55f, 0.4f), new Vector3(0.05f, 1.65f, 0.06f));
                    k.Box(new Vector3(s * 1.215f, 2.42f, 0.4f), new Vector3(0.06f, 0.06f, 3.6f));
                }
                k.Box(new Vector3(0f, 3.35f, -9.2f), new Vector3(0.12f, 2.1f, 0.85f), Quaternion.Euler(-28f, 0f, 0f));
                k.Bevel(new Vector3(0f, 3.12f, 0.5f), new Vector3(1.0f, 0.55f, 2.6f), 0.12f);
            });
            Part("Helicopter dark parts", "DarkMetal", k =>
            {
                k.Tube(new Vector3(0f, 3.3f, 0.5f), new Vector3(0f, 4.0f, 0.5f), 0.13f, 0.11f, 10);
                k.Tube(new Vector3(0f, 3.88f, 0.5f), new Vector3(0f, 4.06f, 0.5f), 0.36f, 0.30f, 12);
                foreach (int s in new[] { -1, 1 }) k.Tube(new Vector3(s * 1.45f, -0.1f, 2.2f), new Vector3(s * 1.72f, -0.1f, 2.2f), 0.36f, 0.36f, 16);
                k.Tube(new Vector3(-0.12f, 0.15f, -7.2f), new Vector3(0.12f, 0.15f, -7.2f), 0.24f, 0.24f, 14);
                k.Beam(new Vector3(0f, 2.1f, -7f), new Vector3(0f, 0.15f, -7.2f), 0.1f);
            });
            Part("Helicopter glass", "HeliGlass", k =>
            {
                foreach (int s in new[] { -1, 1 })
                {
                    Pane(k, s, new Vector3(0.06f, 1.62f, 5.52f), new Vector3(0.10f, 2.42f, 4.50f), new Vector3(0.80f, 2.32f, 4.28f), new Vector3(0.80f, 1.60f, 5.10f));
                    Pane(k, s, new Vector3(1.02f, 1.52f, 4.80f), new Vector3(0.96f, 2.32f, 4.20f), new Vector3(1.12f, 2.36f, 3.20f), new Vector3(1.24f, 1.52f, 3.20f));
                    for (int i = 0; i < 2; i++) Pane(k, s, new Vector3(1.235f, 1.6f, 1.7f - i * 2.3f), new Vector3(1.20f, 2.2f, 1.7f - i * 2.3f), new Vector3(1.20f, 2.2f, 0.8f - i * 2.3f), new Vector3(1.235f, 1.6f, 0.8f - i * 2.3f));
                }
            });
            Transform rotor = Blockout.Group("Main rotor", craft);
            rotor.localPosition = new Vector3(0f, 4.0f, 0.5f);
            Part("Main blades", "DarkMetal", k => { for (int i = 0; i < 5; i++) { Quaternion q = Quaternion.Euler(0f, i * 72f, 0f); for (int j = 0; j < 4; j++) k.Box(q * new Vector3(0f, 0.02f + j * j * 0.022f, 1.4f + j * 1.85f), new Vector3(0.42f, 0.05f, 1.9f), q * Quaternion.Euler(-1.2f * j, 0f, 0f)); } }, rotor);
            Transform tail = Blockout.Group("Tail rotor", craft);
            tail.localPosition = new Vector3(0.22f, 4.1f, -9.55f);
            Part("Tail blades", "DarkMetal", k => { for (int i = 0; i < 4; i++) { Quaternion q = Quaternion.Euler(i * 90f, 0f, 0f); k.Box(q * new Vector3(0f, 0.75f, 0f), new Vector3(0.04f, 1.4f, 0.2f), q); } }, tail);
            craft.SetPositionAndRotation(at, Quaternion.Euler(6f, turn, 4f));
            foreach (Transform t in craft.GetComponentsInChildren<Transform>()) t.gameObject.isStatic = false;
            rotor.gameObject.AddComponent<Game.Art.Spin>().Set(Vector3.up, 1500f);
            tail.gameObject.AddComponent<Game.Art.Spin>().Set(Vector3.right, 2600f);
            craft.gameObject.AddComponent<Game.Art.Hover>();
            return craft;

            void Part(string name, string material, Action<MeshKit> build, Transform under = null)
            {
                GameObject part = scenery.Place(name, () => { var k = new MeshKit(); build(k); return k; }, material, Vector3.zero, 0f, under != null ? under : craft);
                part.transform.localPosition = Vector3.zero;
                part.transform.localRotation = Quaternion.identity;
            }
        }

        static void Pane(MeshKit k, int side, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            Vector3 M(Vector3 v) => new Vector3(v.x * side, v.y, v.z);
            Vector3 n = Vector3.Cross(M(b) - M(a), M(c) - M(a)).normalized, away = (M(a) + M(c)) * 0.5f - new Vector3(0f, 1.6f, 3f);
            if (Vector3.Dot(n, away) < 0f) n = -n;
            Vector3 lift = n * 0.05f;
            bool front = Vector3.Dot(Vector3.Cross(M(b) - M(a), M(c) - M(a)), n) > 0f;
            if (front) k.Quad(M(a) + lift, M(b) + lift, M(c) + lift, M(d) + lift); else k.Quad(M(d) + lift, M(c) + lift, M(b) + lift, M(a) + lift);
        }
    }
}
