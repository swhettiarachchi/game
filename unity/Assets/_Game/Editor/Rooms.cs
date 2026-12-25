using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Game.EditorTools
{
    /// <summary>Scanned furniture for the rooms of the command building. A thing that would block a doorway or an enemy's place stops the build.</summary>
    public static class Rooms
    {
        static readonly Vector3[] Kept =
        {
            new Vector3(-10f, 0f, 95f), new Vector3(4f, 0f, 95f), new Vector3(10f, 0f, 94f), new Vector3(0f, 0f, 108f), new Vector3(-8f, 0f, 103f), new Vector3(-6f, 0f, 115f), new Vector3(8f, 0f, 104f),
            new Vector3(4f, 4f, 96f), new Vector3(-6f, 4f, 97f), new Vector3(3f, 4f, 106f), new Vector3(-6f, 4f, 113f), new Vector3(13f, 4f, 105f), new Vector3(-6f, 0f, 91f)
        };

        public static void Furnish(Scenery scenery)
        {
            // Server room: shelves along the west wall and one row in the middle
            for (int i = 0; i < 8; i++) Shelf(new Vector3(-17.4f, 0f, 98.6f + i * 2.3f), 90f, i);
            for (int i = 0; i < 4; i++) Shelf(new Vector3(-12.2f, 0f, 106.6f + i * 1.25f), 90f, i + 5);
            Cabinet(new Vector3(-2.05f, 0f, 109.5f), 90f);
            Cabinet(new Vector3(-9f, 0f, 119.35f), 0f); Cabinet(new Vector3(-9.8f, 0f, 119.35f), 0f);
            Boxes(new Vector3(-16.9f, 0f, 118.9f));
            Boxes(new Vector3(-3f, 0f, 98.2f));

            // Office
            foreach (float x in new[] { 4.6f, 8.4f, 12.2f, 16f }) Desk(new Vector3(x, 0f, 108.6f), 0f);
            foreach (float x in new[] { 13.2f, 16.4f }) Desk(new Vector3(x, 0f, 98.4f), 180f);
            Shelf(new Vector3(17.35f, 0f, 104.6f), 90f, 2); Shelf(new Vector3(17.35f, 0f, 106f), 90f, 7);
            Put("modern_wooden_cabinet", 40, new Vector3(5.2f, 0f, 97.35f), 180f, 1.9f);

            // Hall
            Put("sofa_02", 40, new Vector3(1.4f, 0f, 90.95f), 0f, 1.8f);
            Put("sofa_02", 40, new Vector3(15.6f, 0f, 96.35f), 180f, 1.8f);
            Boxes(new Vector3(-16.9f, 0f, 96.2f)); Boxes(new Vector3(-15.6f, 0f, 91.2f));
            Cabinet(new Vector3(5.4f, 0f, 96.55f), 0f);

            // Control room: two rows of work places that look at the wall screen side
            for (int i = 0; i < 6; i++) Desk(new Vector3(-16.7f, 4f, 92.6f + i * 3.1f), -90f);
            for (int i = 0; i < 3; i++) Desk(new Vector3(-11.4f, 4f, 101.2f + i * 2.4f), -90f);
            for (int i = 0; i < 4; i++) Shelf(new Vector3(7.55f, 4f, 107.6f + i * 1.3f), 90f, i);
            Boxes(new Vector3(-1f, 4f, 90.9f));
            Cabinet(new Vector3(-14f, 4f, 119.35f), 0f); Cabinet(new Vector3(-13.2f, 4f, 119.35f), 0f);

            // Two small rooms
            Desk(new Vector3(15.6f, 4f, 98.6f), 0f); Shelf(new Vector3(17.35f, 4f, 93f), 90f, 1); Shelf(new Vector3(17.35f, 4f, 94.4f), 90f, 4);
            Shelf(new Vector3(17.35f, 4f, 102f), 90f, 3); Put("sofa_02", 40, new Vector3(17f, 4f, 107.2f), -90f, 1.8f);
            Boxes(new Vector3(9f, 4f, 109.3f));

            // The middle of the big rooms
            for (int i = 0; i < 3; i++) Shelf(new Vector3(-7.4f, 0f, 107.4f + i * 1.3f), 90f, i + 3);
            Put("wooden_military_crate", 26, new Vector3(-4.2f, 0f, 118.6f), 4f, 1.5f); Put("wooden_military_crate", 26, new Vector3(-13.6f, 0f, 98.3f), -3f, 1.5f);
            Put("portable_generator", 22, new Vector3(-3.4f, 0f, 107.2f), 78f, 1.0f);
            Table(new Vector3(5.6f, 0f, 104.4f), 0f); Table(new Vector3(12.6f, 0f, 104.2f), 90f);
            Table(new Vector3(-1.4f, 4f, 100.6f), 0f); Table(new Vector3(-3.6f, 4f, 107.8f), 90f); Table(new Vector3(11.6f, 4f, 103f), 0f);
            for (int i = 0; i < 3; i++) Desk(new Vector3(4.6f, 4f, 92.4f + i * 0f + i * 5.6f), 90f);
            // Hall and the small upper rooms, along the walls
            foreach (float x in new[] { -4.2f, -2.8f }) Shelf(new Vector3(x, 0f, 96.6f), 0f, (int)(x * -2f)); Shelf(new Vector3(-13.6f, 0f, 96.6f), 0f, 5);
            foreach (float x in new[] { -13.4f, -11.6f, -1.6f }) Put("wooden_military_crate", 26, new Vector3(x, 0f, 90.85f), x * 3f % 5f, 1.5f);
            Put("old_military_crate", 26, new Vector3(7.4f, 0f, 90.8f), 2f, 1.4f); Boxes(new Vector3(9.4f, 0f, 90.9f)); Table(new Vector3(-15.6f, 0f, 93.8f), 90f);
            Desk(new Vector3(15f, 4f, 109.2f), 0f); Shelf(new Vector3(17.35f, 4f, 103.4f), 90f, 5); Cabinet(new Vector3(13.4f, 4f, 109.6f), 0f);
            Finish(scenery);

            foreach (var (_, alongZ, line, centre, width, floor) in MapBuilder.Doors) DoorFrame(scenery, alongZ, line, centre, width, floor);

            void Desk(Vector3 at, float turn)
            {
                Quaternion q = Quaternion.Euler(0f, turn, 0f);
                GameObject desk = Put("metal_office_desk", 60, at, turn + 180f, 1.6f);
                float top = desk.GetComponent<MeshRenderer>().bounds.max.y;
                Put("classic_laptop", 22, new Vector3(at.x, top, at.z) + q * new Vector3(0.15f, 0f, 0f), turn + 180f, 0.42f, false);
                Put("SchoolChair_01", 26, at + q * new Vector3(0.1f, 0f, -0.72f), turn - 98f, 0.88f, false);
            }
            void Shelf(Vector3 at, float turn, int seed)
            {
                Put("steel_frame_shelves_01", 160, at, turn, 1.9f);
                Quaternion q = Quaternion.Euler(0f, turn, 0f);
                for (int n = 0; n < 1 + seed % 3; n++) Put("cardboard_box_01", 7, at + q * new Vector3((seed + n) % 2 == 0 ? 0.2f : -0.2f, new[] { 0.055f, 0.52f, 0.29f }[n] * 1.9f, 0f), turn + (seed * 7 + n * 5) % 9, 0.42f, false);
            }
            void Table(Vector3 at, float turn)
            {
                Quaternion q = Quaternion.Euler(0f, turn, 0f);
                Put("wooden_table_02", 50, at, turn, 1.5f);
                Put("SchoolChair_01", 26, at + q * new Vector3(0.2f, 0f, -0.72f), turn - 95f, 0.88f, false); Put("SchoolChair_01", 26, at + q * new Vector3(-0.3f, 0f, 0.78f), turn + 80f, 0.88f, false);
            }
            void Cabinet(Vector3 at, float turn) => Put("utility_box_01", 40, at, turn, 1.5f);
            void Boxes(Vector3 at)
            {
                Put("cardboard_box_01", 10, at, 8f, 0.6f); Put("cardboard_box_01", 10, at + new Vector3(0.66f, 0f, 0.08f), -17f, 0.52f, false);
            }
            GameObject Put(string name, int cells, Vector3 at, float turn, float longest, bool solid = true)
            {
                GameObject item = scenery.Thing(name, cells, at, turn, longest);
                if (!solid) return item;
                Bounds b = item.GetComponent<MeshRenderer>().bounds;
                foreach (Vector3 p in Kept) if (Abs(p.y - at.y) < 1f && b.SqrDistance(p + Vector3.up * 0.2f) < 0.36f) throw new System.InvalidOperationException($"{name} at {at} stands on an enemy's place {p}");
                foreach (var (wall, alongZ, line, centre, width, floor) in MapBuilder.Doors)
                    if (Abs(floor - at.y) < 1f && b.SqrDistance(new Vector3(alongZ ? line : centre, floor + 0.2f, alongZ ? centre : line)) < 0.8f) throw new System.InvalidOperationException($"{name} at {at} blocks a door in {wall}");
                scenery.Solid(b.center, b.size);
                return item;
            }
        }

        /// <summary>Beams under the ceilings, air ducts, pipes and a dark foot along the walls.</summary>
        static void Finish(Scenery s)
        {
            Beams("server", -17.7f, -1.7f, 97.1f, 119.7f, 3.7f, true, 4.2f); Beams("office", 1.7f, 17.7f, 97.1f, 109.9f, 3.7f, true, 4.2f);
            Beams("hall", -17.7f, 17.7f, 90.3f, 96.9f, 3.7f, false, 5.1f); Beams("control", -17.7f, 7.9f, 90.3f, 119.7f, 7.7f, true, 4.2f); Beams("small", 8.1f, 17.7f, 100.1f, 109.9f, 7.7f, true, 3.4f);
            Duct("server", new Vector3(-5.6f, 3.18f, 97.2f), new Vector3(-5.6f, 3.18f, 119.6f)); Duct("office", new Vector3(16.2f, 3.18f, 97.2f), new Vector3(16.2f, 3.18f, 109.8f));
            Duct("hall", new Vector3(-17.6f, 3.18f, 96.2f), new Vector3(17.6f, 3.18f, 96.2f)); Duct("control", new Vector3(-3.4f, 7.16f, 90.4f), new Vector3(-3.4f, 7.16f, 119.6f));

            void Beams(string room, float x0, float x1, float z0, float z1, float under, bool acrossX, float gap) => s.Place($"Beams {room}", () =>
            {
                var k = new MeshKit();
                float run = acrossX ? z1 - z0 : x1 - x0; int count = Max(1, RoundToInt(run / gap));
                for (int i = 1; i < count; i++)
                {
                    float at = i / (float)count;
                    k.Bevel(new Vector3(acrossX ? (x0 + x1) * 0.5f : Lerp(x0, x1, at), under - 0.11f, acrossX ? Lerp(z0, z1, at) : (z0 + z1) * 0.5f), acrossX ? new Vector3(x1 - x0, 0.24f, 0.3f) : new Vector3(0.3f, 0.24f, z1 - z0), 0.025f);
                }
                return k;
            }, "Interior", Vector3.zero);

            // A dark foot along every wall, open at the doors
            const float w = -17.7f, e = 17.7f, so = 90.3f, no = 119.7f;
            Foot(false, so, w, e, 0f, 1, -6f, 2.4f); Foot(false, no, w, e, 0f, -1); Foot(true, w, so, no, 0f, 1); Foot(true, e, so, no, 0f, -1, 105f, 1.2f);
            Foot(false, so, w, e, 4f, 1); Foot(false, no, w, e, 4f, -1); Foot(true, w, so, no, 4f, 1); Foot(true, e, so, no, 4f, -1);
            Inner("Hall wall", false, 97f, w, e, 0f); Inner("Server wall", true, -1.6f, 97f, no, 0f); Inner("Office wall", true, 1.6f, 97f, 110f, 0f); Inner("Stair hall wall", false, 110f, 1.6f, e, 0f);
            Inner("Control room wall", true, 8f, so, no, 4f); Inner("Small rooms wall", false, 100f, 8f, e, 4f); Inner("Upper stair wall", false, 110f, 8f, e, 4f);

            void Inner(string wall, bool alongZ, float line, float from, float to, float floor)
            {
                var gaps = new List<float>();
                foreach (var d in MapBuilder.Doors) if (d.wall == wall) { gaps.Add(d.centre); gaps.Add(d.width + 0.2f); }
                foreach (int side in new[] { -1, 1 }) Foot(alongZ, line + side * 0.1f, from, to, floor, side, gaps.ToArray());
            }
            void Foot(bool alongZ, float line, float from, float to, float floor, int side, params float[] gaps) => s.Place($"Foot {alongZ} {line} {floor} {side}", () =>
            {
                var k = new MeshKit();
                var ends = new List<(float a, float b)>();
                for (int i = 0; i < gaps.Length; i += 2) ends.Add((gaps[i] - gaps[i + 1] * 0.5f, gaps[i] + gaps[i + 1] * 0.5f));
                ends.Sort(); ends.Add((to, to));
                float at = from;
                foreach (var (a, b) in ends)
                {
                    if (a - at > 0.1f) { float mid = (a + at) * 0.5f, off = line + side * 0.012f; k.Bevel(alongZ ? new Vector3(off, floor + 0.09f, mid) : new Vector3(mid, floor + 0.09f, off), alongZ ? new Vector3(0.03f, 0.18f, a - at) : new Vector3(a - at, 0.18f, 0.03f), 0.006f); }
                    at = b;
                }
                return k;
            }, "CableBlack", Vector3.zero, 0f, null, false);

            void Duct(string room, Vector3 a, Vector3 b) => s.Place($"Duct {room}", () =>
            {
                var k = new MeshKit();
                Vector3 along = b - a; bool x = Abs(along.x) > Abs(along.z); float length = along.magnitude;
                k.Bevel((a + b) * 0.5f, x ? new Vector3(length, 0.30f, 0.46f) : new Vector3(0.46f, 0.30f, length), 0.012f);
                for (float d = 1.2f; d < length; d += 1.5f) k.Bevel(a + along.normalized * d, x ? new Vector3(0.05f, 0.35f, 0.51f) : new Vector3(0.51f, 0.35f, 0.05f), 0.008f);
                Vector3 side = (x ? Vector3.back : Vector3.left) * 0.42f;
                foreach (float o in new[] { 0f, 0.11f }) k.Tube(a + side + Vector3.up * o, b + side + Vector3.up * o, 0.03f, 0.03f, 7);
                return k;
            }, "Interior", Vector3.zero);
        }

        /// <summary>A steel frame round a doorway, on both sides of the wall.</summary>
        public static void DoorFrame(Scenery scenery, bool alongZ, float line, float centre, float width, float floor)
        {
            scenery.Place($"Door frame {width}", () =>
            {
                var k = new MeshKit();
                foreach (int s in new[] { -1, 1 }) k.Bevel(new Vector3(s * (width * 0.5f + 0.03f), 1.15f, 0f), new Vector3(0.10f, 2.3f, 0.28f), 0.012f);
                k.Bevel(new Vector3(0f, 2.32f, 0f), new Vector3(width + 0.16f, 0.10f, 0.28f), 0.012f);
                return k;
            }, "DarkMetal", new Vector3(alongZ ? line : centre, floor, alongZ ? centre : line), alongZ ? 90f : 0f);
        }

        /// <summary>One cast flight of stairs: flat steps, a smooth sloping underside and a steel edge on every step.</summary>
        public static void Stair(Scenery scenery, string name, Vector3 foot, Vector3 direction, float width, float rise, int steps, float tread)
        {
            float turn = Quaternion.LookRotation(direction).eulerAngles.y, h = rise / steps, x = width * 0.5f;
            const float thick = 0.2f;
            scenery.Place(name, () =>
            {
                var k = new MeshKit();
                for (int i = 0; i < steps; i++)
                {
                    float y = (i + 1) * h, z0 = i * tread, z1 = z0 + tread, low0 = i * h - thick, low1 = y - thick;
                    k.Quad(new Vector3(-x, y, z0), new Vector3(-x, y, z1), new Vector3(x, y, z1), new Vector3(x, y, z0));
                    k.Quad(new Vector3(-x, y - h, z0), new Vector3(-x, y, z0), new Vector3(x, y, z0), new Vector3(x, y - h, z0));
                    k.Quad(new Vector3(-x, low1, z1), new Vector3(-x, y, z1), new Vector3(-x, y, z0), new Vector3(-x, low0, z0));
                    k.Quad(new Vector3(x, low0, z0), new Vector3(x, y, z0), new Vector3(x, y, z1), new Vector3(x, low1, z1));
                }
                float run = steps * tread;
                k.Quad(new Vector3(-x, -thick, 0f), new Vector3(x, -thick, 0f), new Vector3(x, rise - thick, run), new Vector3(-x, rise - thick, run));
                return k;
            }, "Stairs", foot, turn);
            scenery.Place(name + " edges", () =>
            {
                var k = new MeshKit();
                for (int i = 0; i < steps; i++) k.Box(new Vector3(0f, (i + 1) * h - 0.012f, i * tread + 0.02f), new Vector3(width - 0.04f, 0.03f, 0.05f));
                return k;
            }, "DarkMetal", foot, turn, null, false);
        }
    }
}
