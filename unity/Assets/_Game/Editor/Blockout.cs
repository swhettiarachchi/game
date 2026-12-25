using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Places plain shapes with colliders under a parent. A null material means collider only.</summary>
    public sealed class Blockout
    {
        /// <summary>When set, every visible box gets this mesh in its real size instead of a stretched cube.</summary>
        public System.Func<Vector3, Mesh> Fine;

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

        public GameObject Box(Transform parent, string name, Vector3 centre, Vector3 size, string material) =>
            Shape(PrimitiveType.Cube, parent, name, centre, size, material);

        public GameObject Shape(PrimitiveType type, Transform parent, string name, Vector3 centre, Vector3 size, string material)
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
            if (Fine != null && type == PrimitiveType.Cube && material != null)
            {
                shape.transform.localScale = Vector3.one;
                shape.GetComponent<BoxCollider>().size = size;
                shape.GetComponent<MeshFilter>().sharedMesh = Fine(size);
            }
            if (material != null) shape.GetComponent<MeshRenderer>().sharedMaterial = ArtMaterials.Get(material);
            else
            {
                // Collider only: Scenery draws the real shape
                Object.DestroyImmediate(shape.GetComponent<MeshRenderer>());
                Object.DestroyImmediate(shape.GetComponent<MeshFilter>());
            }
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
        public void Wall(Transform parent, string name, bool alongZ, float line, float from, float to, float baseY, float height, float thickness, string material, params Gap[] gaps)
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
                Box(parent, name, centre, alongZ ? new Vector3(thickness, h, length) : new Vector3(length, h, thickness), material);
            }
        }

        /// <summary>Solid steps from start, rising in the given flat direction.</summary>
        public void Stairs(Transform parent, string name, Vector3 start, Vector3 direction, float width, float rise, int steps, float tread, string material)
        {
            float stepHeight = rise / steps;
            for (int i = 0; i < steps; i++)
            {
                float thickness = Mathf.Min((i + 1) * stepHeight, 0.4f);
                Vector3 centre = start + direction * ((i + 0.5f) * tread) + Vector3.up * ((i + 1) * stepHeight - thickness * 0.5f);
                Vector3 size = Mathf.Abs(direction.x) > 0.5f ? new Vector3(tread, thickness, width) : new Vector3(width, thickness, tread);
                Box(parent, name, centre, size, material);
            }
        }

    }
}
