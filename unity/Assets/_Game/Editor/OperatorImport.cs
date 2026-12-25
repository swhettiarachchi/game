using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// The soldier from Fab (SpatialNeglect, CC-BY): helmet, night goggles, face cover, plate carrier, gloves, boots, on the Mixamo skeleton.
    /// Unity cannot read glTF by itself, so the body is read here and saved as a prefab with a human avatar.
    /// tools/pack-operator.ps1 makes the maps. The gun in the file copies a real one and is left out.
    /// </summary>
    public static class OperatorImport
    {
        public const string Folder = Scans.Folder + "/operator", PrefabPath = Folder + "/Operator.prefab";
        const string Library = Folder + "/Operator.asset", Source = "../Downloads_Fab/Fab/operator/";
        /// <summary>Most triangles of body and head gear for: close, middle, far.</summary>
        static readonly (int body, int head)[] Levels = { (12000, 21000), (6000, 6000), (1800, 1300) };

        [Serializable] class Gltf { public Access[] accessors; public View[] bufferViews; public Node[] nodes; public Skin[] skins; public Shape[] meshes; }
        [Serializable] class Access { public int bufferView, byteOffset, componentType, count; public string type; }
        [Serializable] class View { public int byteOffset, byteStride; }
        [Serializable] class Node { public string name; public int[] children; public int mesh = -1, skin = -1; public float[] matrix, translation, rotation, scale; }
        [Serializable] class Skin { public int inverseBindMatrices; public int[] joints; }
        [Serializable] class Shape { public Part[] primitives; }
        [Serializable] class Part { public Points attributes; public int indices; }
        [Serializable] class Points { public int POSITION, NORMAL, TANGENT = -1, TEXCOORD_0, JOINTS_0, WEIGHTS_0; }

        static Gltf file; static byte[] data;

        static float[] Read(int index, out int width)
        {
            Access a = file.accessors[index]; View v = file.bufferViews[a.bufferView];
            width = a.type switch { "SCALAR" => 1, "VEC2" => 2, "VEC3" => 3, "VEC4" => 4, "MAT4" => 16, _ => throw new InvalidOperationException(a.type) };
            int size = a.componentType switch { 5126 => 4, 5125 => 4, 5123 => 2, 5121 => 1, _ => throw new InvalidOperationException($"number type {a.componentType}") };
            int stride = v.byteStride > 0 ? v.byteStride : size * width;
            var result = new float[a.count * width];
            for (int i = 0; i < a.count; i++)
                for (int k = 0; k < width; k++)
                {
                    int at = v.byteOffset + a.byteOffset + i * stride + k * size;
                    result[i * width + k] = a.componentType switch { 5126 => BitConverter.ToSingle(data, at), 5125 => BitConverter.ToUInt32(data, at), 5123 => BitConverter.ToUInt16(data, at), _ => data[at] };
                }
            return result;
        }

        static string Clean(string name) => System.Text.RegularExpressions.Regex.Replace(name, @"_\d+$", "");

        public static void Import()
        {
            Directory.CreateDirectory(Folder);
            foreach (string map in Directory.GetFiles(Path.Combine(Application.dataPath, "..", Source, "packed"), "*.png")) File.Copy(map, Path.Combine(Folder, Path.GetFileName(map)), true);
            AssetDatabase.Refresh();
            file = JsonUtility.FromJson<Gltf>(File.ReadAllText(Path.Combine(Application.dataPath, "..", Source, "scene.gltf")));
            data = File.ReadAllBytes(Path.Combine(Application.dataPath, "..", Source, "scene.bin"));

            // Bones stand where the skin was bound to them. Mirrored in x, because glTF counts the other way round.
            var bound = new Dictionary<string, Matrix4x4>();
            foreach (Skin skin in file.skins)
            {
                float[] m = Read(skin.inverseBindMatrices, out _);
                for (int j = 0; j < skin.joints.Length; j++)
                {
                    var inverse = new Matrix4x4();
                    for (int c = 0; c < 4; c++) for (int r = 0; r < 4; r++) inverse[r, c] = m[j * 16 + c * 4 + r];
                    Matrix4x4 flip = Matrix4x4.Scale(new Vector3(-1f, 1f, 1f));
                    bound.TryAdd(Clean(file.nodes[skin.joints[j]].name), flip * inverse.inverse * flip);
                }
            }
            var parent = new Dictionary<string, string>();
            foreach (Node n in file.nodes) foreach (int c in n.children ?? Array.Empty<int>()) parent[Clean(file.nodes[c].name)] = Clean(n.name);

            var person = new GameObject("Operator");
            var skeleton = new GameObject("Skeleton").transform; skeleton.SetParent(person.transform, false);
            var bones = new Dictionary<string, Transform>();
            Transform Bone(string name)
            {
                if (bones.TryGetValue(name, out Transform known)) return known;
                Transform above = parent.TryGetValue(name, out string up) && bound.ContainsKey(up) ? Bone(up) : skeleton;
                var bone = new GameObject(name).transform;
                bone.SetParent(above, false);
                Matrix4x4 at = bound[name];
                bone.SetPositionAndRotation(at.GetColumn(3), Quaternion.LookRotation(at.GetColumn(2), at.GetColumn(1)));
                return bones[name] = bone;
            }
            foreach (string name in bound.Keys.ToArray()) Bone(name);
            Debug.Log($"[Operator] {bones.Count} bones; hips at {bones["mixamorig:Hips"].position}, head {bones["mixamorig:Head"].position}, left hand {bones["mixamorig:LeftHand"].position}, bone size {bound["mixamorig:Hips"].lossyScale}");

            // T-pose for the avatar: arms level, legs straight. Boots stay flat.
            void Point(string from, string to, Vector3 way) { Transform a = bones["mixamorig:" + from], b = bones["mixamorig:" + to]; float off = Vector3.Angle(b.position - a.position, way); a.rotation = Quaternion.FromToRotation(b.position - a.position, way) * a.rotation; if (off > 8f) Debug.Log($"[Operator] {from} turned {off:0} degrees to the T-pose"); }
            foreach (string s in new[] { "Left", "Right" })
            {
                Vector3 side = s == "Left" ? Vector3.left : Vector3.right;
                Point(s + "Arm", s + "ForeArm", side); Point(s + "ForeArm", s + "Hand", side); Point(s + "Hand", s + "HandMiddle1", side);
                Quaternion foot = bones[$"mixamorig:{s}Foot"].rotation;
                Point(s + "UpLeg", s + "Leg", Vector3.down); Point(s + "Leg", s + "Foot", Vector3.down);
                bones[$"mixamorig:{s}Foot"].rotation = foot;
            }
            string[] human = HumanTrait.BoneName;
            var pairs = new Dictionary<string, string> { ["Hips"] = "Hips", ["Spine"] = "Spine", ["Chest"] = "Spine1", ["UpperChest"] = "Spine2", ["Neck"] = "Neck", ["Head"] = "Head" };
            foreach (string s in new[] { "Left", "Right" })
            {
                foreach (var (a, b) in new[] { ("Shoulder", "Shoulder"), ("UpperArm", "Arm"), ("LowerArm", "ForeArm"), ("Hand", "Hand"), ("UpperLeg", "UpLeg"), ("LowerLeg", "Leg"), ("Foot", "Foot"), ("Toes", "ToeBase") }) pairs[s + a] = s + b;
                foreach (var (a, b) in new[] { ("Thumb", "Thumb"), ("Index", "Index"), ("Middle", "Middle"), ("Ring", "Ring"), ("Little", "Pinky") })
                    foreach (var (c, d) in new[] { ("Proximal", 1), ("Intermediate", 2), ("Distal", 3) }) pairs[$"{s} {a} {c}"] = $"{s}Hand{b}{d}";
            }
            string Plain(string n) => n.StartsWith("Left ") || n.StartsWith("Right ") ? n : n.Replace(" ", "");
            var description = new HumanDescription
            {
                human = human.Where(h => pairs.TryGetValue(Plain(h), out string b) && bones.ContainsKey("mixamorig:" + b)).Select(h => new HumanBone { humanName = h, boneName = "mixamorig:" + pairs[Plain(h)], limit = new HumanLimit { useDefaultValues = true } }).ToArray(),
                skeleton = person.GetComponentsInChildren<Transform>().Select(t => new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale }).ToArray(),
                upperArmTwist = 0.5f, lowerArmTwist = 0.5f, upperLegTwist = 0.5f, lowerLegTwist = 0.5f, armStretch = 0.05f, legStretch = 0.05f, feetSpacing = 0f, hasTranslationDoF = false
            };
            Avatar avatar = AvatarBuilder.BuildHumanAvatar(person, description);
            avatar.name = "Operator avatar";
            Debug.Log($"[Operator] avatar: {description.human.Length} of {pairs.Count} bones mapped, human {avatar.isHuman}, valid {avatar.isValid}");
            if (!avatar.isHuman || !avatar.isValid) throw new InvalidOperationException("The skeleton is not a valid human");

            AssetDatabase.DeleteAsset(Library);
            AssetDatabase.CreateAsset(avatar, Library);
            var animator = person.AddComponent<Animator>(); animator.avatar = avatar; animator.applyRootMotion = false;
            var shoulders = new[] { "Left", "Right" }.Select(x => ((Vector3)bound[$"mixamorig:{x}Arm"].GetColumn(3), (Vector3)bound[$"mixamorig:{x}ForeArm"].GetColumn(3))).ToArray();
            Mesh cloth = null;
            foreach (Node n in file.nodes.Where(n => n.mesh >= 0 && n.skin >= 0))
            {
                string name = Clean(n.name) == "Object_6" || n.name == "Object_6" ? "Body" : n.name == "Object_7" ? "HeadGear" : null;
                if (name == null) continue; // lashes: too small to see on a phone
                Transform[] own = file.skins[n.skin].joints.Select(j => bones[Clean(file.nodes[j].name)]).ToArray();
                Mesh full = Shape3D(file.meshes[n.mesh].primitives[0], own.Select(b => (Matrix4x4)bound[b.name]).ToArray(), name);
                if (name == "Body") cloth = full; else WithoutTubes(full);
                for (int l = 0; l < Levels.Length; l++)
                {
                    int most = name == "Body" ? Levels[l].body : Levels[l].head;
                    Mesh mesh = SoldierSkins.LightTo(full, most, $"{name} {l}");
                    AssetDatabase.AddObjectToAsset(mesh, Library);
                    var skin = new GameObject($"{name} {l}").AddComponent<SkinnedMeshRenderer>();
                    skin.transform.SetParent(person.transform, false);
                    skin.bones = own; skin.rootBone = bones["mixamorig:Hips"]; skin.sharedMesh = mesh;
                                        skin.localBounds = new Bounds(Vector3.zero, Vector3.one * 2.6f);
                    skin.quality = l == 0 ? SkinQuality.Bone4 : SkinQuality.Bone2;
                    skin.gameObject.SetActive(l == 0);
                    Debug.Log($"[Operator] {name} {l}: {mesh.triangles.Length / 3} triangles");
                }
            }
            foreach (string side in new[] { "Ally", "Enemy" }) { Look(side, "Body", cloth, shoulders); Look(side, "HeadGear", null, null); }
            foreach (SkinnedMeshRenderer skin in person.GetComponentsInChildren<SkinnedMeshRenderer>(true)) skin.sharedMaterial = Dress("Ally", skin.name);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(person, PrefabPath);
            UnityEngine.Object.DestroyImmediate(person);
            AssetDatabase.SaveAssets();
            RifleModel.Import();
            SoldierMoves.Import(prefab);
        }

        /// <summary>The material of one part for Ally or Enemy.</summary>
        public static Material Dress(string side, string part) => AssetDatabase.LoadAssetAtPath<Material>($"{Folder}/{side} {part.Split(' ')[0]}.mat");

        /// <summary>The right eye in the space of the head bone.</summary>
        public static Vector3 Eye => AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath).GetComponentsInChildren<Transform>().First(t => t.name == "mixamorig:Head").InverseTransformPoint(new Vector3(0.055f, 1.690f, 0.078f));

        /// <summary>Takes the night tubes off the helmet: it is day, and they hang exactly where he looks through the sight.</summary>
        static void WithoutTubes(Mesh mesh)
        {
            Vector3[] v = mesh.vertices; int[] f = mesh.triangles;
            var root = Enumerable.Range(0, v.Length).ToArray();
            int Find(int i) { while (root[i] != i) i = root[i] = root[root[i]]; return i; }
            var at = new Dictionary<Vector3Int, int>();
            for (int i = 0; i < v.Length; i++) { Vector3Int key = Vector3Int.RoundToInt(v[i] * 5000f); if (at.TryGetValue(key, out int o)) root[Find(i)] = Find(o); else at[key] = i; }
            for (int i = 0; i < f.Length; i += 3) { root[Find(f[i])] = Find(f[i + 1]); root[Find(f[i + 1])] = Find(f[i + 2]); }
            var low = new Dictionary<int, (float y, float z)>();
            for (int i = 0; i < v.Length; i++) { int r = Find(i); low[r] = low.TryGetValue(r, out var l) ? (Mathf.Min(l.y, v[i].y), Mathf.Min(l.z, v[i].z)) : (v[i].y, v[i].z); }
            mesh.triangles = Enumerable.Range(0, f.Length / 3).Where(t => low[Find(f[t * 3])] is var l && !(l.y > 1.65f && l.z > 0.118f)).SelectMany(t => new[] { f[t * 3], f[t * 3 + 1], f[t * 3 + 2] }).ToArray();
            Debug.Log($"[Operator] night tubes off: {f.Length / 3} -> {mesh.triangles.Length / 3} triangles");
        }

        static Mesh Shape3D(Part part, Matrix4x4[] bind, string name)
        {
            float[] p = Read(part.attributes.POSITION, out _), n = Read(part.attributes.NORMAL, out _), u = Read(part.attributes.TEXCOORD_0, out _), j = Read(part.attributes.JOINTS_0, out _), w = Read(part.attributes.WEIGHTS_0, out _), f = Read(part.indices, out _);
            int count = p.Length / 3;
            var mesh = new Mesh { name = name };
            mesh.vertices = Enumerable.Range(0, count).Select(i => new Vector3(-p[i * 3], p[i * 3 + 1], p[i * 3 + 2])).ToArray();
            mesh.normals = Enumerable.Range(0, count).Select(i => new Vector3(-n[i * 3], n[i * 3 + 1], n[i * 3 + 2])).ToArray();
            mesh.uv = Enumerable.Range(0, count).Select(i => new Vector2(u[i * 2], 1f - u[i * 2 + 1])).ToArray();
            mesh.boneWeights = Enumerable.Range(0, count).Select(i =>
            {
                float sum = w[i * 4] + w[i * 4 + 1] + w[i * 4 + 2] + w[i * 4 + 3]; if (sum < 1e-5f) sum = 1f;
                return new BoneWeight { boneIndex0 = (int)j[i * 4], boneIndex1 = (int)j[i * 4 + 1], boneIndex2 = (int)j[i * 4 + 2], boneIndex3 = (int)j[i * 4 + 3], weight0 = w[i * 4] / sum, weight1 = w[i * 4 + 1] / sum, weight2 = w[i * 4 + 2] / sum, weight3 = w[i * 4 + 3] / sum };
            }).ToArray();
            mesh.triangles = Enumerable.Range(0, f.Length / 3).SelectMany(t => new[] { (int)f[t * 3], (int)f[t * 3 + 2], (int)f[t * 3 + 1] }).ToArray();
            // The bones were made without size, so the bind is made without size too
            mesh.bindposes = bind.Select(m => Matrix4x4.TRS(m.GetColumn(3), Quaternion.LookRotation(m.GetColumn(2), m.GetColumn(1)), Vector3.one).inverse).ToArray();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            Debug.Log($"[Operator] {name}: {f.Length / 3} triangles, size {mesh.bounds.size}, lowest {mesh.bounds.min.y:0.000}");
            return mesh;
        }

        /// <summary>
        /// Ally: winter grey with one thin red line on each upper sleeve. Enemy: dark uniform with two red bands. The red is dyed into the photographed cloth, so folds stay visible.
        /// </summary>
        static void Look(string side, string part, Mesh cloth, (Vector3 shoulder, Vector3 elbow)[] arms)
        {
            bool enemy = side == "Enemy";
            var picture = new Texture2D(2, 2); picture.LoadImage(File.ReadAllBytes($"{Folder}/{part} colour.png"));
            int w = picture.width, h = picture.height; Color32[] p = picture.GetPixels32();
            if (enemy) for (int i = 0; i < p.Length; i++) { float g = (p[i].r + p[i].g + p[i].b) / 3f; p[i] = new Color32(Dark(p[i].r, g), Dark(p[i].g, g), Dark(p[i].b, g * 1.03f), 255); }
            static byte Dark(byte c, float grey) => (byte)Mathf.Clamp(Mathf.Lerp(c, grey, 0.4f) * 0.42f + 5f, 0f, 255f);
            if (cloth != null)
            {
                Vector3[] v = cloth.vertices; Vector2[] uv = cloth.uv; int[] f = cloth.triangles; int dyed = 0;
                (float from, float to)[] bands = enemy ? new[] { (0.40f, 0.52f), (0.57f, 0.69f) } : new[] { (0.52f, 0.575f) };
                foreach (var (shoulder, elbow) in arms)
                {
                    Vector3 along = elbow - shoulder; float length = along.magnitude; along /= length;
                    float Part(Vector3 at) => Vector3.Dot(at - shoulder, along) / length;
                    float Off(Vector3 at) => Vector3.ProjectOnPlane(at - shoulder, along).magnitude;
                    for (int t = 0; t < f.Length; t += 3)
                    {
                        Vector3 a = v[f[t]], b = v[f[t + 1]], c = v[f[t + 2]];
                        if (Mathf.Max(Off(a), Off(b), Off(c)) > 0.13f || Mathf.Min(Part(a), Part(b), Part(c)) > 0.8f || Mathf.Max(Part(a), Part(b), Part(c)) < 0.3f) continue;
                        Vector2 A = uv[f[t]] * new Vector2(w, h), B = uv[f[t + 1]] * new Vector2(w, h), C = uv[f[t + 2]] * new Vector2(w, h);
                        float area = (B.x - A.x) * (C.y - A.y) - (C.x - A.x) * (B.y - A.y); if (Mathf.Abs(area) < 1e-4f) continue;
                        for (int y = Mathf.FloorToInt(Mathf.Min(A.y, B.y, C.y)) - 1; y <= Mathf.CeilToInt(Mathf.Max(A.y, B.y, C.y)) + 1; y++)
                            for (int x = Mathf.FloorToInt(Mathf.Min(A.x, B.x, C.x)) - 1; x <= Mathf.CeilToInt(Mathf.Max(A.x, B.x, C.x)) + 1; x++)
                            {
                                float qx = x + 0.5f, qy = y + 0.5f, kb = ((qx - A.x) * (C.y - A.y) - (C.x - A.x) * (qy - A.y)) / area, kc = ((B.x - A.x) * (qy - A.y) - (qx - A.x) * (B.y - A.y)) / area, ka = 1f - kb - kc;
                                if (ka < -0.04f || kb < -0.04f || kc < -0.04f) continue;
                                float d = Part(a * ka + b * kb + c * kc);
                                if (!bands.Any(r => d > r.from && d < r.to)) continue;
                                int i = Mathf.Clamp(y, 0, h - 1) * w + Mathf.Clamp(x, 0, w - 1);
                                float light = Mathf.Clamp((p[i].r + p[i].g + p[i].b) / 3f / (enemy ? 32f : 105f), 0.45f, 1.45f);
                                if (p[i].r > p[i].b * 2 && p[i].r > 60) continue; // dyed already
                                p[i] = new Color32((byte)Mathf.Min(255f, (enemy ? 96f : 118f) * light), (byte)(13f * light), (byte)(13f * light), 255); dyed++;
                            }
                    }
                }
                Debug.Log($"[Operator] {side}: {dyed} pixels of cloth dyed red");
            }
            picture.SetPixels32(p); picture.Apply();
            string colour = $"{Folder}/{side} {part} colour.png";
            File.WriteAllBytes(colour, picture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(picture);
            AssetDatabase.ImportAsset(colour);
            string path = $"{Folder}/{side} {part}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) AssetDatabase.CreateAsset(m = new Material(Shader.Find("SilentRadar/Scanned")), path);
            m.SetTexture("_BaseMap", Map(colour, "colour")); m.SetTexture("_BumpMap", Map($"{Folder}/{part} relief.png", "relief")); m.SetTexture("_MaskMap", Map($"{Folder}/{part} mask.png", "mask"));
            m.SetFloat("_Tile", 0f); m.SetFloat("_Snow", 0f); m.SetFloat("_Damp", 0f); m.SetFloat("_Fade", 0f); m.SetColor("_Tint", Color.white); m.SetFloat("_Dull", 0.15f);
            EditorUtility.SetDirty(m);

            static Texture2D Map(string at, string kind)
            {
                var t = (TextureImporter)AssetImporter.GetAtPath(at);
                t.textureType = kind == "relief" ? TextureImporterType.NormalMap : TextureImporterType.Default;
                t.sRGBTexture = kind == "colour"; t.mipmapEnabled = true; t.anisoLevel = 4; t.maxTextureSize = 2048;
                t.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = "Android", overridden = true, maxTextureSize = 2048, format = TextureImporterFormat.ASTC_6x6 });
                t.SaveAndReimport();
                return AssetDatabase.LoadAssetAtPath<Texture2D>(at);
            }
        }
    }
}
