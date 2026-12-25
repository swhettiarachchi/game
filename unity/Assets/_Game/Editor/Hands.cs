using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>The player's own hands: the gloves and sleeves of his own squad, holding the rifle in the same saved pose, written into the space of the rifle.</summary>
    public static class Hands
    {
        /// <summary>False when the licensed files are missing.</summary>
        public static bool Build(Scenery scenery, Transform weapon, Transform left)
        {
            if (!SoldierImport.Ready) return false;
            Transform person = Soldiers.Model(null, null, "Ally", "idle aiming", 0.10f, "Own");
            var body = person.GetComponent<Animator>();
            Matrix4x4 toRifle = person.GetComponentsInChildren<Transform>().First(t => t.name == "Rifle in hands").worldToLocalMatrix;
            SkinnedMeshRenderer skin = person.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(s => s.name == "Body 0");
            var baked = new Mesh();
            skin.BakeMesh(baked, true);
            Matrix4x4 place = toRifle * skin.localToWorldMatrix;
            Vector3[] points = baked.vertices, normals = baked.normals; Vector4[] tangents = baked.tangents;
            Vector2[] uvs = skin.sharedMesh.uv; int[] all = skin.sharedMesh.triangles;
            BoneWeight[] weights = skin.sharedMesh.boneWeights;
            foreach (bool isLeft in new[] { true, false })
            {
                var arm = new HashSet<int>();
                Transform top = body.GetBoneTransform(isLeft ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
                for (int i = 0; i < skin.bones.Length; i++) if (skin.bones[i].IsChildOf(top)) arm.Add(i);
                float Of(BoneWeight w) => (arm.Contains(w.boneIndex0) ? w.weight0 : 0f) + (arm.Contains(w.boneIndex1) ? w.weight1 : 0f) + (arm.Contains(w.boneIndex2) ? w.weight2 : 0f) + (arm.Contains(w.boneIndex3) ? w.weight3 : 0f);
                var map = new Dictionary<int, int>(); var kept = new List<int>();
                for (int t = 0; t < all.Length; t += 3)
                {
                    if (Of(weights[all[t]]) < 0.6f || Of(weights[all[t + 1]]) < 0.6f || Of(weights[all[t + 2]]) < 0.6f) continue;
                    for (int k = 0; k < 3; k++)
                    {
                        if (!map.TryGetValue(all[t + k], out int index)) map[all[t + k]] = index = map.Count;
                        kept.Add(index);
                    }
                }
                int[] from = map.OrderBy(p => p.Value).Select(p => p.Key).ToArray();
                var mesh = new Mesh { name = $"Glove {(isLeft ? "left" : "right")}" };
                mesh.vertices = from.Select(i => place.MultiplyPoint3x4(points[i])).ToArray();
                mesh.normals = from.Select(i => place.MultiplyVector(normals[i]).normalized).ToArray();
                mesh.tangents = from.Select(i => { Vector3 d = place.MultiplyVector(tangents[i]).normalized; return new Vector4(d.x, d.y, d.z, tangents[i].w); }).ToArray();
                mesh.uv = from.Select(i => uvs[i]).ToArray();
                mesh.triangles = kept.ToArray();
                mesh.RecalculateBounds();
                Debug.Log($"[Soldiers] {mesh.name}: {kept.Count / 3} triangles, from {mesh.bounds.min:0.00} to {mesh.bounds.max:0.00}");
                var item = new GameObject(mesh.name, typeof(MeshFilter), typeof(MeshRenderer));
                item.transform.SetParent(isLeft ? left : weapon, false);
                item.GetComponent<MeshFilter>().sharedMesh = scenery.KeepPerson(mesh);
                item.GetComponent<MeshRenderer>().sharedMaterial = OperatorImport.Dress("Ally", "Body");
                item.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            Object.DestroyImmediate(baked);
            Object.DestroyImmediate(person.gameObject);
            return true;
        }
    }
}
