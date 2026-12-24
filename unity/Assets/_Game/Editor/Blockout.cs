using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Small helpers that place grey-box shapes under a parent.</summary>
    public sealed class Blockout
    {
        const string MaterialFolder = "Assets/_Game/Settings/Greybox";
        readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

        /// <summary>A door opening, measured along the wall.</summary>
        public readonly struct Gap
        {
            public readonly float Centre, Width;
            public Gap(float centre, float width) { Centre = centre; Width = width; }
        }

        public static Transform Group(string name, Transform parent = null)
        {
            var group = new GameObject(name).transform;
            group.SetParent(parent, false);
            return group;
        }

        public GameObject Box(Transform parent, string name, Vector3 centre, Vector3 size, string hex) =>
            Shape(PrimitiveType.Cube, parent, name, centre, size, hex);

        public GameObject Shape(PrimitiveType type, Transform parent, string name, Vector3 centre, Vector3 size, string hex)
        {
            GameObject shape = GameObject.CreatePrimitive(type);
            shape.name = name;
            shape.transform.SetParent(parent, false);
            shape.transform.position = centre;
            shape.transform.localScale = size;
            if (type == PrimitiveType.Cylinder)
            {
                // Unity gives cylinders a capsule collider. On a flat disc that is a large invisible ball.
                Object.DestroyImmediate(shape.GetComponent<Collider>());
                var solid = shape.AddComponent<MeshCollider>();
                solid.sharedMesh = shape.GetComponent<MeshFilter>().sharedMesh;
                solid.convex = true;
            }
            shape.GetComponent<MeshRenderer>().sharedMaterial = Paint(hex);
            shape.isStatic = true;
            return shape;
        }

        public static void InvisibleWall(Transform parent, Vector3 centre, Vector3 size)
        {
            Transform wall = Group("Boundary", parent);
            wall.position = centre;
            wall.gameObject.AddComponent<BoxCollider>().size = size;
            wall.gameObject.isStatic = true;
        }

        /// <summary>A straight wall with door openings. Runs along X, or along Z when alongZ is true.</summary>
        public void Wall(Transform parent, string name, bool alongZ, float line, float from, float to, float baseY, float height, float thickness, string hex, params Gap[] gaps)
        {
            const float doorHeight = 2.3f;
            float cursor = from;
            foreach (Gap gap in gaps)
            {
                float left = gap.Centre - gap.Width * 0.5f, right = gap.Centre + gap.Width * 0.5f;
                Segment(cursor, left, baseY, height);
                Segment(left, right, baseY + doorHeight, height - doorHeight);
                cursor = right;
            }
            Segment(cursor, to, baseY, height);

            void Segment(float a, float b, float y, float h)
            {
                if (b - a < 0.01f || h < 0.01f) return;
                float middle = (a + b) * 0.5f, length = b - a;
                Vector3 centre = alongZ ? new Vector3(line, y + h * 0.5f, middle) : new Vector3(middle, y + h * 0.5f, line);
                Box(parent, name, centre, alongZ ? new Vector3(thickness, h, length) : new Vector3(length, h, thickness), hex);
            }
        }

        /// <summary>Solid steps from start, rising in the given flat direction.</summary>
        public void Stairs(Transform parent, string name, Vector3 start, Vector3 direction, float width, float rise, int steps, float tread, string hex)
        {
            float stepHeight = rise / steps;
            for (int i = 0; i < steps; i++)
            {
                float thickness = Mathf.Min((i + 1) * stepHeight, 0.4f);
                Vector3 centre = start + direction * ((i + 0.5f) * tread) + Vector3.up * ((i + 1) * stepHeight - thickness * 0.5f);
                Vector3 size = Mathf.Abs(direction.x) > 0.5f ? new Vector3(tread, thickness, width) : new Vector3(width, thickness, tread);
                Box(parent, name, centre, size, hex);
            }
        }

        Material Paint(string hex)
        {
            if (materials.TryGetValue(hex, out Material material)) return material;
            string path = $"{MaterialFolder}/Grey_{hex}.mat";
            material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                System.IO.Directory.CreateDirectory(MaterialFolder);
                material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { enableInstancing = true };
                ColorUtility.TryParseHtmlString("#" + hex, out Color colour);
                material.SetColor("_BaseColor", colour);
                material.SetFloat("_Smoothness", 0.15f);
                AssetDatabase.CreateAsset(material, path);
            }
            materials[hex] = material;
            return material;
        }
    }
}
