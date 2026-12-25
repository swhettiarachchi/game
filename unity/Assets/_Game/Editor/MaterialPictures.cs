using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Game.EditorTools
{
    /// <summary>
    /// Paints our own material pictures from code. RGB multiplies the colour of the material (0.5 changes nothing),
    /// alpha shows the second colour (rust, bare metal). The relief comes from the same height, so cracks and light always agree.
    /// Delete a file in Art/Generated to paint it again.
    /// </summary>
    public static class MaterialPictures
    {
        const int Size = 1024;
        struct Dot { public float Tone, Warm, Second, Height; }
        delegate Dot Painter(float u, float v);

        public static (Texture2D map, Texture2D normal) Get(string name)
        {
            switch (name)
            {
                case "Concrete": return Make(name, Concrete, 5.5f);
                case "Blocks": return Make(name, Blocks, 6f);
                case "Apron": return Make(name, Apron, 5f);
                case "Steel": return Make(name, Steel, 4f);
                case "Gun": return Make(name, Gun, 1.6f);
                case "Cloth": return Make(name, Cloth, 3f);
                default: throw new System.ArgumentException($"No material picture called '{name}'");
            }
        }

        static (Texture2D, Texture2D) Make(string name, Painter paint, float depth)
        {
            string map = $"{ArtTextures.Folder}/{name} map.png", normal = $"{ArtTextures.Folder}/{name} relief.png";
            if (!File.Exists(map) || !File.Exists(normal))
            {
                ArtTextures.Seed(name.Length * 97 + name[0]);
                var dots = new Dot[Size * Size];
                Parallel.For(0, Size, y => { for (int x = 0; x < Size; x++) dots[y * Size + x] = paint((x + 0.5f) / Size, (y + 0.5f) / Size); });
                var colours = new Color[Size * Size];
                var relief = new Color[Size * Size];
                Parallel.For(0, Size, y =>
                {
                    for (int x = 0; x < Size; x++)
                    {
                        Dot d = dots[y * Size + x];
                        float dx = H(x + 1, y) - H(x - 1, y), dy = H(x, y + 1) - H(x, y - 1);
                        // Hollows are darker: a little baked shade inside the picture
                        float hollow = Clamp((H(x + 4, y) + H(x - 4, y) + H(x, y + 4) + H(x, y - 4)) * 0.25f - d.Height, -0.12f, 0.25f);
                        float tone = Clamp01(d.Tone * (1f - hollow * 1.6f));
                        colours[y * Size + x] = new Color(Clamp01(tone * (1f + d.Warm)), tone, Clamp01(tone * (1f - d.Warm)), Clamp01(d.Second));
                        relief[y * Size + x] = new Color(Clamp01(0.5f - dx * depth), Clamp01(0.5f - dy * depth), 1f, 1f);
                    }
                    float H(int x, int row) => dots[((row + Size) % Size) * Size + (x + Size) % Size].Height;
                });
                ArtTextures.Save(map, colours, Size, Size);
                ArtTextures.Save(normal, relief, Size, Size);
            }
            return (ArtTextures.Import(map, false, TextureWrapMode.Repeat, Size), ArtTextures.Import(normal, false, TextureWrapMode.Repeat, Size));
        }

        static float N(float u, float v, int cells, int octaves, int salt) => ArtTextures.Fbm(u, v, cells, octaves, salt);
        static float Step(float a, float b, float x) => SmoothStep(0f, 1f, InverseLerp(a, b, x));

        /// <summary>Distance to the nearest and the second nearest point of a repeating random grid.</summary>
        static (float first, float second, float id) Cells(float u, float v, int cells, int salt)
        {
            float x = u * cells, y = v * cells, first = 9f, second = 9f, id = 0f;
            int cx = FloorToInt(x), cy = FloorToInt(y);
            for (int j = -1; j <= 1; j++)
                for (int i = -1; i <= 1; i++)
                {
                    int gx = ((cx + i) % cells + cells) % cells, gy = ((cy + j) % cells + cells) % cells;
                    float a = Hash(gx, gy, salt), b = Hash(gx, gy, salt + 51);
                    float d = Sqrt((cx + i + a - x) * (cx + i + a - x) + (cy + j + b - y) * (cy + j + b - y));
                    if (d < first) { second = first; first = d; id = Hash(gx, gy, salt + 91); } else if (d < second) second = d;
                }
            return (first, second, id);
        }

        static float Hash(int x, int y, int salt)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + salt * 1274126177);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xFFFFFF) / 16777216f;
            }
        }

        /// <summary>0 outside, 1 in the middle of a thin crack. The amount says how much of the wall is cracked.</summary>
        static float Crack(float u, float v, int cells, int salt, float width, float amount)
        {
            float bu = u + (N(u, v, 9, 4, salt) - 0.5f) * 0.10f, bv = v + (N(u, v, 9, 4, salt + 9) - 0.5f) * 0.10f;
            var c = Cells(bu, bv, cells, salt);
            return (1f - Step(0f, width, c.second - c.first)) * Step(1f - amount, 1f - amount + 0.10f, N(u, v, 3, 3, salt + 3));
        }

        /// <summary>Cast wall, 2.5 m: board marks, casting joints, bolt holes, pores, cracks, broken places and lime runs.</summary>
        static Dot Concrete(float u, float v)
        {
            float cloud = N(u, v, 3, 6, 1), grain = N(u, v, 90, 3, 5);
            int board = FloorToInt(v * 10f);
            float inBoard = v * 10f - board, joint = Min(inBoard, 1f - inBoard) / 10f;
            float boardTone = (Hash(board, 3, 7) - 0.5f) * 0.10f, wood = (N(u * 1f, v, 6, 2, 11) - 0.5f) * 0.03f;
            float big = Min(Min(u, 1f - u), Min(Abs(v - 0.5f), Min(v, 1f - v)));
            float groove = 1f - Step(0.0015f, 0.0042f, big), line = 1f - Step(0.0004f, 0.0016f, joint);
            var pore = Cells(u, v, 58, 21);
            float hole = (1f - Step(0.10f, 0.20f, pore.first)) * (pore.id > 0.72f ? 1f : 0f);
            float bolt = 9f;
            foreach (float bx in Bolts) foreach (float by in Bolts) bolt = Min(bolt, Sqrt((u - bx) * (u - bx) + (v - by) * (v - by)));
            float boltHole = 1f - Step(0.0075f, 0.0095f, bolt), boltRim = Step(0.0095f, 0.0105f, bolt) * (1f - Step(0.0125f, 0.0155f, bolt));
            float crack = Crack(u, v, 4, 31, 0.022f, 0.42f);
            float broken = Step(0.660f, 0.690f, N(u, v, 7, 6, 41)), stones = Cells(u, v, 40, 47).first;
            float lime = Step(0.60f, 0.80f, N(u * 1f, v * 0.125f + 0.3f, 24, 3, 61)) * Step(0.45f, 0.65f, N(u, v, 4, 3, 63));
            float drip = Step(0.62f, 0.85f, N(u, v * 0.125f, 40, 3, 71));
            var d = new Dot
            {
                Tone = 0.50f + (cloud - 0.5f) * 0.34f + (grain - 0.5f) * 0.10f + boardTone + wood + lime * 0.11f - drip * 0.10f - line * 0.05f - groove * 0.20f - hole * 0.16f - crack * 0.27f - boltHole * 0.32f + boltRim * 0.05f,
                Warm = (N(u, v, 5, 3, 81) - 0.5f) * 0.07f,
                Height = 0.5f + (grain - 0.5f) * 0.05f + boardTone * 0.35f + (cloud - 0.5f) * 0.10f - line * 0.05f - groove * 0.30f - hole * 0.20f - crack * 0.24f - boltHole * 0.5f
            };
            d.Tone = Lerp(d.Tone, 0.40f + stones * 0.24f, broken * 0.85f);
            d.Height = Lerp(d.Height, 0.22f + (0.6f - stones) * 0.34f, broken);
            return d;
        }
        static readonly float[] Bolts = { 0.25f, 0.75f };

        /// <summary>Block wall, 2 m: ten rows of 40 x 20 cm, uneven mortar, broken corners and old paint low on the wall.</summary>
        static Dot Blocks(float u, float v)
        {
            float bend = (N(u, v, 20, 3, 5) - 0.5f) * 0.004f;
            float y = (v + bend) * 10f; int row = FloorToInt(y);
            float x = (u + bend) * 5f + (row % 2 == 0 ? 0f : 0.5f); int col = FloorToInt(x);
            float fx = (x - col) / 5f, fy = (y - row) / 10f;
            float edge = Min(Min(fx, 0.2f - fx), Min(fy, 0.1f - fy)) + (N(u, v, 44, 3, 9) - 0.5f) * 0.006f;
            float mortar = 1f - Step(0.0035f, 0.0062f, edge), id = Hash((col + 5) % 5, (row + 10) % 10, 3);
            float grain = N(u, v, 80, 4, 13), cloud = N(u, v, 3, 5, 17);
            var pore = Cells(u, v, 90, 21);
            float hole = (1f - Step(0.12f, 0.30f, pore.first)) * (pore.id > 0.45f ? 1f : 0f);
            float chip = Step(0.63f, 0.68f, N(u, v, 16, 4, 27) + (1f - Step(0.0f, 0.020f, edge)) * 0.09f);
            float crack = Crack(u, v, 3, 37, 0.016f, 0.33f), drip = Step(0.60f, 0.82f, N(u, v * 0.125f, 36, 3, 43));
            return new Dot
            {
                Tone = Lerp(0.50f + (id - 0.5f) * 0.15f + (grain - 0.5f) * 0.16f - hole * 0.10f, 0.47f + (grain - 0.5f) * 0.10f, mortar) + (cloud - 0.5f) * 0.22f - chip * 0.10f - crack * 0.22f - drip * 0.09f,
                Warm = (id - 0.5f) * 0.05f + (cloud - 0.5f) * 0.05f,
                Height = Lerp(0.55f + (id - 0.5f) * 0.05f + (grain - 0.5f) * 0.10f - hole * 0.10f, 0.36f + (grain - 0.5f) * 0.05f, mortar) - chip * 0.10f - crack * 0.2f
            };
        }

        /// <summary>Yard floor, 3 m slabs: joints with frozen dirt, wide cracks, small stones, oil and tyre rubber.</summary>
        static Dot Apron(float u, float v)
        {
            float grain = N(u, v, 100, 3, 3), cloud = N(u, v, 3, 6, 7);
            var stone = Cells(u, v, 110, 11);
            float joint = Min(Min(u, 1f - u), Min(v, 1f - v)) + (N(u, v, 40, 3, 15) - 0.5f) * 0.004f, gap = 1f - Step(0.0025f, 0.0060f, joint);
            float crack = Max(Crack(u, v, 3, 19, 0.030f, 0.55f), Crack(u, v, 8, 23, 0.040f, 0.36f) * 0.8f);
            float worn = Step(0.50f, 0.66f, N(u, v, 6, 5, 29)), oil = Step(0.66f, 0.76f, N(u, v, 4, 4, 33));
            float rubber = (1f - Step(0.05f, 0.09f, Abs(u - 0.33f + (N(u, v, 3, 2, 39) - 0.5f) * 0.03f))) * N(u, v, 30, 3, 41);
            float bits = stone.id > 0.55f ? 1f - Step(0.18f, 0.36f, stone.first) : 0f;
            return new Dot
            {
                Tone = 0.50f + (cloud - 0.5f) * 0.30f + (grain - 0.5f) * 0.13f + bits * worn * (stone.id - 0.72f) * 0.9f - gap * 0.26f - crack * 0.28f - oil * 0.17f - rubber * 0.14f,
                Warm = (N(u, v, 4, 3, 45) - 0.5f) * 0.08f + gap * 0.05f,
                Height = 0.5f + (grain - 0.5f) * 0.06f + bits * worn * 0.10f + (cloud - 0.5f) * 0.08f - gap * 0.30f - crack * 0.26f
            };
        }

        /// <summary>Painted steel, 2 m: dents, scratches, runs, and rust that starts in the scratches.</summary>
        static Dot Steel(float u, float v)
        {
            float grain = N(u, v, 110, 2, 3), cloud = N(u, v, 3, 5, 7), dent = N(u, v, 5, 2, 11);
            float scratch = 0f;
            for (int i = 0; i < 16; i++)
            {
                float a = Hash(i, 1, 5) * PI, x0 = Hash(i, 2, 5), y0 = Hash(i, 3, 5), half = 0.03f + Hash(i, 4, 5) * 0.12f;
                float dx = Repeat(u - x0 + 0.5f, 1f) - 0.5f, dy = Repeat(v - y0 + 0.5f, 1f) - 0.5f;
                float along = dx * Cos(a) + dy * Sin(a), off = Abs(-dx * Sin(a) + dy * Cos(a) + (N(u, v, 20, 2, 15) - 0.5f) * 0.006f);
                if (Abs(along) < half) scratch = Max(scratch, 1f - Step(0.0006f, 0.0020f, off));
            }
            float flake = N(u, v, 9, 6, 21) + (N(u, v, 40, 3, 25) - 0.5f) * 0.12f;
            float rust = Max(Step(0.640f, 0.655f, flake), scratch * Step(0.42f, 0.6f, cloud)), around = Step(0.585f, 0.64f, flake);
            float run = Step(0.58f, 0.80f, N(u, v * 0.125f, 44, 3, 31)) * Step(0.45f, 0.6f, N(u, v, 5, 3, 33));
            return new Dot
            {
                Tone = 0.50f + (cloud - 0.5f) * 0.20f + (grain - 0.5f) * 0.06f - around * (1f - rust) * 0.09f - run * 0.14f + scratch * 0.12f + rust * (grain - 0.35f) * 0.5f,
                Warm = run * 0.12f + around * (1f - rust) * 0.10f,
                Second = rust,
                Height = 0.5f + (dent - 0.5f) * 0.35f + around * (1f - rust) * 0.03f - rust * 0.10f + rust * (grain - 0.5f) * 0.12f - scratch * 0.05f
            };
        }

        /// <summary>Gun surface, 12 cm: fine cast grain, hair scratches, oil and finger marks.</summary>
        static Dot Gun(float u, float v)
        {
            var grit = Cells(u, v, 120, 3);
            float smudge = N(u, v, 4, 5, 7), hair = 0f;
            for (int i = 0; i < 26; i++)
            {
                float a = (Hash(i, 1, 9) - 0.5f) * 1.6f, x0 = Hash(i, 2, 9), y0 = Hash(i, 3, 9), half = 0.02f + Hash(i, 4, 9) * 0.10f;
                float dx = Repeat(u - x0 + 0.5f, 1f) - 0.5f, dy = Repeat(v - y0 + 0.5f, 1f) - 0.5f;
                if (Abs(dx * Cos(a) + dy * Sin(a)) < half) hair = Max(hair, (1f - Step(0.0004f, 0.0016f, Abs(-dx * Sin(a) + dy * Cos(a)))) * (0.3f + Hash(i, 5, 9) * 0.7f));
            }
            return new Dot { Tone = 0.50f + (smudge - 0.5f) * 0.34f + (0.45f - grit.first) * 0.07f + hair * 0.16f, Height = 0.5f + (0.5f - grit.first) * 0.07f - hair * 0.04f };
        }

        /// <summary>Strong cloth, 30 cm: a square weave with folds.</summary>
        static Dot Cloth(float u, float v)
        {
            float x = Abs(Sin(u * PI * 90f)), y = Abs(Sin(v * PI * 90f));
            bool over = (FloorToInt(u * 90f) + FloorToInt(v * 90f)) % 2 == 0;
            float thread = over ? x : y, fold = N(u, v, 3, 4, 5), dirt = N(u, v, 6, 5, 9);
            return new Dot { Tone = 0.42f + thread * 0.10f + (fold - 0.5f) * 0.24f + (dirt - 0.5f) * 0.20f, Height = 0.4f + thread * 0.05f + (fold - 0.5f) * 0.55f };
        }
    }
}
