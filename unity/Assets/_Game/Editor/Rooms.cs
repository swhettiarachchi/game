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
