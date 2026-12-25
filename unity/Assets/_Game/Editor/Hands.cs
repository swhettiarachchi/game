using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The player's own hands: the real gloves and sleeves of the allied soldier, taken from his aiming pose and written into the space of the rifle.
    /// So the player sees the same arms that the squad has.
    /// </summary>
    public static class Hands
    {
        /// <summary>False when the Mixamo files are missing. Then the simple gloves in Gear are used.</summary>
        public static bool Build(Scenery scenery, Transform weapon, Transform left)
        {
            if (!SoldierImport.Ready) return false;
            GameObject person = Soldiers.Bare("Ally", "idle aiming", 0.10f);
            var body = person.GetComponent<Animator>();
            Transform Bone(HumanBodyBones bone) => body.GetBoneTransform(bone);
            var (at, turn) = Soldiers.RifleBetween(Bone(HumanBodyBones.RightHand), Bone(HumanBodyBones.LeftHand), Bone(HumanBodyBones.RightMiddleProximal), Bone(HumanBodyBones.LeftMiddleProximal));
            Matrix4x4 toRifle = Matrix4x4.TRS(at, turn, Vector3.one).inverse;
            foreach (SkinnedMeshRenderer skin in person.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                var baked = new Mesh();
                skin.BakeMesh(baked, true);
                Matrix4x4 place = toRifle * skin.localToWorldMatrix;
                Vector3[] points = baked.vertices, normals = baked.normals;
                Vector2[] uvs = skin.sharedMesh.uv;
                BoneWeight[] weights = skin.sharedMesh.boneWeights;
                foreach (bool isLeft in new[] { true, false })
                {
                    var arm = new HashSet<int>();
                    Transform top = Bone(isLeft ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm);
                    for (int i = 0; i < skin.bones.Length; i++) if (skin.bones[i].IsChildOf(top)) arm.Add(i);
                    float Of(BoneWeight w) => (arm.Contains(w.boneIndex0) ? w.weight0 : 0f) + (arm.Contains(w.boneIndex1) ? w.weight1 : 0f) + (arm.Contains(w.boneIndex2) ? w.weight2 : 0f) + (arm.Contains(w.boneIndex3) ? w.weight3 : 0f);
                    for (int part = 0; part < skin.sharedMesh.subMeshCount; part++)
                    {
                        int[] all = skin.sharedMesh.GetTriangles(part);
                        var map = new Dictionary<int, int>();
                        var kept = new List<int>();
                        for (int t = 0; t < all.Length; t += 3)
                        {
                            if (Of(weights[all[t]]) < 0.55f || Of(weights[all[t + 1]]) < 0.55f || Of(weights[all[t + 2]]) < 0.55f) continue;
                            for (int k = 0; k < 3; k++)
                            {
                                if (!map.TryGetValue(all[t + k], out int index)) map[all[t + k]] = index = map.Count;
                                kept.Add(index);
                            }
                        }
                        if (kept.Count < 60) continue;
                        int[] from = map.OrderBy(p => p.Value).Select(p => p.Key).ToArray();
                        var mesh = new Mesh { name = $"Glove {(isLeft ? "left" : "right")} {part}" };
                        mesh.vertices = from.Select(i => place.MultiplyPoint3x4(points[i])).ToArray();
                        mesh.normals = from.Select(i => place.MultiplyVector(normals[i]).normalized).ToArray();
                        mesh.uv = from.Select(i => uvs[i]).ToArray();
                        mesh.triangles = kept.ToArray();
                        mesh.RecalculateBounds();
                        Debug.Log($"[Soldiers] {mesh.name}: {kept.Count / 3} triangles, from {mesh.bounds.min:0.00} to {mesh.bounds.max:0.00}");
                        var item = new GameObject(mesh.name);
                        item.transform.SetParent(isLeft ? left : weapon, false);
                        item.AddComponent<MeshFilter>().sharedMesh = scenery.KeepPerson(mesh);
                        var renderer = item.AddComponent<MeshRenderer>();
                        renderer.sharedMaterial = Cloth(skin.sharedMaterials[part].name);
                        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    }
                }
                Object.DestroyImmediate(baked);
            }
            Object.DestroyImmediate(person);
            return true;
        }

        static Material Cloth(string set)
        {
            var worn = AssetDatabase.LoadAssetAtPath<Material>($"{SoldierImport.Folder}/Ally {set}.mat") ?? throw new System.InvalidOperationException($"No material for {set}");
            Material m = ArtMaterials.Asset($"Hands {set}", "SilentRadar/Hands");
            var (map, relief) = MaterialPictures.Get("Cloth");
            m.SetTexture("_BaseMap", worn.GetTexture("_BaseMap"));
            m.SetTexture("_BumpMap", worn.GetTexture("_BumpMap"));
            m.SetTexture("_Cloth", map);
            m.SetTexture("_ClothNormal", relief);
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}
