using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Game.EditorTools
{
    /// <summary>Our own attack helicopter, cargo truck and forklift. Outlines are original, not copies of real products.</summary>
    public static class Vehicles
    {
        /// <summary>Two seats, stub wings, ring-guarded tail fan. The nose points along +Z.</summary>
        public static Transform AttackHelicopter(Scenery scenery, Transform parent, Vector3 at, float turn)
        {
            Transform craft = Blockout.Group("Attack helicopter", parent);
            Part("Attack body", "HeliBody", k =>
            {
                Gear.Loft(k, new[]
                {
                    (new Vector3(0f, 0.95f, 5.9f), 0.16f, 0.14f, 0.3f), (new Vector3(0f, 0.98f, 5.6f), 0.38f, 0.30f, 0.45f), (new Vector3(0f, 1.05f, 4.7f), 0.56f, 0.48f, 0.55f),
                    (new Vector3(0f, 1.18f, 3.4f), 0.66f, 0.66f, 0.6f), (new Vector3(0f, 1.36f, 1.8f), 0.74f, 0.86f, 0.6f), (new Vector3(0f, 1.55f, 0.2f), 0.78f, 1.02f, 0.6f),
                    (new Vector3(0f, 1.62f, -1.4f), 0.70f, 0.90f, 0.55f), (new Vector3(0f, 1.62f, -2.8f), 0.44f, 0.56f, 0.45f), (new Vector3(0f, 1.72f, -5.4f), 0.30f, 0.38f, 0.4f), (new Vector3(0f, 1.86f, -8.0f), 0.20f, 0.28f, 0.4f)
                }, 24);
                // Cockpit frame: two stepped bays
                Gear.Loft(k, new[] { (new Vector3(0f, 1.55f, 4.35f), 0.10f, 0.06f, 0.4f), (new Vector3(0f, 1.78f, 3.5f), 0.45f, 0.36f, 0.5f), (new Vector3(0f, 2.00f, 2.5f), 0.50f, 0.50f, 0.5f), (new Vector3(0f, 2.28f, 1.3f), 0.52f, 0.56f, 0.5f), (new Vector3(0f, 2.40f, 0.2f), 0.48f, 0.46f, 0.5f), (new Vector3(0f, 2.40f, -1.8f), 0.30f, 0.26f, 0.5f) }, 20);
                k.Bevel(new Vector3(0f, 2.78f, -0.2f), new Vector3(0.72f, 0.34f, 1.7f), 0.10f);
                foreach (int s in new[] { -1, 1 })
                {
                    Gear.Loft(k, new[] { (new Vector3(s * 0.95f, 2.28f, 0.95f), 0.30f, 0.30f, 0.25f), (new Vector3(s * 0.97f, 2.28f, 0.65f), 0.38f, 0.37f, 0.25f), (new Vector3(s * 0.97f, 2.28f, -0.9f), 0.37f, 0.36f, 0.25f), (new Vector3(s * 0.95f, 2.32f, -2.0f), 0.22f, 0.22f, 0.25f) }, 18);
                    k.Box(new Vector3(s * 1.55f, 1.52f, 0.1f), new Vector3(1.9f, 0.10f, 0.85f), Quaternion.Euler(3f, 0f, s * -5f)); // stub wing
                    k.Bevel(new Vector3(s * 0.80f, 0.98f, 2.0f), new Vector3(0.42f, 0.46f, 1.7f), 0.10f);
                    foreach (float x in new[] { 1.35f, 2.15f }) k.Bevel(new Vector3(s * x, 1.30f, 0.1f), new Vector3(0.12f, 0.34f, 0.7f), 0.03f);
                    k.Box(new Vector3(s * 0.75f, 1.95f, -7.4f), new Vector3(1.3f, 0.07f, 0.6f));
                    k.Beam(new Vector3(s * 0.62f, 0.75f, 2.1f), new Vector3(s * 1.12f, -0.12f, 2.35f), 0.12f);
                }
                k.Box(new Vector3(0f, 2.85f, -8.55f), new Vector3(0.16f, 2.0f, 0.95f), Quaternion.Euler(-24f, 0f, 0f));
                for (int i = 0; i < 28; i++) // ring round the tail fan
                {
                    Vector3 p = Ring(i), q = Ring(i + 1);
                    k.Beam(p, q, 0.13f);
                }
                static Vector3 Ring(int i) { float a = i * PI * 2f / 28f; return new Vector3(0.20f, 3.0f + Sin(a) * 0.92f, -8.62f + Cos(a) * 0.92f); }
            });
            Part("Attack dark parts", "DarkMetal", k =>
            {
                k.Tube(new Vector3(0f, 2.9f, -0.2f), new Vector3(0f, 3.52f, -0.2f), 0.13f, 0.10f, 12);
                k.Tube(new Vector3(0f, 3.36f, -0.2f), new Vector3(0f, 3.54f, -0.2f), 0.32f, 0.26f, 14);
                Gear.Ball(k, new Vector3(0f, 0.62f, 5.15f), 0.30f); // sensor ball under the nose
                k.Tube(new Vector3(0f, 0.62f, 5.35f), new Vector3(0f, 0.62f, 5.48f), 0.13f, 0.13f, 12);
                k.Bevel(new Vector3(0f, 0.50f, 3.5f), new Vector3(0.36f, 0.30f, 0.7f), 0.05f); // chin gun
                k.Tube(new Vector3(0f, 0.42f, 3.7f), new Vector3(0f, 0.38f, 5.0f), 0.045f, 0.035f, 10);
                foreach (int s in new[] { -1, 1 })
                {
                    Pod(k, new Vector3(s * 2.15f, 1.00f, 0.1f));
                    for (int i = 0; i < 4; i++)
                    {
                        var m = new Vector3(s * (1.35f + (i % 2 == 0 ? -0.13f : 0.13f)), 1.04f - (i / 2) * 0.25f, 0.1f);
                        k.Tube(m + Vector3.back * 0.75f, m + Vector3.forward * 0.65f, 0.085f, 0.085f, 10);
                        k.Tube(m + Vector3.forward * 0.65f, m + Vector3.forward * 0.86f, 0.085f, 0.02f, 10);
                    }
                    k.Tube(new Vector3(s * 0.97f, 2.28f, 0.94f), new Vector3(s * 0.97f, 2.28f, 1.02f), 0.21f, 0.10f, 16);
                    k.Tube(new Vector3(s * 1.05f, -0.15f, 2.35f), new Vector3(s * 1.27f, -0.15f, 2.35f), 0.34f, 0.34f, 18);
                }
                k.Beam(new Vector3(0f, 1.7f, -7.3f), new Vector3(0f, 0.75f, -7.7f), 0.09f);
                k.Tube(new Vector3(-0.08f, 0.70f, -7.7f), new Vector3(0.08f, 0.70f, -7.7f), 0.21f, 0.21f, 14);
            });
            Part("Attack glass", "HeliGlass", k =>
            {
                // Panes sit just outside the cockpit frame
                Gear.Loft(k, new[] { (new Vector3(0f, 1.64f, 4.10f), 0.17f, 0.12f, 0.4f), (new Vector3(0f, 1.82f, 3.48f), 0.455f, 0.37f, 0.5f), (new Vector3(0f, 1.98f, 2.72f), 0.50f, 0.49f, 0.5f) }, 20);
                Gear.Loft(k, new[] { (new Vector3(0f, 2.07f, 2.52f), 0.515f, 0.50f, 0.5f), (new Vector3(0f, 2.31f, 1.30f), 0.535f, 0.56f, 0.5f), (new Vector3(0f, 2.38f, 0.75f), 0.52f, 0.52f, 0.5f) }, 20);
            });
            Transform rotor = Blockout.Group("Attack rotor", craft), fan = Blockout.Group("Attack fan", craft);
            Part("Attack blades", "DarkMetal", k => { for (int i = 0; i < 5; i++) { Quaternion q = Quaternion.Euler(0f, i * 72f, 0f); for (int j = 0; j < 4; j++) k.Box(q * new Vector3(0f, 0.02f + j * j * 0.018f, 1.2f + j * 1.6f), new Vector3(0.40f, 0.05f, 1.65f), q * Quaternion.Euler(-1.1f * j, 0f, 0f)); } }, rotor);
            Part("Attack fan blades", "DarkMetal", k => { k.Tube(Vector3.left * 0.1f, Vector3.right * 0.1f, 0.14f, 0.14f, 12); for (int i = 0; i < 7; i++) { Quaternion q = Quaternion.Euler(i * 360f / 7f, 0f, 0f); k.Box(q * new Vector3(0f, 0.45f, 0f), new Vector3(0.03f, 0.78f, 0.15f), q * Quaternion.Euler(0f, 25f, 0f)); } }, fan);
            rotor.localPosition = new Vector3(0f, 3.48f, -0.2f);
            fan.localPosition = new Vector3(0.20f, 3.0f, -8.62f);
            craft.SetPositionAndRotation(at, Quaternion.Euler(5f, turn, 3f));
            foreach (Transform t in craft.GetComponentsInChildren<Transform>()) t.gameObject.isStatic = false;
            rotor.gameObject.AddComponent<Game.Art.Spin>().Set(Vector3.up, 1500f);
            fan.gameObject.AddComponent<Game.Art.Spin>().Set(Vector3.right, 2400f);
            craft.gameObject.AddComponent<Game.Art.Hover>();
            return craft;

            void Part(string name, string material, Action<MeshKit> build, Transform under = null)
            {
                GameObject part = scenery.Place(name, () => { var k = new MeshKit(); build(k); return k; }, material, Vector3.zero, 0f, under != null ? under : craft);
                part.transform.localPosition = Vector3.zero;
                part.transform.localRotation = Quaternion.identity;
            }
            static void Pod(MeshKit k, Vector3 c)
            {
                k.Tube(c + Vector3.back * 0.75f, c + Vector3.forward * 0.72f, 0.24f, 0.24f, 18);
                for (int i = 0; i < 7; i++)
                {
                    Vector3 o = i == 0 ? Vector3.zero : new Vector3(Cos(i * PI / 3f), Sin(i * PI / 3f), 0f) * 0.145f;
                    k.Tube(c + o + Vector3.forward * 0.70f, c + o + Vector3.forward * 0.76f, 0.058f, 0.045f, 8);
                }
            }
        }

        static void Wheel(MeshKit k, Vector3 centre, float radius, float width)
        {
            Vector3 h = Vector3.forward * width * 0.5f;
            k.Tube(centre - h * 0.8f, centre + h * 0.8f, radius, radius, 20);
            k.Tube(centre - h, centre + h, radius * 0.88f, radius * 0.88f, 20);
            k.Tube(centre - h * 1.06f, centre + h * 1.06f, radius * 0.42f, radius * 0.42f, 12);
            for (int i = 0; i < 20; i++) { Quaternion q = Quaternion.Euler(0f, 0f, i * 18f); k.Box(centre + q * Vector3.up * radius, new Vector3(radius * 0.13f, 0.035f, width * 0.86f), q); }
        }

        /// <summary>Six-wheel cargo truck with a canvas cover. The cab points along +X.</summary>
        public static void Truck(Scenery scenery, Vector3 at, float turn)
        {
            Put("Truck paint", "TruckPaint", k =>
            {
                k.Bevel(new Vector3(2.55f, 1.28f, 0f), new Vector3(1.9f, 0.95f, 2.3f), 0.07f);
                // Sloped cab top
                foreach (int z in new[] { -1, 1 }) { k.Beam(new Vector3(3.42f, 1.75f, z * 1.08f), new Vector3(3.08f, 2.58f, z * 1.02f), 0.12f); k.Beam(new Vector3(1.66f, 1.75f, z * 1.08f), new Vector3(1.66f, 2.58f, z * 1.02f), 0.14f); k.Beam(new Vector3(2.36f, 1.75f, z * 1.08f), new Vector3(2.36f, 2.58f, z * 1.02f), 0.09f); }
                k.Bevel(new Vector3(2.38f, 2.62f, 0f), new Vector3(1.62f, 0.14f, 2.2f), 0.05f);
                k.Box(new Vector3(1.62f, 2.15f, 0f), new Vector3(0.06f, 0.9f, 2.05f));
                k.Bevel(new Vector3(3.56f, 0.72f, 0f), new Vector3(0.22f, 0.34f, 2.42f), 0.05f);
                foreach (int z in new[] { -1, 1 }) k.Bevel(new Vector3(2.62f, 1.02f, z * 1.06f), new Vector3(1.28f, 0.14f, 0.36f), 0.04f);
                // Load bed with ribs
                k.Bevel(new Vector3(-1.12f, 1.16f, 0f), new Vector3(4.9f, 0.14f, 2.4f), 0.03f);
                foreach (int z in new[] { -1, 1 }) { k.Box(new Vector3(-1.12f, 1.52f, z * 1.17f), new Vector3(4.9f, 0.58f, 0.05f)); for (int i = 0; i < 8; i++) k.Box(new Vector3(-3.4f + i * 0.65f, 1.52f, z * 1.21f), new Vector3(0.07f, 0.6f, 0.06f)); }
                k.Box(new Vector3(-3.55f, 1.52f, 0f), new Vector3(0.05f, 0.58f, 2.36f));
            });
            Put("Truck cover", "Canvas", k =>
            {
                const int along = 28, around = 14;
                var p = new Vector3[along + 1, around + 1];
                for (int i = 0; i <= along; i++)
                    for (int j = 0; j <= around; j++)
                    {
                        float t = i / (float)along, a = PI * j / around, hoop = Abs(Sin(t * PI * 5f));
                        float x = Cos(a), y = Max(0f, Sin(a)), sag = (1f - hoop) * 0f + (1f - Pow(1f - hoop, 2f)) * 0.045f;
                        p[i, j] = new Vector3(-3.56f + t * 4.88f, 1.72f + Pow(y, 0.55f) * (1.18f - sag), Sign(x) * Pow(Abs(x), 0.35f) * (1.20f - sag));
                    }
                for (int i = 0; i < along; i++) for (int j = 0; j < around; j++) k.Quad(p[i, j], p[i + 1, j], p[i + 1, j + 1], p[i, j + 1]);
                foreach (int end in new[] { 0, along }) for (int j = 0; j < around; j++) { var c = new Vector3(p[end, 0].x, 1.72f, 0f); if (end == 0) k.Triangle(c, p[end, j], p[end, j + 1]); else k.Triangle(c, p[end, j + 1], p[end, j]); }
            });
            Put("Truck dark parts", "DarkMetal", k =>
            {
                k.Box(new Vector3(0f, 0.86f, 0f), new Vector3(6.7f, 0.22f, 0.9f));
                foreach (int z in new[] { -1, 1 }) foreach (float x in new[] { 2.62f, -1.35f, -2.55f }) Wheel(k, new Vector3(x, 0.52f, z * 1.02f), 0.52f, 0.34f);
                for (int i = 0; i < 6; i++) k.Box(new Vector3(3.52f, 1.05f + i * 0.09f, 0f), new Vector3(0.05f, 0.04f, 1.3f));
                foreach (int z in new[] { -1, 1 }) { k.Beam(new Vector3(3.2f, 1.9f, z * 1.12f), new Vector3(3.35f, 2.05f, z * 1.42f), 0.04f); k.Bevel(new Vector3(3.35f, 2.05f, z * 1.42f), new Vector3(0.06f, 0.36f, 0.2f), 0.015f); k.Bevel(new Vector3(0.95f, 0.75f, z * 1.0f), new Vector3(0.8f, 0.42f, 0.36f), 0.05f); }
            });
            Put("Truck glass", "HeliGlass", k =>
            {
                k.Box(new Vector3(3.24f, 2.16f, 0f), new Vector3(0.03f, 0.86f, 2.0f), Quaternion.Euler(0f, 0f, 22f));
                foreach (int z in new[] { -1, 1 }) k.Box(new Vector3(2.38f, 2.16f, z * 1.03f), new Vector3(1.42f, 0.78f, 0.03f));
            });
            Put("Truck lamps", "LampWarm", k => { foreach (int z in new[] { -1, 1 }) k.Tube(new Vector3(3.5f, 1.12f, z * 0.92f), new Vector3(3.55f, 1.12f, z * 0.92f), 0.11f, 0.10f, 12); });
            foreach (int z in new[] { -1, 1 }) scenery.Halo(at + Quaternion.Euler(0f, turn, 0f) * new Vector3(3.7f, 1.12f, z * 0.92f), 1.3f, "HaloWarm");
            scenery.Solid(at + Vector3.up * 1.45f, new Vector3(7.2f, 2.9f, 2.5f), turn);

            void Put(string name, string material, Action<MeshKit> build) => scenery.Place(name, () => { var k = new MeshKit(); build(k); return k; }, material, at, turn);
        }

        /// <summary>Warehouse forklift. The forks point along +X.</summary>
        public static void Forklift(Scenery scenery, Vector3 at, float turn)
        {
            Put("Forklift paint", "ForkliftPaint", k =>
            {
                Gear.Loft(k, new[] { (new Vector3(-1.28f, 0.82f, 0f), 0.42f, 0.34f, 0.6f), (new Vector3(-1.12f, 0.84f, 0f), 0.58f, 0.46f, 0.7f), (new Vector3(-0.45f, 0.84f, 0f), 0.58f, 0.46f, 0.8f), (new Vector3(-0.30f, 0.80f, 0f), 0.54f, 0.42f, 0.8f) }, 20);
                k.Bevel(new Vector3(0.15f, 0.48f, 0f), new Vector3(1.3f, 0.34f, 1.12f), 0.05f);
                k.Bevel(new Vector3(0.62f, 0.88f, 0f), new Vector3(0.24f, 0.72f, 0.98f), 0.06f);
                foreach (int z in new[] { -1, 1 }) k.Bevel(new Vector3(0.62f, 0.76f, z * 0.52f), new Vector3(0.72f, 0.10f, 0.26f), 0.03f);
            });
            Put("Forklift dark parts", "DarkMetal", k =>
            {
                foreach (int z in new[] { -1, 1 })
                {
                    Wheel(k, new Vector3(0.62f, 0.36f, z * 0.50f), 0.36f, 0.26f); Wheel(k, new Vector3(-0.85f, 0.28f, z * 0.46f), 0.28f, 0.20f);
                    k.Beam(new Vector3(0.62f, 1.15f, z * 0.48f), new Vector3(0.30f, 2.12f, z * 0.46f), 0.07f); k.Beam(new Vector3(-0.80f, 1.2f, z * 0.48f), new Vector3(-0.66f, 2.12f, z * 0.46f), 0.07f);
                    k.Beam(new Vector3(0.98f, 0.12f, z * 0.32f), new Vector3(0.98f, 2.25f, z * 0.32f), 0.11f);
                    k.Box(new Vector3(1.62f, 0.10f, z * 0.24f), new Vector3(1.15f, 0.045f, 0.12f)); k.Box(new Vector3(1.07f, 0.36f, z * 0.24f), new Vector3(0.06f, 0.55f, 0.12f));
                }
                foreach (float y in new[] { 0.35f, 1.2f, 2.2f }) k.Box(new Vector3(0.98f, y, 0f), new Vector3(0.08f, 0.10f, 0.64f));
                for (int i = 0; i < 7; i++) k.Box(new Vector3(-0.62f + i * 0.15f, 2.13f, 0f), new Vector3(0.045f, 0.05f, 0.96f));
                k.Tube(new Vector3(0.93f, 0.2f, 0f), new Vector3(0.93f, 1.9f, 0f), 0.05f, 0.05f, 10);
                k.Bevel(new Vector3(-0.32f, 1.36f, 0f), new Vector3(0.50f, 0.13f, 0.50f), 0.04f); k.Bevel(new Vector3(-0.58f, 1.68f, 0f), new Vector3(0.11f, 0.58f, 0.48f), 0.04f);
                k.Beam(new Vector3(0.55f, 1.2f, 0f), new Vector3(0.24f, 1.52f, 0f), 0.04f); k.Tube(new Vector3(0.24f, 1.50f, 0f), new Vector3(0.21f, 1.53f, 0f), 0.17f, 0.17f, 14);
            });
            scenery.Solid(at + Vector3.up * 1.1f, new Vector3(2.6f, 2.2f, 1.25f), turn);

            void Put(string name, string material, Action<MeshKit> build) => scenery.Place(name, () => { var k = new MeshKit(); build(k); return k; }, material, at, turn);
        }
    }
}
