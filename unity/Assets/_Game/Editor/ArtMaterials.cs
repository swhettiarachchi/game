using System;
using System.Collections.Generic;
using System.IO;
using Game.Mission;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>All materials of the base, written from this one table on every build.</summary>
    public static class ArtMaterials
    {
        static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();

        sealed class Look
        {
            public string Colour = "808080", Stain = "2A2A2C", ChipColour = "3A2015", Emission;
            public float Tiling = 0.4f, StainAmount = 0.6f, Chip, Bump = 0.8f, Smooth = 0.2f, Metal, Snow = 1f, Drift, Panel, Stripe, Glow = 1f, Local;
            public string Keyword, Map;
            public float MapTiling = 0.4f, Gather;
            public bool Hand;
            public bool TwoSided, Hashed;
        }

        static readonly Dictionary<string, Look> Looks = new Dictionary<string, Look>
        {
            ["Ground"] = new Look { Tiling = 0.32f, Keyword = "_GROUND" },
            ["Mountain"] = new Look { Colour = "2E2D33", Stain = "1C1B20", Tiling = 0.018f, StainAmount = 0.6f, Bump = 1.3f, Snow = 1f, Keyword = "_BLEND_AXES" },
            ["Rock"] = new Look { Colour = "4C484A", Stain = "242226", Tiling = 0.30f, StainAmount = 0.8f, Bump = 1.6f, Drift = 1f, Keyword = "_BLEND_AXES" },
            ["Concrete"] = new Look { Colour = "73767E", Stain = "3A3B42", Tiling = 0.25f, StainAmount = 0.75f, Bump = 0.5f, Panel = 1f },
            ["ConcreteYard"] = new Look { Colour = "838286", Stain = "45444A", Tiling = 0.35f, StainAmount = 0.7f, Bump = 0.6f, Drift = 1f, Panel = 0.8f },
            ["Barrier"] = new Look { Colour = "908E8A", Stain = "4A484A", Tiling = 0.5f, StainAmount = 0.8f, Bump = 0.7f, Drift = 1f },
            ["BarrierStriped"] = new Look { Colour = "908E8A", Stain = "4A484A", Tiling = 0.5f, StainAmount = 0.8f, Bump = 0.7f, Drift = 1f, Stripe = 1f },
            ["WallConcrete"] = new Look { Colour = "8C8A86", Stain = "4B4844", ChipColour = "6A5A4C", Tiling = 0.22f, StainAmount = 0.62f, Bump = 0.25f, Smooth = 0.22f, Snow = 0.55f, Map = "Concrete", MapTiling = 0.42f },
            ["WallBlocks"] = new Look { Colour = "9A958C", Stain = "524C46", ChipColour = "6E5F52", Tiling = 0.25f, StainAmount = 0.6f, Bump = 0.25f, Smooth = 0.18f, Snow = 0.55f, Map = "Blocks", MapTiling = 0.42f },
            ["Apron"] = new Look { Colour = "7D7C7A", Stain = "3E3D3E", ChipColour = "4A4642", Tiling = 0.16f, StainAmount = 0.7f, Bump = 0.2f, Smooth = 0.34f, Snow = 0.95f, Gather = 1f, Map = "Apron", MapTiling = 0.26f },
            ["PipeSteel"] = new Look { Colour = "6A6F74", Stain = "4A3328", ChipColour = "5A3524", Tiling = 0.7f, StainAmount = 0.6f, Bump = 0.2f, Smooth = 0.5f, Metal = 0.5f, Snow = 0.6f, Map = "Steel", MapTiling = 0.8f },
            ["CableBlack"] = new Look { Colour = "1B1C1F", Stain = "101012", StainAmount = 0.3f, Smooth = 0.35f, Snow = 0.2f },
            ["Sandbag"] = new Look { Colour = "8A7F68", Stain = "4E473A", Tiling = 0.9f, StainAmount = 0.6f, Bump = 0.4f, Smooth = 0.1f, Snow = 0.5f, Map = "Cloth", MapTiling = 3.2f },
            ["SignWhite"] = new Look { Colour = "D5D6D4", Stain = "8A7A6A", ChipColour = "5A3524", Tiling = 0.8f, StainAmount = 0.35f, Chip = 0.32f, Bump = 0.1f, Smooth = 0.4f, Snow = 0.2f },
            ["SignRed"] = new Look { Colour = "A81D18", Stain = "5A1412", ChipColour = "C9C8C4", Tiling = 0.9f, StainAmount = 0.3f, Chip = 0.35f, Bump = 0.1f, Smooth = 0.4f, Snow = 0f },
            ["TargetSteel"] = new Look { Colour = "C4C6C6", Stain = "6A5A4E", ChipColour = "4A3A30", Tiling = 1.1f, StainAmount = 0.5f, Chip = 0.36f, Bump = 0.15f, Smooth = 0.45f, Metal = 0.2f, Snow = 0f, Local = 1f },
            ["LinePaint"] = new Look { Colour = "D8D4C6", Stain = "6A6660", ChipColour = "6E6C68", Tiling = 0.8f, StainAmount = 0.5f, Chip = 0.5f, Bump = 0.1f, Smooth = 0.35f, Snow = 0f },
            ["Interior"] = new Look { Colour = "56585C", Stain = "2A2A2D", Tiling = 0.4f, StainAmount = 0.8f, Bump = 0.5f, Smooth = 0.3f, Snow = 0f, Panel = 0.8f },
            ["Floor"] = new Look { Colour = "3E3F42", Stain = "1D1D20", Tiling = 0.45f, StainAmount = 0.9f, Bump = 0.25f, Smooth = 0.72f, Snow = 0f },
            ["Stairs"] = new Look { Colour = "55575B", Stain = "2A2624", Tiling = 0.7f, StainAmount = 0.8f, Bump = 0.4f, Smooth = 0.4f, Snow = 0f },
            ["StairsOutside"] = new Look { Colour = "4A4C50", Stain = "2F2320", Tiling = 0.7f, StainAmount = 0.8f, Bump = 0.4f, Smooth = 0.4f, Metal = 0.4f, Snow = 0.75f },
            ["Pad"] = new Look { Colour = "C99A2E", Stain = "4A3A20", Tiling = 0.4f, StainAmount = 0.8f, Bump = 0.4f, Smooth = 0.4f, Snow = 0.45f, Chip = 0.5f, ChipColour = "303136" },
            ["PadBase"] = new Look { Colour = "303136", Stain = "1D1D20", Tiling = 0.4f, StainAmount = 0.8f, Bump = 0.4f, Smooth = 0.65f, Snow = 0.55f },
            ["ContainerRed"] = Paint("7A2B22"),
            ["ContainerOlive"] = Paint("47543A"),
            ["ContainerBlue"] = Paint("3F5063"),
            ["Crate"] = new Look { Colour = "4F5540", Stain = "292C22", ChipColour = "1E1C1A", Tiling = 0.8f, StainAmount = 0.6f, Chip = 0.30f, Bump = 0.25f, Smooth = 0.4f, Metal = 0.1f, Drift = 0.7f },
            ["Wood"] = new Look { Colour = "5E4A35", Stain = "2C2119", Tiling = 0.9f, StainAmount = 0.8f, Bump = 0.6f, Drift = 1f },
            ["DarkMetal"] = new Look { Colour = "2C2D31", Stain = "33201A", Tiling = 0.8f, StainAmount = 0.6f, Bump = 0.4f, Smooth = 0.5f, Metal = 0.6f, Snow = 0.9f },
            ["YellowRail"] = new Look { Colour = "B98524", Stain = "4B3520", ChipColour = "33211A", Tiling = 0.9f, StainAmount = 0.6f, Chip = 0.46f, Bump = 0.3f, Smooth = 0.45f, Metal = 0.2f, Snow = 0.8f },
            ["RedMast"] = new Look { Colour = "8E3127", Stain = "3B1D18", Tiling = 0.8f, StainAmount = 0.6f, Bump = 0.3f, Smooth = 0.4f },
            ["Dome"] = new Look { Colour = "D3D6DC", Stain = "8E9098", Tiling = 0.2f, StainAmount = 0.5f, Bump = 0.15f, Smooth = 0.4f, Snow = 0.75f, Keyword = "_FACETS" },
            ["Chainlink"] = new Look { Colour = "5C5F66", Stain = "3A302C", StainAmount = 0.5f, Smooth = 0.5f, Metal = 0.5f, Snow = 0f, Keyword = "_CHAINLINK", TwoSided = true, Hashed = true },
            ["Pine"] = new Look { Colour = "1D2A22", Stain = "121A16", Tiling = 0.9f, StainAmount = 0.6f, Bump = 1.4f, Smooth = 0.1f, Snow = 1f, TwoSided = true, Keyword = "_BLEND_AXES" },
            ["Bark"] = new Look { Colour = "33281F", Stain = "1A1410", Tiling = 0.9f, StainAmount = 0.7f, Bump = 1.2f, Drift = 1f, Snow = 0f },
            ["GunMetal"] = new Look { Colour = "2A2B2F", Stain = "1A1A1C", Tiling = 4.5f, StainAmount = 0.35f, Bump = 0.05f, Smooth = 0.62f, Metal = 0.85f, Snow = 0f, Local = 1f, Map = "Gun", MapTiling = 7f, Hand = true },
            ["GunBody"] = new Look { Colour = "4A4942", Stain = "2C2B28", Tiling = 7f, StainAmount = 0.35f, Bump = 0.05f, Smooth = 0.42f, Metal = 0.05f, Snow = 0f, Local = 1f, Map = "Gun", MapTiling = 8f, Hand = true },
            ["GunGlass"] = new Look { Colour = "0C1016", Stain = "0A0B0E", StainAmount = 0f, Bump = 0f, Smooth = 0.96f, Metal = 0.2f, Snow = 0f, Local = 1f, Hand = true },
            ["Glove"] = new Look { Colour = "1C1B1E", Stain = "151416", Tiling = 9f, StainAmount = 0.6f, Bump = 0.8f, Smooth = 0.22f, Snow = 0f, Local = 1f, Keyword = "_BLEND_AXES" },
            ["Sleeve"] = new Look { Colour = "59604A", Stain = "343A2C", ChipColour = "2A2B22", Tiling = 2.2f, StainAmount = 0.9f, Chip = 0.62f, Bump = 0.55f, Smooth = 0.12f, Snow = 0f, Local = 1f, Keyword = "_BLEND_AXES" },
            ["HeliBody"] = new Look { Colour = "3B4038", Stain = "24261F", ChipColour = "1E1C1A", Tiling = 0.8f, StainAmount = 0.7f, Chip = 0.2f, Bump = 0.15f, Smooth = 0.42f, Metal = 0.25f, Snow = 0f, Local = 1f },
            ["HeliGlass"] = new Look { Colour = "11151B", Stain = "0A0B0E", Tiling = 0.5f, StainAmount = 0.2f, Bump = 0f, Smooth = 0.94f, Metal = 0.3f, Snow = 0f, Local = 1f },
            ["TruckPaint"] = Paint("454B36"),
            ["ForkliftPaint"] = Paint("B07A1C"),
            ["Canvas"] = new Look { Colour = "565B44", Stain = "33372A", Tiling = 0.9f, StainAmount = 0.8f, Bump = 0.7f, Smooth = 0.12f, Snow = 0.8f },
            ["Brass"] = new Look { Colour = "C89A45", Stain = "7A5520", Tiling = 9f, StainAmount = 0.2f, Bump = 0.05f, Smooth = 0.62f, Metal = 0.85f, Snow = 0f },
            ["RedCloth"] = new Look { Colour = "A3161A", Stain = "4A1012", Tiling = 6f, StainAmount = 0.6f, Bump = 0.5f, Smooth = 0.12f, Snow = 0f, Local = 1f },
            ["PackCloth"] = new Look { Colour = "4A5040", Stain = "2B2F25", Tiling = 4f, StainAmount = 0.8f, Bump = 0.6f, Smooth = 0.12f, Snow = 0f, Local = 1f, Keyword = "_BLEND_AXES" },
            ["LampWarm"] = new Look { Colour = "FFD9A0", Emission = "FFC27A", Glow = 7f, Snow = 0f, StainAmount = 0f },
            ["BlindGrey"] = new Look { Colour = "8A8478", Snow = 0f, StainAmount = 0.3f, Smooth = 0.3f },
            ["WindowWarm"] = new Look { Colour = "3A2A18", Emission = "F0A650", Glow = 0.55f, Snow = 0f, StainAmount = 0.6f },
            ["LampCold"] = new Look { Colour = "DCE8FF", Emission = "D6E6FF", Glow = 4.5f, Snow = 0f, StainAmount = 0f },
            ["LampRed"] = new Look { Colour = "FF4030", Emission = "FF2818", Glow = 6f, Snow = 0f, StainAmount = 0f },
        };

        /// <summary>Real scans under the old names. Metres is the size of one picture on the wall.</summary>
        sealed class Scan
        {
            public string From; public float Metres, Fade, Snow = 1f, Damp, Dull, Metal; public Color Tint = Color.white; public bool Ground;
        }

        static readonly Dictionary<string, Scan> Scanned = new Dictionary<string, Scan>
        {
            ["Ground"] = new Scan { From = "asphalt_snow", Metres = 2f, Fade = 0.6f, Tint = new Color(0.80f, 0.84f, 0.88f), Ground = true },
            ["Mountain"] = new Scan { From = "rock_face_03", Metres = 60f, Fade = 0.45f, Tint = new Color(0.27f, 0.28f, 0.31f), Snow = 0.95f, Dull = 0.7f },
            ["Rock"] = new Scan { From = "rock_face_03", Metres = 3.5f, Fade = 0.75f, Tint = new Color(0.72f, 0.76f, 0.82f), Snow = 0.95f, Dull = 0.5f },
            ["Concrete"] = new Scan { From = "concrete_wall_008", Metres = 3f, Fade = 0.7f, Tint = new Color(0.80f, 0.84f, 0.90f), Damp = 0.9f },
            ["ConcreteYard"] = new Scan { From = "concrete_wall_007", Metres = 2.16f, Fade = 0.45f, Tint = new Color(0.88f, 0.91f, 0.95f), Damp = 0.9f },
            ["WallBlocks"] = new Scan { From = "concrete_wall_007", Metres = 2.16f, Fade = 0.45f, Tint = new Color(0.88f, 0.91f, 0.95f), Damp = 0.9f },
            ["Apron"] = new Scan { From = "asphalt_snow", Metres = 2f, Fade = 0.6f, Tint = new Color(0.80f, 0.84f, 0.88f), Snow = 0.5f },
            ["Interior"] = new Scan { From = "painted_plaster_wall", Metres = 3f, Fade = 0.5f, Tint = new Color(0.50f, 0.55f, 0.58f), Snow = 0f },
            ["Floor"] = new Scan { From = "concrete_floor_worn_001", Metres = 2f, Fade = 0.4f, Tint = new Color(0.62f, 0.64f, 0.66f), Snow = 0f },
            ["Stairs"] = new Scan { From = "concrete_floor_worn_001", Metres = 2f, Fade = 0.4f, Tint = new Color(0.85f, 0.86f, 0.88f), Snow = 0f },
            ["PadBase"] = new Scan { From = "concrete_floor_worn_001", Metres = 2f, Fade = 0.4f, Tint = new Color(1.1f, 1.12f, 1.15f), Snow = 0.45f },
            ["Dome"] = new Scan { From = "painted_plaster_wall", Metres = 4f, Fade = 0.7f, Tint = new Color(1.1f, 1.12f, 1.15f), Snow = 0.8f },
            ["ContainerRed"] = new Scan { From = "container_side", Metres = 2.4f, Fade = 1f, Tint = new Color(0.98f, 0.36f, 0.27f), Metal = 0f, Dull = 0.35f, Damp = 0.35f },
            ["ContainerOlive"] = new Scan { From = "container_side", Metres = 2.4f, Fade = 1f, Tint = new Color(0.62f, 0.70f, 0.52f), Metal = 0f, Dull = 0.35f, Damp = 0.35f },
            ["ContainerBlue"] = new Scan { From = "container_side", Metres = 2.4f, Fade = 1f, Tint = new Color(0.56f, 0.74f, 0.92f), Metal = 0f, Dull = 0.35f, Damp = 0.35f },
        };

        static readonly Dictionary<string, (Color tint, float fade, float snow, float dull)> Things = new Dictionary<string, (Color, float, float, float)>
        {
            ["old_military_crate"] = (new Color(0.52f, 0.54f, 0.54f), 0.35f, 0.52f, 0f),
            ["wooden_military_crate"] = (new Color(0.62f, 0.62f, 0.62f), 0.45f, 0.62f, 0f),
            ["concrete_road_barrier_02"] = (new Color(0.66f, 0.69f, 0.72f), 0.6f, 0.8f, 0f),
            ["boulder_01"] = (new Color(0.80f, 0.84f, 0.90f), 0.7f, 0.95f, 0.4f),
            ["namaqualand_boulder_04"] = (new Color(0.72f, 0.77f, 0.84f), 0.8f, 0.95f, 0.4f),
            ["namaqualand_boulder_05"] = (new Color(0.72f, 0.77f, 0.84f), 0.8f, 0.95f, 0.4f),
            ["portable_generator"] = (new Color(0.75f, 0.75f, 0.75f), 0.4f, 0.6f, 0f),
            ["metal_office_desk"] = (new Color(0.80f, 0.82f, 0.85f), 0.25f, 0f, 0f),
            ["classic_laptop"] = (new Color(0.80f, 0.82f, 0.85f), 0.25f, 0f, 0f),
            ["SchoolChair_01"] = (new Color(0.55f, 0.57f, 0.60f), 0.8f, 0f, 0f),
            ["steel_frame_shelves_01"] = (new Color(0.62f, 0.64f, 0.66f), 0.75f, 0f, 0f),
            ["cardboard_box_01"] = (new Color(0.66f, 0.66f, 0.66f), 0.4f, 0f, 0f),
            ["sofa_02"] = (new Color(0.80f, 0.82f, 0.85f), 0.35f, 0f, 0f),
            ["modern_wooden_cabinet"] = (new Color(0.80f, 0.82f, 0.85f), 0.35f, 0f, 0f),
            ["utility_box_01"] = (new Color(0.80f, 0.82f, 0.85f), 0.25f, 0f, 0f),
            ["vintage_day_bed"] = (new Color(0.80f, 0.80f, 0.80f), 0.25f, 0f, 0f),
            ["painted_wooden_cabinet"] = (new Color(0.80f, 0.80f, 0.80f), 0.25f, 0f, 0f),
            ["potted_plant_04"] = (new Color(0.80f, 0.80f, 0.80f), 0.25f, 0f, 0f),
            ["hanging_industrial_lamp"] = (new Color(0.80f, 0.80f, 0.80f), 0.25f, 0f, 0f),
            ["wooden_table_02"] = (new Color(0.80f, 0.80f, 0.80f), 0.25f, 0f, 0f),
            ["wall_clock"] = (new Color(0.80f, 0.80f, 0.80f), 0.25f, 0f, 0f),
            ["vintage_electric_kettle"] = (new Color(0.80f, 0.80f, 0.80f), 0.25f, 0f, 0f),
            ["rollershutter_door"] = (new Color(0.72f, 0.75f, 0.78f), 0.4f, 0.3f, 0f),
            ["industrial_wall_lamp"] = (new Color(0.85f, 0.85f, 0.85f), 0.3f, 0.3f, 0f),
            ["covered_car"] = (new Color(0.75f, 0.78f, 0.82f), 0.5f, 0.9f, 0f),
        };

        static void WriteScans(MapData.Building b, Texture2D ground, Rect area)
        {
            Material snow = Scans.Surface("snow_02", 2f);
            foreach (var (name, scan) in Scanned)
            {
                Material m = Dress(name, Scans.Surface(scan.From, scan.Metres), scan.Tint, scan.Fade, scan.Snow, scan.Dull, scan.Metal);
                m.SetFloat("_Tile", scan.Metres); m.SetFloat("_Damp", scan.Damp);
                m.SetFloat("_Boxed", 1f); m.EnableKeyword("_BOXED");
                m.SetFloat("_Grounded", scan.Ground ? 1f : 0f); if (scan.Ground) m.EnableKeyword("_GROUNDED");
                m.SetTexture("_GroundMask", ground); m.SetVector("_MaskArea", new Vector4(area.x, area.y, area.width, area.height));
            }
            Cache["Tree"] = TreeBaker.Look();
            foreach (var (name, (tint, fade, lie, dull)) in Things) Dress("Scan " + name, Scans.Model(name), tint, fade, lie, dull, 1f).SetFloat("_Tile", 0f);

            Material Dress(string name, Material from, Color tint, float fade, float lie, float dull, float metal)
            {
                Material m = Asset(name, "SilentRadar/Scanned");
                m.shaderKeywords = Array.Empty<string>(); m.enableInstancing = true; m.renderQueue = 2000;
                foreach (string map in new[] { "_BaseMap", "_BumpMap", "_MaskMap" }) m.SetTexture(map, from.GetTexture(map));
                m.SetTexture("_SnowMap", snow.GetTexture("_BaseMap")); m.SetTexture("_SnowBump", snow.GetTexture("_BumpMap")); m.SetTexture("_SnowMask", snow.GetTexture("_MaskMap"));
                m.SetColor("_Tint", tint); m.SetFloat("_Fade", fade); m.SetFloat("_Snow", lie); m.SetFloat("_Dull", dull); m.SetFloat("_Metal", metal);
                m.SetVector("_IndoorMin", new Vector4(b.x[0] + 0.1f, -1f, b.z[0] + 0.1f)); m.SetVector("_IndoorMax", new Vector4(b.x[1] - 0.1f, b.roofY - 0.1f, b.z[1] - 0.1f));
                EditorUtility.SetDirty(m);
                return Cache[name] = m;
            }
        }

        static Look Paint(string colour) => new Look { Colour = colour, Stain = "2A2322", ChipColour = "4A2A1C", Tiling = 0.42f, StainAmount = 0.55f, Chip = 0.5f, Bump = 0.35f, Smooth = 0.42f, Metal = 0.15f, Drift = 0.9f };

        public static Material Get(string name) =>
            Cache.TryGetValue(name, out Material material) && material != null ? material : AssetDatabase.LoadAssetAtPath<Material>($"{ArtTextures.Folder}/{name}.mat") ?? throw new ArgumentException($"No material called '{name}'");

        public static void WriteAll(MapData map)
        {
            Cache.Clear();
            ArtTextures.DetailMaps(out Texture2D masks, out Texture2D normals);
            var area = new Rect(-60f, -20f, 120f, 205f);
            Texture2D ground = ArtTextures.GroundMask(map, area);
            MapData.Building b = map.building;
            WriteScans(b, ground, area);
            foreach (var (name, look) in Looks)
            {
                if (Scanned.ContainsKey(name)) continue;
                Material m = Asset(name, "SilentRadar/Surface");
                m.enableInstancing = true;
                m.shaderKeywords = Array.Empty<string>();
                foreach (var (keyword, toggle) in new[] { ("_BLEND_AXES", "_BlendAxes"), ("_GROUND", "_Ground"), ("_CHAINLINK", "_Chainlink"), ("_FACETS", "_Facets") })
                {
                    m.SetFloat(toggle, look.Keyword == keyword ? 1f : 0f);
                    if (look.Keyword == keyword) m.EnableKeyword(keyword);
                }
                m.SetFloat("_Mapped", look.Map != null ? 1f : 0f);
                m.SetFloat("_Gloss", look.Hand ? 1f : 0f);
                m.SetFloat("_MapTiling", look.MapTiling);
                m.SetFloat("_Gather", look.Gather);
                if (look.Hand) m.EnableKeyword("_GLOSS");
                if (look.Map != null)
                {
                    m.EnableKeyword("_MAPPED");
                    var (picture, relief) = MaterialPictures.Get(look.Map);
                    m.SetTexture("_Map", picture);
                    m.SetTexture("_MapNormal", relief);
                }
                m.SetColor("_BaseColor", Hex(look.Colour));
                m.SetColor("_StainColor", Hex(look.Stain));
                m.SetColor("_ChipColor", Hex(look.ChipColour));
                m.SetColor("_Emission", look.Emission == null ? Color.black : Hex(look.Emission).linear * look.Glow);
                m.SetFloat("_Tiling", look.Tiling);
                m.SetFloat("_Stain", look.StainAmount);
                m.SetFloat("_Chip", look.Chip);
                m.SetFloat("_Bump", look.Bump);
                m.SetFloat("_Smoothness", look.Smooth);
                m.SetFloat("_Metallic", look.Metal);
                m.SetFloat("_Snow", look.Snow);
                m.SetFloat("_Drift", look.Drift);
                m.SetFloat("_Panel", look.Panel);
                m.SetFloat("_Stripe", look.Stripe);
                m.SetFloat("_Local", look.Local);
                m.SetFloat("_Cull", look.TwoSided ? 0f : 2f);
                m.SetFloat("_AlphaToMask", look.Hashed ? 1f : 0f);
                m.renderQueue = look.Hashed ? 2450 : 2000;
                m.SetVector("_IndoorMin", new Vector4(b.x[0] + 0.1f, -1f, b.z[0] + 0.1f));
                m.SetVector("_IndoorMax", new Vector4(b.x[1] - 0.1f, b.roofY - 0.1f, b.z[1] - 0.1f));
                m.SetVector("_MaskArea", new Vector4(area.x, area.y, area.width, area.height));
                m.SetTexture("_Detail", masks);
                m.SetTexture("_DetailNormal", normals);
                m.SetTexture("_GroundMask", ground);
                EditorUtility.SetDirty(m);
                Cache[name] = m;
            }
            Glow("SunBeam", new Color(1f, 0.52f, 0.22f) * 0.32f, 0);
            Glow("HaloWarm", new Color(1f, 0.66f, 0.38f) * 0.16f, 1);
            Glow("HaloRed", new Color(1f, 0.10f, 0.05f) * 0.3f, 1);
            Glow("RadarScreen", new Color(0.34f, 0.72f, 0.56f) * 0.55f, 2);
            Particle("SnowFlake", new Color(0.86f, 0.89f, 0.98f, 0.85f), 0f, masks, b);
            Particle("Smoke", Color.white, 1f, masks, b);
            Particle("MuzzleFlash", new Color(1.5f, 0.40f, 0.07f, 0.9f), 1f, masks, null, 1f);
            Particle("ShotDust", Color.white, 1f, masks, null);
            Particle("Tracer", new Color(6f, 3.4f, 1.3f, 1f), 0f, masks, null);
            Particle("Fire", new Color(3.4f, 0.95f, 0.18f, 1f), 1f, masks, b);
        }

        public static Material Asset(string name, string shader)
        {
            Directory.CreateDirectory(ArtTextures.Folder);
            string path = $"{ArtTextures.Folder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader wanted = Shader.Find(shader) ?? throw new InvalidOperationException($"Shader {shader} is missing or broken");
            if (material == null) AssetDatabase.CreateAsset(material = new Material(wanted), path);
            material.shader = wanted;
            return material;
        }

        static void Glow(string name, Color tint, int kind)
        {
            Material m = Asset(name, "SilentRadar/Glow");
            m.SetColor("_Tint", tint);
            m.SetFloat("_Kind", kind);
            m.SetFloat("_To", kind == 2 ? 0f : 1f);
            m.shaderKeywords = new[] { new[] { "_KIND_BEAM", "_KIND_HALO", "_KIND_RADAR" }[kind] };
            EditorUtility.SetDirty(m);
            Cache[name] = m;
        }

        static void Particle(string name, Color tint, float puff, Texture2D masks, MapData.Building b, float hot = 0f)
        {
            Material m = Asset(name, "SilentRadar/Particle");
            m.SetFloat("_Hot", hot);
            m.SetColor("_Tint", tint);
            m.SetFloat("_Puff", puff);
            m.SetVector("_IndoorMin", b == null ? Vector4.zero : new Vector4(b.x[0], -1f, b.z[0]));
            m.SetVector("_IndoorMax", b == null ? Vector4.zero : new Vector4(b.x[1], b.roofY, b.z[1]));
            m.SetTexture("_Detail", masks);
            EditorUtility.SetDirty(m);
            Cache[name] = m;
        }

        static Color Hex(string hex) => ColorUtility.TryParseHtmlString("#" + hex, out Color colour) ? colour : throw new ArgumentException(hex);
    }
}
