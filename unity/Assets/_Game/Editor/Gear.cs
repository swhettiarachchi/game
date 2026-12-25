using System;
using System.Collections.Generic;
using System.Linq;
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

        /// <summary>Our own pistol: a square slide with cut corners over a slim frame. Its grip is where the rifle has its grip, so the same right hand holds it.</summary>
        public static Transform Pistol(Scenery scenery, Transform eye, Transform rifle)
        {
            Transform weapon = Blockout.Group("Pistol", eye), slide = Blockout.Group("Slide", weapon);
            var dark = new Color32(120, 122, 128, 255);
            Part("Pistol slide", "GunMetal", slide, k =>
            {
                Side(k, 0.0132f, 0.0030f, 0f, (-0.066f, -0.034f), (-0.064f, -0.008f), (-0.056f, -0.003f), (0.128f, -0.003f), (0.142f, -0.010f), (0.146f, -0.020f), (0.146f, -0.038f), (-0.066f, -0.038f));
                foreach (int s in new[] { -1, 1 })
                {
                    for (int i = 0; i < 7; i++) k.Box(new Vector3(s * 0.0131f, -0.021f, -0.055f + i * 0.0058f), new Vector3(0.0018f, 0.025f, 0.0026f), Quaternion.Euler(-14f, 0f, 0f));
                    for (int i = 0; i < 4; i++) k.Box(new Vector3(s * 0.0131f, -0.022f, 0.108f + i * 0.0058f), new Vector3(0.0018f, 0.021f, 0.0026f), Quaternion.Euler(-14f, 0f, 0f));
                    k.Bevel(new Vector3(s * 0.0064f, 0.0010f, -0.047f), new Vector3(0.0064f, 0.0085f, 0.011f), 0.0012f);
                }
                k.Bevel(new Vector3(0f, 0.0010f, 0.128f), new Vector3(0.0038f, 0.0085f, 0.012f), 0.0010f);
                k.Tint = new Color32(210, 212, 216, 255);
                k.Bevel(new Vector3(0.0060f, -0.0085f, 0.030f), new Vector3(0.0160f, 0.0125f, 0.052f), 0.0015f); // chamber in the port
                k.Tube(new Vector3(0f, -0.022f, 0.140f), new Vector3(0f, -0.022f, 0.150f), 0.0074f, 0.0074f, 18);
                k.Tint = new Color32(20, 20, 22, 255);
                k.Tube(new Vector3(0f, -0.022f, 0.1495f), new Vector3(0f, -0.022f, 0.1505f), 0.0048f, 0.0048f, 14);
            });
            Part("Pistol frame", "GunBody", weapon, k =>
            {
                k.Tint = dark;
                Side(k, 0.0118f, 0.0025f, 0f, (-0.058f, -0.039f), (0.138f, -0.039f), (0.138f, -0.056f), (0.060f, -0.060f), (-0.020f, -0.060f), (-0.054f, -0.054f));
                for (int i = 0; i < 3; i++) k.Bevel(new Vector3(0f, -0.0575f, 0.092f + i * 0.014f), new Vector3(0.0200f, 0.0060f, 0.0090f), 0.0010f);
                k.Hose(0.0034f, 8, new Vector3(0f, -0.057f, 0.068f), new Vector3(0f, -0.074f, 0.066f), new Vector3(0f, -0.087f, 0.056f), new Vector3(0f, -0.090f, 0.030f), new Vector3(0f, -0.086f, 0.004f), new Vector3(0f, -0.074f, -0.008f));
                k.Hose(0.0028f, 6, new Vector3(0f, -0.058f, 0.030f), new Vector3(0f, -0.068f, 0.026f), new Vector3(0f, -0.079f, 0.031f));
                Side(k, 0.0150f, 0.0055f, 0f, (-0.056f, -0.050f), (0.002f, -0.056f), (-0.010f, -0.082f), (-0.032f, -0.160f), (-0.078f, -0.156f), (-0.066f, -0.105f), (-0.056f, -0.076f));
                k.Tint = new Color32(84, 86, 90, 255);
                foreach (int s in new[] { -1, 1 })
                {
                    for (int i = 0; i < 9; i++) k.Box(new Vector3(s * 0.0152f, -0.088f - i * 0.0070f, -0.036f - i * 0.0021f), new Vector3(0.0014f, 0.0034f, 0.030f), Quaternion.Euler(4f, 0f, 0f));
                    k.Bevel(new Vector3(s * 0.0125f, -0.043f, 0.000f), new Vector3(0.0030f, 0.0050f, 0.030f), 0.0010f);
                    k.Tube(new Vector3(s * 0.0110f, -0.050f, 0.046f), new Vector3(s * 0.0128f, -0.050f, 0.046f), 0.0026f, 0.0026f, 10);
                }
            });
            Part("Pistol magazine", "GunBody", weapon, k => { k.Tint = dark; Side(k, 0.0155f, 0.0025f, 0f, (-0.028f, -0.160f), (-0.030f, -0.169f), (-0.082f, -0.165f), (-0.080f, -0.156f)); });
            foreach (Transform arm in rifle.Cast<Transform>().Where(IsArm).ToArray()) Copy(arm, weapon, new Vector3(0f, 0f, 0.012f), Quaternion.identity);
            Transform left = Blockout.Group("Left arm", weapon);
            Quaternion turn = Quaternion.Euler(0f, 24f, 14f); // the other hand closes around the first one
            var held = new Vector3(-0.012f, -0.116f, 0.002f);
            foreach (Transform arm in rifle.Find("Left arm").Cast<Transform>().ToArray()) Copy(arm, left, held - turn * new Vector3(-0.010f, -0.070f, 0.335f), turn);
            var pose = weapon.gameObject.AddComponent<Game.Weapons.RifleView>();
            var data = new UnityEditor.SerializedObject(pose);
            data.FindProperty("portraitPosition").vector3Value = new Vector3(0.070f, -0.095f, 0.40f);
            data.FindProperty("portraitAngles").vector3Value = new Vector3(-2f, -4f, 1f);
            data.FindProperty("landscapePosition").vector3Value = new Vector3(0.105f, -0.090f, 0.33f);
            data.FindProperty("landscapeAngles").vector3Value = new Vector3(-1.5f, -5f, 1f);
            data.ApplyModifiedPropertiesWithoutUndo();
            pose.Apply(false);
            Shade(weapon);
            foreach (Transform part in weapon.GetComponentsInChildren<Transform>()) part.gameObject.isStatic = false;
            return weapon;

            void Part(string name, string material, Transform parent, Action<MeshKit> build)
            {
                GameObject part = scenery.Place(name, () => { var k = new MeshKit { Wear = true }; build(k); return k; }, material, Vector3.zero, 0f, parent, false);
                part.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            }

            static void Copy(Transform from, Transform to, Vector3 at, Quaternion turn)
            {
                Transform copy = UnityEngine.Object.Instantiate(from, to, false);
                copy.name = from.name;
                copy.SetLocalPositionAndRotation(at, turn);
            }
        }

        /// <summary>Our own hand grenade: a smooth steel body with a seam, fuse, safety lever and ring.</summary>
        public static void Grenade(MeshKit k)
        {
            var rings = new List<(Vector3, float, float, float)>();
            for (int i = 0; i <= 20; i++)
            {
                float a = -PI * 0.5f + i * PI / 20f, seam = i == 10 ? 1.035f : 1f;
                rings.Add((new Vector3(0f, Sin(a) * 0.036f, 0f), Max(0.004f, Pow(Max(0f, Cos(a)), 0.8f) * 0.0315f) * seam, Max(0.004f, Pow(Max(0f, Cos(a)), 0.8f) * 0.0315f) * seam, 0f));
            }
            Loft(k, rings.ToArray(), 26);
            k.Tint = new Color32(150, 152, 158, 255);
            k.Tube(new Vector3(0f, 0.032f, 0f), new Vector3(0f, 0.044f, 0f), 0.0140f, 0.0140f, 20);
            k.Tube(new Vector3(0f, 0.044f, 0f), new Vector3(0f, 0.060f, 0f), 0.0100f, 0.0088f, 20);
            k.Bevel(new Vector3(0.004f, 0.0625f, 0f), new Vector3(0.026f, 0.005f, 0.0125f), 0.0010f);
            Vector3[] lever = { new Vector3(0.016f, 0.062f, 0f), new Vector3(0.028f, 0.052f, 0f), new Vector3(0.0345f, 0.030f, 0f), new Vector3(0.0365f, 0.005f, 0f), new Vector3(0.0350f, -0.014f, 0f) };
            for (int i = 0; i < lever.Length - 1; i++)
            {
                Vector3 along = lever[i + 1] - lever[i];
                k.Box((lever[i] + lever[i + 1]) * 0.5f, new Vector3(0.0022f, along.magnitude + 0.001f, 0.0115f), Quaternion.FromToRotation(Vector3.up, along.normalized));
            }
            var ring = new Vector3[17];
            for (int i = 0; i < ring.Length; i++) ring[i] = new Vector3(-0.0225f + Cos(i * PI / 8f) * 0.0120f, 0.050f + Sin(i * PI / 8f) * 0.0120f, 0.004f);
            k.Hose(0.0011f, 6, ring);
            k.Tube(new Vector3(-0.0115f, 0.054f, 0.004f), new Vector3(0.0100f, 0.054f, 0.004f), 0.0013f, 0.0013f, 8);
        }

        static bool IsArm(Transform t) => t.name.StartsWith("Glove") || t.name.StartsWith("Sleeve");

        /// <summary>Soft baked shade between the parts, seen at every graphics level.</summary>
        static void Shade(Transform weapon) => BakedShade.Bake(weapon.GetComponentsInChildren<MeshFilter>(), 0.055f, 0.12f);

        /// <summary>A plate seen from the side: pairs are forward and up.</summary>
        static void Side(MeshKit k, float half, float cut, float x, params (float z, float y)[] outline) =>
            k.Plate(outline.Select(p => new Vector2(p.z, p.y)).ToArray(), half, cut, new Vector3(x, 0f, 0f), Vector3.forward, Vector3.up);

        /// <summary>The rifle points along +Z. Zero is the top rear of the receiver.</summary>
        public static Transform Rifle(Scenery scenery, Transform eye)
        {
            Transform weapon = Blockout.Group("Rifle", eye);
            Color32 black = new Color32(92, 95, 104, 255), hole = new Color32(16, 16, 18, 255), steel = new Color32(235, 238, 244, 255), plain = new Color32(255, 255, 255, 255);
            Part("Rifle metal", "GunMetal", k =>
            {
                // Barrel, gas block, brake with real openings
                k.Tube(new Vector3(0f, -0.030f, 0.16f), new Vector3(0f, -0.030f, 0.56f), 0.0100f, 0.0092f, 20, false);
                k.Tube(new Vector3(0f, -0.030f, 0.56f), new Vector3(0f, -0.030f, 0.645f), 0.0080f, 0.0080f, 20, false);
                k.Bevel(new Vector3(0f, -0.022f, 0.515f), new Vector3(0.021f, 0.034f, 0.030f), 0.003f);
                k.Tube(new Vector3(0f, -0.030f, 0.640f), new Vector3(0f, -0.030f, 0.650f), 0.0100f, 0.0128f, 20, false);
                k.Tube(new Vector3(0f, -0.030f, 0.650f), new Vector3(0f, -0.030f, 0.712f), 0.0128f, 0.0128f, 20);
                foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++)
                {
                    k.Tint = hole; k.Bevel(new Vector3(s * 0.0112f, -0.030f, 0.662f + i * 0.0165f), new Vector3(0.0045f, 0.0130f, 0.0085f), 0.0008f);
                    k.Tint = plain; k.Box(new Vector3(s * 0.0125f, -0.030f, 0.6547f + i * 0.0165f), new Vector3(0.0035f, 0.0150f, 0.0022f));
                }
                k.Tint = hole; k.Tube(new Vector3(0f, -0.030f, 0.7115f), new Vector3(0f, -0.030f, 0.7125f), 0.0062f, 0.0062f, 16);
                k.Tint = plain;
                // Rail along the top, tooth by tooth, with a low middle
                k.Box(new Vector3(0f, 0.0025f, 0.205f), new Vector3(0.0160f, 0.009f, 0.560f));
                for (int i = 0; i < 55; i++) k.Bevel(new Vector3(0f, 0.0095f, -0.068f + i * 0.0100f), new Vector3(0.0215f, 0.0058f, 0.0052f), 0.0013f);
                // Folded front sight
                k.Bevel(new Vector3(0f, 0.0155f, 0.452f), new Vector3(0.0210f, 0.0070f, 0.038f), 0.0018f);
                foreach (int s in new[] { -1, 1 }) k.Beam(new Vector3(s * 0.0080f, 0.0185f, 0.438f), new Vector3(s * 0.0080f, 0.0185f, 0.466f), 0.0036f);
                // Bolt in the open port, with its worn steel
                k.Tint = hole; k.Bevel(new Vector3(0.0196f, -0.0190f, 0.055f), new Vector3(0.0050f, 0.0175f, 0.070f), 0.0012f);
                k.Tint = steel; k.Tube(new Vector3(0.0125f, -0.0190f, 0.034f), new Vector3(0.0125f, -0.0190f, 0.086f), 0.0092f, 0.0092f, 16);
                k.Bevel(new Vector3(0.0208f, -0.0190f, 0.046f), new Vector3(0.0032f, 0.0060f, 0.014f), 0.0008f);
                k.Tint = plain;
                // Charging handle on the left, pins, selector, magazine button
                k.Tube(new Vector3(-0.046f, -0.0135f, 0.118f), new Vector3(-0.020f, -0.0135f, 0.118f), 0.0050f, 0.0040f, 12);
                k.Tube(new Vector3(-0.050f, -0.0135f, 0.118f), new Vector3(-0.043f, -0.0135f, 0.118f), 0.0068f, 0.0068f, 12);
                foreach (var (y, z, r) in new[] { (-0.055f, -0.070f, 0.0034f), (-0.055f, 0.142f, 0.0034f), (-0.057f, 0.012f, 0.0024f), (-0.057f, 0.036f, 0.0024f) })
                    k.Tube(new Vector3(-0.0178f, y, z), new Vector3(0.0178f, y, z), r, r, 12);
                foreach (int s in new[] { -1, 1 })
                {
                    k.Tube(new Vector3(s * 0.0150f, -0.0535f, -0.030f), new Vector3(s * 0.0188f, -0.0535f, -0.030f), 0.0062f, 0.0056f, 14);
                    k.Box(new Vector3(s * 0.0195f, -0.0500f, -0.022f), new Vector3(0.0028f, 0.0060f, 0.0230f), Quaternion.Euler(-24f, 0f, 0f));
                }
                k.Tube(new Vector3(0.0150f, -0.0660f, 0.046f), new Vector3(0.0196f, -0.0660f, 0.046f), 0.0050f, 0.0044f, 12);
                k.Hose(0.0030f, 8, new Vector3(0f, -0.070f, 0.022f), new Vector3(0f, -0.080f, 0.0165f), new Vector3(0f, -0.091f, 0.0205f));
                // Stock tube with stops
                k.Tube(new Vector3(0f, -0.0290f, -0.265f), new Vector3(0f, -0.0290f, -0.086f), 0.0142f, 0.0142f, 20);
                k.Tube(new Vector3(0f, -0.0290f, -0.098f), new Vector3(0f, -0.0290f, -0.086f), 0.0182f, 0.0182f, 20);
                // Sight: mount with clamp screws, base, two turrets
                Side(k, 0.0150f, 0.0022f, 0f, (0.072f, 0.0110f), (0.158f, 0.0110f), (0.152f, 0.0225f), (0.140f, 0.0300f), (0.092f, 0.0300f), (0.076f, 0.0225f));
                foreach (float z in new[] { 0.092f, 0.138f }) k.Tube(new Vector3(0.0140f, 0.0165f, z), new Vector3(0.0215f, 0.0165f, z), 0.0052f, 0.0052f, 6);
                k.Tube(new Vector3(0.0150f, 0.0440f, 0.117f), new Vector3(0.0310f, 0.0440f, 0.117f), 0.0072f, 0.0072f, 18);
                k.Tube(new Vector3(0.0305f, 0.0440f, 0.117f), new Vector3(0.0330f, 0.0440f, 0.117f), 0.0058f, 0.0052f, 18);
            });
            Part("Rifle body", "GunBody", k =>
            {
                // Upper and lower receiver: our own outline, two plates with cut edges
                k.Tint = black;
                Side(k, 0.0200f, 0.0045f, 0f, (-0.086f, -0.044f), (-0.084f, -0.012f), (-0.070f, 0.0005f), (0.160f, 0.0005f), (0.170f, -0.008f), (0.170f, -0.044f));
                Side(k, 0.0172f, 0.0035f, 0f, (-0.086f, -0.044f), (0.066f, -0.044f), (0.066f, -0.0720f), (0.000f, -0.0745f), (-0.040f, -0.0745f), (-0.086f, -0.0640f));
                Side(k, 0.0190f, 0.0035f, 0f, (0.056f, -0.044f), (0.160f, -0.044f), (0.152f, -0.0660f), (0.150f, -0.1040f), (0.066f, -0.1100f), (0.056f, -0.0740f));
                Side(k, 0.0208f, 0.0020f, 0f, (0.063f, -0.1020f), (0.153f, -0.0960f), (0.154f, -0.1050f), (0.064f, -0.1115f)); // lip of the magazine well
                foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) Side(k, 0.0014f, 0.0008f, s * 0.0192f, (0.074f + i * 0.026f, -0.060f), (0.092f + i * 0.026f, -0.060f), (0.092f + i * 0.026f, -0.0930f), (0.074f + i * 0.026f, -0.0940f));
                // Frame of the port, the ramp behind it, bolt catch
                foreach (float y in new[] { -0.0085f, -0.0300f }) k.Bevel(new Vector3(0.0205f, y, 0.055f), new Vector3(0.0028f, 0.0030f, 0.080f), 0.0008f);
                Side(k, 0.0050f, 0.0012f, 0.0215f, (-0.006f, -0.028f), (0.014f, -0.030f), (0.014f, -0.010f), (0.006f, -0.012f));
                k.Bevel(new Vector3(-0.0195f, -0.0560f, 0.046f), new Vector3(0.0036f, 0.0220f, 0.0100f), 0.0010f);
                // Trigger guard
                k.Hose(0.0036f, 8, new Vector3(0f, -0.0730f, 0.062f), new Vector3(0f, -0.0950f, 0.056f), new Vector3(0f, -0.1025f, 0.044f), new Vector3(0f, -0.1035f, 0.010f), new Vector3(0f, -0.0960f, -0.006f), new Vector3(0f, -0.0800f, -0.014f));
                // Handguard: eight long strips around a dark core. The side strips have openings
                k.Tint = hole;
                k.Tube(new Vector3(0f, -0.0290f, 0.172f), new Vector3(0f, -0.0290f, 0.488f), 0.0215f, 0.0215f, 16);
                k.Tint = plain;
                var axis = new Vector3(0f, -0.0290f, 0f);
                for (int face = 0; face < 8; face++)
                {
                    float a = face * PI / 4f;
                    Vector3 way = new Vector3(Cos(a), Sin(a), 0f), across = new Vector3(-Sin(a), Cos(a), 0f), at = axis + way * 0.0262f;
                    void Strip(float z0, float z1, float t0, float t1) =>
                        k.Plate(new[] { new Vector2(z0, t0), new Vector2(z1, t0), new Vector2(z1, t1), new Vector2(z0, t1) }, 0.0028f, 0.0010f, at, Vector3.forward, across);
                    if (face == 2) { Strip(0.171f, 0.490f, -0.0116f, 0.0116f); continue; }
                    Strip(0.171f, 0.490f, -0.0116f, -0.0046f); Strip(0.171f, 0.490f, 0.0046f, 0.0116f);
                    for (int i = 0; i < 8; i++) Strip(0.171f + i * 0.0437f, 0.184f + i * 0.0437f, -0.0050f, 0.0050f);
                }
                foreach (float z in new[] { 0.176f, 0.484f }) k.Tube(new Vector3(0f, -0.0290f, z - 0.004f), new Vector3(0f, -0.0290f, z + 0.004f), 0.0300f, 0.0300f, 8);
                // Light and pointer on the left with their cable
                k.Tint = black;
                Side(k, 0.0095f, 0.0022f, -0.0400f, (0.392f, -0.040f), (0.392f, -0.014f), (0.398f, -0.010f), (0.462f, -0.010f), (0.468f, -0.016f), (0.468f, -0.040f));
                k.Bevel(new Vector3(-0.0310f, -0.0270f, 0.430f), new Vector3(0.0120f, 0.0120f, 0.034f), 0.0016f);
                k.Tube(new Vector3(-0.0400f, -0.0250f, 0.466f), new Vector3(-0.0400f, -0.0250f, 0.482f), 0.0098f, 0.0112f, 18);
                k.Hose(0.0019f, 6, new Vector3(-0.0400f, -0.0160f, 0.393f), new Vector3(-0.0370f, -0.0100f, 0.374f), new Vector3(-0.0310f, -0.0060f, 0.340f), new Vector3(-0.0300f, -0.0070f, 0.290f), new Vector3(-0.0290f, -0.0040f, 0.240f), new Vector3(-0.0230f, 0.0040f, 0.215f), new Vector3(-0.0140f, 0.0100f, 0.205f));
                foreach (float z in new[] { 0.330f, 0.262f }) k.Bevel(new Vector3(-0.0298f, -0.0065f, z), new Vector3(0.0050f, 0.0075f, 0.0060f), 0.0010f);
            });
            Part("Rifle magazine", "GunBody", k =>
            {
                var rings = new List<(Vector3, float, float, float)>();
                for (int i = 0; i <= 22; i++)
                {
                    float t = i / 22f, rib = i > 6 && i < 21 && i % 3 == 0 ? 0.0013f : 0f;
                    rings.Add((new Vector3(0f, -0.088f - t * 0.158f, 0.107f + t * t * 0.040f), 0.0128f + rib, 0.0325f + rib, 0.86f));
                }
                Loft(k, rings.ToArray(), 28);
                Side(k, 0.0158f, 0.0025f, 0f, (0.108f, -0.236f), (0.182f, -0.248f), (0.180f, -0.262f), (0.106f, -0.249f));
            });
            Part("Rifle grip", "GunBody", k =>
            {
                k.Tint = plain;
                Side(k, 0.0150f, 0.0060f, 0f, (-0.066f, -0.0680f), (-0.014f, -0.0720f), (-0.018f, -0.0880f), (-0.030f, -0.1120f), (-0.046f, -0.1640f), (-0.084f, -0.1600f), (-0.076f, -0.1200f), (-0.064f, -0.0920f));
                k.Tint = new Color32(190, 190, 192, 255);
                foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 8; i++) k.Box(new Vector3(s * 0.0151f, -0.1000f - i * 0.0068f, -0.0480f - i * 0.0024f), new Vector3(0.0014f, 0.0032f, 0.0290f), Quaternion.Euler(4f, 0f, 0f));
                k.Tint = plain;
                // Stock with cheek rest, open middle and a rubber end
                Side(k, 0.0185f, 0.0055f, 0f, (-0.150f, -0.0080f), (-0.292f, -0.0020f), (-0.292f, -0.0500f), (-0.150f, -0.0500f));
                Side(k, 0.0125f, 0.0040f, 0f, (-0.160f, -0.0460f), (-0.292f, -0.0460f), (-0.292f, -0.1240f), (-0.268f, -0.1240f), (-0.205f, -0.0740f));
                k.Bevel(new Vector3(0f, -0.0560f, -0.178f), new Vector3(0.0290f, 0.0120f, 0.030f), 0.0025f);
                foreach (int s in new[] { -1, 1 }) Side(k, 0.0010f, 0.0006f, s * 0.0186f, (-0.166f, -0.0180f), (-0.276f, -0.0140f), (-0.276f, -0.0260f), (-0.166f, -0.0280f));
                k.Tint = hole;
                Side(k, 0.0190f, 0.0045f, 0f, (-0.290f, 0.0000f), (-0.308f, -0.0040f), (-0.310f, -0.0600f), (-0.306f, -0.1290f), (-0.290f, -0.1270f));
                k.Tint = black;
                // Window sight: a thin hood, open in the middle
                for (int i = 0; i < 32; i++)
                {
                    Vector3 p = Hoop(i), q = Hoop(i + 1), back = Vector3.forward * 0.040f, centre = new Vector3(0f, 0.056f, 0.095f);
                    Vector3 P = centre + (p - centre) * 1.11f, Q = centre + (q - centre) * 1.11f;
                    k.Quad(p, P, Q, q); k.Quad(q + back, Q + back, P + back, p + back);
                    k.Quad(P, P + back, Q + back, Q); k.Quad(q, q + back, p + back, p);
                }
                static Vector3 Hoop(int i)
                {
                    float a = -i * PI * 2f / 32f, x = Cos(a), y = Sin(a);
                    return new Vector3(Sign(x) * Pow(Abs(x), 0.5f) * 0.0205f, 0.056f + Sign(y) * Pow(Abs(y), 0.5f) * 0.0225f, 0.095f);
                }
            });
            Transform left = Blockout.Group("Left arm", weapon);
            if (!Hands.Build(scenery, weapon, left)) SimpleHands();
            void SimpleHands()
            {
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
            }
            var pose = weapon.gameObject.AddComponent<Game.Weapons.RifleView>();
            var data = new UnityEditor.SerializedObject(pose);
            data.FindProperty("portraitPosition").vector3Value = new Vector3(0.105f, -0.150f, 0.205f);
            data.FindProperty("portraitAngles").vector3Value = new Vector3(-2.5f, -5f, 2f);
            data.FindProperty("landscapePosition").vector3Value = new Vector3(0.140f, -0.128f, 0.255f);
            data.FindProperty("landscapeAngles").vector3Value = new Vector3(-1.5f, -6f, 2f);
            data.ApplyModifiedPropertiesWithoutUndo();
            pose.Apply(false);
            Shade(weapon);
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
                GameObject part = scenery.Place(name, () => { var k = new MeshKit { Wear = true }; build(k); return k; }, material, Vector3.zero, 0f, parent != null ? parent : weapon, false);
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
