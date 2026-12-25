using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Game.EditorTools
{
    /// <summary>Everything that breaks up the straight lines of the training room: caps, posts, pipes, cables, barrels, sandbags, numbers, tower and trees behind the walls.</summary>
    public static class RoomDressing
    {
        /// <summary>A box with enough points for baked shade. Real size, so textures keep their scale.</summary>
        public static MeshKit Fine(Vector3 size, float step = 0.6f)
        {
            var k = new MeshKit();
            for (int axis = 0; axis < 3; axis++)
                foreach (int s in new[] { -1, 1 })
                {
                    int u = (axis + 1) % 3, v = (axis + 2) % 3, nu = Cells(size[u]), nv = Cells(size[v]);
                    Vector3 normal = Vector3.zero; normal[axis] = s;
                    int first = -1;
                    for (int j = 0; j <= nv; j++)
                        for (int i = 0; i <= nu; i++)
                        {
                            Vector3 p = Vector3.zero;
                            p[axis] = s * size[axis] * 0.5f; p[u] = (Along(i, nu) - 0.5f) * size[u]; p[v] = (Along(j, nv) - 0.5f) * size[v];
                            int index = k.Point(p, normal);
                            if (first < 0) first = index;
                        }
                    for (int j = 0; j < nv; j++)
                        for (int i = 0; i < nu; i++)
                        {
                            int a = first + j * (nu + 1) + i, b = a + 1, c = a + nu + 2, d = a + nu + 1;
                            if (s > 0) { k.Index(a, b, c); k.Index(a, c, d); } else { k.Index(a, c, b); k.Index(a, d, c); }
                        }
                }
            return k;
            int Cells(float length) => length < 0.7f ? 1 : Max(2, RoundToInt(length / step));
            // Closer together near both ends, where walls meet
            static float Along(int i, int n) { float t = i / (float)n; return n < 6 ? t : Lerp(t, t * t * (3f - 2f * t), 0.35f); }
        }

        public static void Build(Blockout kit, Scenery scenery, Transform world, float south, float north, float half, float high, float line, float screen, float divider)
        {
            const string hidden = null;
            // Caps on the walls
            Cap(new Vector3(-half, high, (line + north) * 0.5f), north - line, 0f);
            Cap(new Vector3(half, high, (line + north) * 0.5f), north - line, 0f);
            Cap(new Vector3(0f, high, north), half * 2f, 90f);
            Cap(new Vector3(divider, 3f, (screen + north) * 0.5f), north - screen, 0f);
            Cap(new Vector3((divider + half) * 0.5f, 3f, screen), half - divider, 90f);
            // Posts, with a sloping foot
            for (float z = line + 2.2f; z < north - 1f; z += 5.2f) { Post(-half + 0.15f, z, high, 90f); Post(half - 0.15f, z, high, -90f); }
            for (float z = screen + 5f; z < north - 1f; z += 5.2f) { Post(divider - 0.15f, z, 3f, -90f); Post(divider + 0.15f, z, 3f, 90f); }
            for (float x = -8f; x < 7f; x += 4f) Post(x, north - 0.15f, high, 180f);
            foreach (float x in new[] { -0.6f, 3.4f, 7.2f }) Post(x, screen - 0.15f, 3f, 180f);

            // Edge of the roof over the firing stand: steel beam, brackets, gutter
            scenery.Place("Roof beam", () =>
            {
                var k = new MeshKit();
                k.Bevel(new Vector3(0f, high - 0.16f, line - 0.1f), new Vector3(half * 2f, 0.05f, 0.24f), 0.01f);
                k.Bevel(new Vector3(0f, high - 0.42f, line - 0.1f), new Vector3(half * 2f, 0.05f, 0.24f), 0.01f);
                k.Bevel(new Vector3(0f, high - 0.29f, line - 0.1f), new Vector3(half * 2f, 0.24f, 0.05f), 0.01f);
                for (float x = -half + 0.9f; x < half; x += 1.45f) k.Bevel(new Vector3(x, high - 0.29f, line - 0.1f), new Vector3(0.03f, 0.22f, 0.2f), 0.005f);
                for (float x = -9f; x < half; x += 6f) k.Bevel(new Vector3(x, high - 0.12f, (south + line) * 0.5f), new Vector3(0.18f, 0.24f, line - south - 0.4f), 0.02f);
                foreach (float x in new[] { -half + 0.3f, half - 0.3f }) k.Bevel(new Vector3(x, high * 0.5f, line - 0.1f), new Vector3(0.22f, high, 0.22f), 0.02f);
                return k;
            }, "DarkMetal", Vector3.zero);

            // Pipes and a cable tray along the left wall, a switch box with cables on the screen wall
            scenery.Place("Wall pipes", () =>
            {
                var k = new MeshKit();
                foreach (var (y, r) in new[] { (2.55f, 0.055f), (2.72f, 0.038f) }) k.Tube(new Vector3(-half + 0.36f, y, line), new Vector3(-half + 0.36f, y, north - 0.4f), r, r, 10);
                for (float z = line + 1f; z < north - 1f; z += 2.6f) k.Bevel(new Vector3(-half + 0.28f, 2.63f, z), new Vector3(0.24f, 0.40f, 0.05f), 0.01f);
                for (float z = line + 7f; z < north; z += 13f) { k.Tube(new Vector3(-half + 0.36f, 0f, z), new Vector3(-half + 0.36f, 2.55f, z), 0.05f, 0.05f, 10); k.Tube(new Vector3(-half + 0.36f, 1.1f, z - 0.03f), new Vector3(-half + 0.36f, 1.1f, z + 0.03f), 0.13f, 0.13f, 14); }
                return k;
            }, "PipeSteel", Vector3.zero);
            scenery.Place("Switch box", () =>
            {
                var k = new MeshKit();
                k.Bevel(new Vector3(1.4f, 1.45f, screen - 0.26f), new Vector3(0.62f, 0.82f, 0.22f), 0.02f);
                k.Bevel(new Vector3(1.4f, 1.45f, screen - 0.385f), new Vector3(0.54f, 0.74f, 0.03f), 0.01f);
                k.Bevel(new Vector3(1.60f, 1.45f, screen - 0.41f), new Vector3(0.03f, 0.14f, 0.04f), 0.008f);
                foreach (float x in new[] { 1.25f, 1.4f, 1.55f }) k.Hose(0.018f, 6, new Vector3(x, 1.04f, screen - 0.2f), new Vector3(x, 0.6f, screen - 0.18f), new Vector3(x, 0f, screen - 0.18f));
                k.Hose(0.022f, 6, new Vector3(1.4f, 1.86f, screen - 0.2f), new Vector3(1.4f, 2.5f, screen - 0.2f), new Vector3(1.4f, 3.05f, screen - 0.18f));
                return k;
            }, "ContainerOlive", Vector3.zero);
            // Hanging cables between the walls
            scenery.Place("Hanging cables", () =>
            {
                var k = new MeshKit();
                Hang(new Vector3(-half, 4.8f, 222f), new Vector3(divider, 3.1f, 224f), 0.5f);
                Hang(new Vector3(divider, 3.1f, 224f), new Vector3(half, 4.8f, 221f), 0.9f);
                Hang(new Vector3(-half, 4.8f, 222.5f), new Vector3(divider, 3.1f, 224f), 0.8f);
                Hang(new Vector3(1.4f, 3.05f, screen), new Vector3(half, 4.7f, 209f), 0.35f);
                return k;
                void Hang(Vector3 a, Vector3 b, float sag) => k.Hose(0.016f, 5, Enumerable.Range(0, 13).Select(i => Vector3.Lerp(a, b, i / 12f) + Vector3.down * sag * 4f * (i / 12f) * (1f - i / 12f)).ToArray());
            }, "CableBlack", Vector3.zero);

            // Behind the targets: a wall of sandbags that catches the bullets
            for (int row = 0; row < 7; row++)
                for (int i = 0; i < 9 - row % 2; i++)
                    scenery.Place($"Sandbag {(row * 3 + i) % 4}", Bag((row * 3 + i) % 4), "Sandbag", new Vector3(divider - 0.75f - (row % 2) * 0.42f - i * 0.84f, row * 0.19f, north - 0.85f + row * 0.05f), (row * 7 + i * 5) % 9 - 4f);
            kit.Box(world, "Sandbags", new Vector3((divider - half) * 0.5f, 0.68f, north - 0.8f), new Vector3(half + divider - 0.4f, 1.36f, 0.5f), hidden);
            // A low heap in the training yard corner
            for (int row = 0; row < 3; row++)
                for (int i = 0; i < 3; i++)
                    scenery.Place($"Sandbag {(row + i) % 4}", null, "Sandbag", new Vector3(half - 0.8f - (row % 2) * 0.3f - i * 0.84f, row * 0.19f, screen + 0.62f), (row * 5 + i * 7) % 9 - 4f);

            // Barrels in the corners
            foreach (var (x, z, paint) in new[] { (11.35f, 244.9f, "ContainerRed"), (10.65f, 245.2f, "ContainerBlue"), (11.4f, 244.15f, "DarkMetal"), (-3.3f, 245.2f, "ContainerBlue"), (-11.2f, 209.4f, "ContainerRed"), (-11.25f, 210.15f, "ContainerBlue"), (-3.35f, 214.1f, "ContainerOlive"), (6.9f, 212.35f, "ContainerRed"), (6.2f, 212.45f, "DarkMetal") })
            {
                scenery.Place("Barrel", Barrel, paint, new Vector3(x, 0f, z), x * 77f + z * 31f);
                kit.Shape(PrimitiveType.Cylinder, world, "Barrel", new Vector3(x, 0.44f, z), new Vector3(0.6f, 0.44f, 0.6f), hidden);
            }
            // Ammunition cases on a bench in the firing stand
            scenery.Place("Bench", () =>
            {
                var k = new MeshKit();
                k.Bevel(new Vector3(0f, 0.86f, 0f), new Vector3(2.6f, 0.06f, 0.62f), 0.01f);
                foreach (float x in new[] { -1.15f, 1.15f }) foreach (float z in new[] { -0.24f, 0.24f }) k.Beam(new Vector3(x, 0f, z), new Vector3(x, 0.84f, z), 0.06f);
                k.Beam(new Vector3(-1.15f, 0.25f, 0f), new Vector3(1.15f, 0.25f, 0f), 0.05f);
                return k;
            }, "Wood", new Vector3(4.6f, 0f, line - 0.55f));
            scenery.Place("Small case", () => Props.Crate(0.52f, 0.26f, 0.30f), "Crate", new Vector3(4.0f, 0.89f, line - 0.55f), 8f);
            scenery.Place("Small case", null, "Crate", new Vector3(5.1f, 0.89f, line - 0.5f), -14f);
            kit.Box(world, "Bench", new Vector3(4.6f, 0.45f, line - 0.55f), new Vector3(2.6f, 0.9f, 0.62f), hidden);

            // Distances on the left wall: painted plates
            for (int tens = 1; tens <= 3; tens++)
            {
                int number = tens;
                var at = new Vector3(-half + 0.95f, 3.55f, line + tens * 10f + 0.6f);
                scenery.Place("Number plate", () => { var k = new MeshKit(); k.Bevel(Vector3.zero, new Vector3(0.05f, 0.90f, 1.30f), 0.01f); return k; }, "SignWhite", at, 90f);
                scenery.Place($"Number {tens}0", () => { var k = new MeshKit(); Digit(k, number, -0.31f); Digit(k, 0, 0.31f); return k; }, "SignRed", at + Vector3.back * 0.028f, 90f, null, false);
            }

            // Behind the walls: tower, mast, trees
            scenery.Watchtower(new Vector3(17.5f, 0f, 251f));
            scenery.Place("Room mast", () => Props.Mast(17f, 0.6f, 0.28f), "DarkMetal", new Vector3(-17f, 0f, 256f));
            var random = new System.Random(7);
            for (int i = 0; i < 26; i++)
            {
                float t = i / 25f, a = Lerp(-78f, 78f, t) * Deg2Rad, far = 23f + (float)random.NextDouble() * 13f;
                var at = new Vector3(Sin(a) * far * 1.15f, -1f, 226f + Cos(a) * (far + 6f));
                if (Abs(at.x - 17.5f) < 4f && Abs(at.z - 251f) < 5f) continue;
                int shape = i % 3;
                scenery.Place($"Pine {shape}", () => Props.Pine(9f, shape + 3, 9, 10), "Pine", at, i * 47f, null, true, 0.95f + (float)random.NextDouble() * 0.75f);
            }

            void Cap(Vector3 at, float length, float turn) =>
                scenery.Place($"Wall cap {length:0.0}", () => { var k = new MeshKit(); k.Bevel(new Vector3(0f, 0.05f, 0f), new Vector3(0.46f, 0.12f, length), 0.03f); return k; }, "WallConcrete", at, turn);
            void Post(float x, float z, float height, float turn) =>
                scenery.Place($"Wall post {height}", () =>
                {
                    var k = new MeshKit();
                    k.Bevel(new Vector3(0f, height * 0.5f, 0f), new Vector3(0.42f, height, 0.24f), 0.03f);
                    k.Bevel(new Vector3(0f, 0.18f, 0f), new Vector3(0.54f, 0.36f, 0.34f), 0.05f);
                    return k;
                }, "WallConcrete", new Vector3(x, 0f, z), turn);
        }

        static System.Func<MeshKit> Bag(int seed) => () =>
        {
            var k = new MeshKit();
            var rings = new List<(Vector3, float, float, float)>();
            for (int i = 0; i <= 8; i++)
            {
                float t = i / 8f, fat = Pow(Max(0f, 1f - Pow(Abs(t * 2f - 1f), 3.2f)), 0.5f);
                rings.Add((new Vector3((t - 0.5f) * 0.84f, 0.10f, 0f), 0.03f + 0.19f * fat, 0.02f + 0.095f * fat, 0.4f));
            }
            Gear.Loft(k, rings.ToArray(), 12, 0.10f, seed + 3);
            return k;
        };

        static MeshKit Barrel()
        {
            var k = new MeshKit();
            (float y, float r)[] line = { (0f, 0.292f), (0.02f, 0.30f), (0.045f, 0.29f), (0.28f, 0.287f), (0.295f, 0.300f), (0.31f, 0.287f), (0.57f, 0.287f), (0.585f, 0.300f), (0.60f, 0.287f), (0.83f, 0.29f), (0.855f, 0.30f), (0.88f, 0.296f), (0.88f, 0.275f), (0.865f, 0.272f), (0.865f, 0.001f) };
            for (int i = 0; i < line.Length - 1; i++) k.Tube(new Vector3(0f, line[i].y, 0f), new Vector3(0f, line[i + 1].y + (line[i].y == line[i + 1].y ? 0.0005f : 0f), 0f), line[i].r, line[i + 1].r, 18, false);
            k.Tube(new Vector3(0.17f, 0.86f, 0f), new Vector3(0.17f, 0.89f, 0f), 0.035f, 0.035f, 10);
            return k;
        }

        /// <summary>A stencil number on a plate that faces +x. The middle of the number is at z.</summary>
        static void Digit(MeshKit k, int digit, float z)
        {
            const float w = 0.17f, h = 0.29f, t = 0.085f;
            // Bars: top, middle, bottom, upper left, upper right, lower left, lower right
            string on = new[] { "1011111", "0000101", "1110110", "1110101" }[digit];
            Bar(0, 0f, h, true); Bar(1, 0f, 0f, true); Bar(2, 0f, -h, true);
            Bar(3, -w, h * 0.5f, false); Bar(4, w, h * 0.5f, false); Bar(5, -w, -h * 0.5f, false); Bar(6, w, -h * 0.5f, false);
            void Bar(int n, float across, float up, bool flat)
            {
                // The plate is turned to the shooter, so his right is +z
                if (on[n] == '1') k.Box(new Vector3(0f, up, z + across), flat ? new Vector3(0.004f, t, w * 2f - t * 0.5f) : new Vector3(0.004f, h - t * 0.7f, t));
            }
        }

        /// <summary>A steel shooting target seen from the front: shoulders and a neck, about 1 m high.</summary>
        public static MeshKit SteelBody()
        {
            var k = new MeshKit();
            k.Plate(new[] { new Vector2(-0.18f, -0.5f), new Vector2(0.18f, -0.5f), new Vector2(0.24f, -0.42f), new Vector2(0.24f, 0.30f), new Vector2(0.17f, 0.43f), new Vector2(0.07f, 0.50f), new Vector2(-0.07f, 0.50f), new Vector2(-0.17f, 0.43f), new Vector2(-0.24f, 0.30f), new Vector2(-0.24f, -0.42f) }, 0.012f, 0.004f, Vector3.zero, Vector3.right, Vector3.up);
            foreach (float y in new[] { -0.3f, 0.2f }) k.Tube(new Vector3(0f, y, -0.017f), new Vector3(0f, y, 0.017f), 0.022f, 0.022f, 8);
            return k;
        }
        public static MeshKit SteelHead()
        {
            var k = new MeshKit();
            k.Plate(Enumerable.Range(0, 14).Select(i => new Vector2(Cos(i * PI / 7f) * 0.115f, Sin(i * PI / 7f) * 0.140f)).ToArray(), 0.012f, 0.004f, Vector3.zero, Vector3.right, Vector3.up);
            return k;
        }
    }
}
