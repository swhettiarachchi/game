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
            foreach (string part in new[] { "body", "magazine" })
            {
                var item = new GameObject("Rifle " + part, typeof(MeshFilter), typeof(MeshRenderer));
                item.transform.SetParent(weapon, false);
                item.GetComponent<MeshFilter>().sharedMesh = RifleModel.Part(part);
                item.GetComponent<MeshRenderer>().sharedMaterial = RifleModel.Material;
                item.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            Transform left = Blockout.Group("Left arm", weapon);
            if (!Hands.Build(scenery, weapon, left)) Debug.LogWarning("[Soldiers] the licensed soldier is missing, so the player has no hands");
            var pose = weapon.gameObject.AddComponent<Game.Weapons.RifleView>();
            var data = new UnityEditor.SerializedObject(pose);
            data.FindProperty("sightPoint").vector3Value = new Vector3(0f, 0.037f, 0.052f);
            data.FindProperty("portraitPosition").vector3Value = new Vector3(0.090f, -0.150f, 0.360f);
            data.FindProperty("portraitAngles").vector3Value = new Vector3(-2.5f, -5f, 2f);
            data.FindProperty("landscapePosition").vector3Value = new Vector3(0.110f, -0.135f, 0.340f);
            data.FindProperty("landscapeAngles").vector3Value = new Vector3(-1.5f, -5f, 2f);
            data.ApplyModifiedPropertiesWithoutUndo();
            pose.Apply(false);
            return weapon;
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
