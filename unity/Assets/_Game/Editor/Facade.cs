using UnityEngine;
using static UnityEngine.Mathf;

namespace Game.EditorTools
{
    /// <summary>What stands on real outside walls: rain pipes, cable runs, vents, roller doors and lamps. Doors, lamps and boxes are scans.</summary>
    public static class Facade
    {
        const float Top = 8.6f;

        public static void Dress(Scenery s, float west, float east, float south, float north)
        {
            // Along is the way to the right when one looks at the wall; turn makes +z point out of it
            Side(new Vector3(east, 0f, 0f), Vector3.forward, 90f, true);
            Side(new Vector3(west, 0f, 0f), Vector3.back, -90f, true);
            Side(new Vector3(0f, 0f, south), Vector3.left, 180f, false);
            Side(new Vector3(0f, 0f, north), Vector3.right, 0f, false);

            void Side(Vector3 wall, Vector3 along, float turn, bool alongZ)
            {
                Vector3 P(float at, float up, float off = 0f) => (alongZ ? new Vector3(wall.x, up, at) : new Vector3(at, up, wall.z)) + Quaternion.Euler(0f, turn, 0f) * Vector3.forward * off;
                bool isEast = turn == 90f, isWest = turn == -90f, isSouth = turn == 180f;
                foreach (float at in isEast ? new[] { 94.2f, 110.6f, 116.8f } : isWest ? new[] { 92.6f, 103.4f, 113.6f } : isSouth ? new[] { -9.9f, 6.1f, 16.6f } : new[] { -15.4f, 16.2f }) Pipe(P(at, 0f), turn);

                // Cable runs under the floor band, with a junction box and drops
                float from = isEast ? 91.6f : isWest ? 93.2f : isSouth ? -16.6f : -14.6f, to = isEast ? 103.6f : isWest ? 111f : isSouth ? -10.4f : -7f, length = to - from;
                s.Place($"Cable run {length:0.0}", () =>
                {
                    var k = new MeshKit();
                    for (int i = 0; i < 3; i++) k.Tube(new Vector3(-length * 0.5f, i * 0.055f, 0.06f), new Vector3(length * 0.5f, i * 0.055f, 0.06f), i == 1 ? 0.022f : 0.016f, i == 1 ? 0.022f : 0.016f, 6);
                    for (float x = -length * 0.5f + 0.3f; x < length * 0.5f; x += 1.1f) k.Bevel(new Vector3(x, 0.055f, 0.045f), new Vector3(0.05f, 0.2f, 0.09f), 0.008f);
                    k.Tube(new Vector3(length * 0.5f, 0f, 0.06f), new Vector3(length * 0.5f, -1.9f, 0.06f), 0.022f, 0.022f, 6);
                    k.Bevel(new Vector3(length * 0.5f, -2.05f, 0.1f), new Vector3(0.34f, 0.46f, 0.18f), 0.015f);
                    k.Bevel(new Vector3(length * 0.5f, -2.05f, 0.2f), new Vector3(0.28f, 0.40f, 0.02f), 0.008f);
                    return k;
                }, "PipeSteel", P((from + to) * 0.5f, 3.62f), turn);

                foreach (float at in isEast ? new[] { 92.4f, 96.6f, 108.4f, 115f } : isWest ? new[] { 115.6f } : isSouth ? new[] { 8.8f } : new[] { -13f, -4f, 4f }) Vent(P(at, 6.2f), turn);

                if (isEast || isWest)
                {
                    float at = isEast ? 98.6f : 106.4f;
                    s.Scan("rollershutter_door", 60, P(at, 0f, 0.17f), turn, new Vector3(3.2f, 3.1f, 0.3f), part => !part.Contains("graffiti"));
                    s.Place("Roller sill", () => { var k = new MeshKit(); k.Bevel(new Vector3(0f, 0.03f, 0.35f), new Vector3(3.8f, 0.10f, 0.8f), 0.03f); return k; }, "ConcreteYard", P(at, 0f), turn);
                    foreach (int side in new[] { -1, 1 })
                        s.Place("Bump post", () => { var k = new MeshKit(); k.Tube(Vector3.zero, new Vector3(0f, 0.95f, 0f), 0.075f, 0.075f, 12); return k; }, "YellowRail", P(at + side * 1.85f, 0f, 0.42f), turn);
                    WallLamp(P(at, 3.42f, 0.02f), turn);
                }
                if (isEast)
                {
                    WallLamp(P(105f, 2.75f, 0.02f), turn);
                    s.Scan("utility_box_01", 40, P(101.8f, 0f, 0.24f), turn + 180f, new Vector3(0.68f, 1.5f, 0.42f));
                    s.Solid(P(101.8f, 0.75f, 0.24f), new Vector3(0.44f, 1.5f, 0.7f));
                    // A steel frame round the side door
                    s.Place("Side door frame", () => { var k = new MeshKit(); foreach (int side in new[] { -1, 1 }) k.Bevel(new Vector3(side * 0.66f, 1.16f, 0f), new Vector3(0.12f, 2.32f, 0.12f), 0.012f); k.Bevel(new Vector3(0f, 2.36f, 0f), new Vector3(1.44f, 0.12f, 0.12f), 0.012f); return k; }, "DarkMetal", P(105f, 0f, 0.03f), turn);
                }
            }

            void Pipe(Vector3 at, float turn) => s.Place("Rain pipe", () =>
            {
                var k = new MeshKit();
                const float off = 0.16f;
                k.Tube(new Vector3(0f, 0.28f, off), new Vector3(0f, 3.95f, off), 0.055f, 0.055f, 10);
                // Steps round the floor band
                k.Tube(new Vector3(0f, 3.95f, off), new Vector3(0f, 4.12f, off + 0.16f), 0.055f, 0.055f, 10);
                k.Tube(new Vector3(0f, 4.12f, off + 0.16f), new Vector3(0f, 4.46f, off + 0.16f), 0.055f, 0.055f, 10);
                k.Tube(new Vector3(0f, 4.46f, off + 0.16f), new Vector3(0f, 4.64f, off), 0.055f, 0.055f, 10);
                k.Tube(new Vector3(0f, 4.64f, off), new Vector3(0f, Top - 0.5f, off), 0.055f, 0.055f, 10);
                k.Bevel(new Vector3(0f, Top - 0.36f, off), new Vector3(0.30f, 0.30f, 0.26f), 0.03f);
                k.Tube(new Vector3(0f, 0.28f, off), new Vector3(0f, 0.14f, off + 0.16f), 0.055f, 0.06f, 10);
                foreach (float y in new[] { 0.9f, 2.4f, 5.2f, 6.9f }) k.Bevel(new Vector3(0f, y, off * 0.5f), new Vector3(0.17f, 0.05f, off + 0.08f), 0.008f);
                return k;
            }, "PipeSteel", at, turn);

            void Vent(Vector3 at, float turn) => s.Place("Wall vent", () =>
            {
                var k = new MeshKit();
                foreach (int x in new[] { -1, 1 }) k.Bevel(new Vector3(x * 0.52f, 0f, 0.05f), new Vector3(0.07f, 0.84f, 0.12f), 0.01f);
                foreach (int y in new[] { -1, 1 }) k.Bevel(new Vector3(0f, y * 0.40f, 0.05f), new Vector3(1.1f, 0.07f, 0.12f), 0.01f);
                for (int i = 0; i < 8; i++) k.Box(new Vector3(0f, -0.33f + i * 0.094f, 0.045f), new Vector3(0.98f, 0.012f, 0.10f), Quaternion.Euler(38f, 0f, 0f));
                return k;
            }, "DarkMetal", at, turn);

            void WallLamp(Vector3 at, float turn)
            {
                s.Scan("industrial_wall_lamp", 40, at, turn, new Vector3(0.24f, 0.38f, 0.13f));
                s.Halo(at + Quaternion.Euler(0f, turn, 0f) * new Vector3(0f, 0.19f, 0.2f), 0.9f, "HaloWarm");
            }
        }

        /// <summary>Joints, posts and a cap, so a long wall looks cast in pieces.</summary>
        public static void YardWall(Scenery s, Vector3 middle, float length, float height, float turn)
        {
            s.Place($"Yard wall posts {length} {height}", () =>
            {
                var k = new MeshKit();
                int bays = Max(1, RoundToInt(length / 3.4f));
                for (int i = 0; i <= bays; i++)
                {
                    float x = (i / (float)bays - 0.5f) * (length - 0.4f);
                    k.Bevel(new Vector3(x, height * 0.5f, 0f), new Vector3(0.34f, height, 0.62f), 0.04f);
                }
                k.Bevel(new Vector3(0f, height + 0.05f, 0f), new Vector3(length + 0.1f, 0.14f, 0.66f), 0.04f);
                k.Bevel(new Vector3(0f, 0.2f, 0f), new Vector3(length, 0.4f, 0.56f), 0.05f);
                return k;
            }, "ConcreteYard", middle, turn);
        }
    }
}
