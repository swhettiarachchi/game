using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Game.EditorTools
{
    /// <summary>
    /// The soldier from Fab (Quantum Assets): body, arms and rifle from one maker. The files are not in Git (licence).
    /// tools/pack-fighter.ps1 makes the maps. The pouches (a cross and the word MED) and the flag and text patches are left out.
    /// </summary>
    public static class FighterImport
    {
        public const string Folder = Scans.Folder + "/fighter";
        const string MeshPath = Folder + "/Light.asset";

        // Part in the file, its maps, most triangles for a soldier, most for the player's own body (0 = not drawn)
        static readonly (string part, string maps, int far, int own)[] Parts =
        {
            ("Head", "Head", 2800, 0), ("Eye", "Eyeball", 900, 0), ("Cap", "Cap", 900, 0), ("Bulletproof", "Vest", 7000, 0),
            ("Shirt_RolledUp", "Shirt", 4000, 9000), ("Quantum_Arms", "Arms", 3000, 6000), ("Jeans_Tactic", "Trousers", 4700, 0)
        };

        public static void Import()
        {
            AssetDatabase.Refresh();
            foreach (string name in new[] { "SKM_Character", "SM_Rifle" })
            {
                var importer = (ModelImporter)AssetImporter.GetAtPath($"{Folder}/{name}.fbx");
                bool person = name == "SKM_Character";
                importer.animationType = person ? ModelImporterAnimationType.Human : ModelImporterAnimationType.None;
                if (person) importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                importer.importAnimation = importer.importBlendShapes = importer.importCameras = importer.importLights = false;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.maxBonesPerVertex = 4;
                importer.SaveAndReimport();
                if (person) StraightenRest(importer);
            }
            foreach (string maps in Parts.Select(p => p.maps).Append("Rifle")) Material(maps);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/SKM_Character.fbx");
            AssetDatabase.DeleteAsset(MeshPath);
            AssetDatabase.CreateAsset(new Mesh { name = "Fighter" }, MeshPath);
            var skins = model.GetComponentsInChildren<SkinnedMeshRenderer>();
            foreach (var (part, _, far, own) in Parts)
            {
                Mesh from = skins.Single(s => s.name == part).sharedMesh;
                Keep(from, far, part + " far");
                if (own > 0) Keep(part.StartsWith("Shirt") ? Sleeves(from, skins.Single(s => s.name == part).bones) : from, own, part + " own");
            }
            Mesh rifle = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/SM_Rifle.fbx").GetComponentInChildren<MeshFilter>().sharedMesh;
            Keep(rifle, 4000, "Rifle far"); Keep(rifle, 15000, "Rifle own");
            // Where is the muzzle? The thin end of the longest side.
            foreach (var slice in rifle.vertices.GroupBy(v => Mathf.FloorToInt(v.z / 0.06f)).OrderBy(g => g.Key)) Debug.Log($"[Fighter] rifle z {slice.Key * 0.06f:0.00}: x {slice.Min(v => v.x):0.000}..{slice.Max(v => v.x):0.000} y {slice.Min(v => v.y):0.000}..{slice.Max(v => v.y):0.000}");
            AssetDatabase.SaveAssets();

            // The player sees only his sleeves: the rest of the shirt would stand before the camera
            static Mesh Sleeves(Mesh from, Transform[] bones)
            {
                Mesh cut = UnityEngine.Object.Instantiate(from);
                BoneWeight[] w = from.boneWeights; int[] f = from.triangles;
                bool Arm(int i) => bones[w[i].boneIndex0].name.Contains("arm_");
                cut.subMeshCount = 1;
                cut.triangles = Enumerable.Range(0, f.Length / 3).Where(t => Arm(f[t * 3]) && Arm(f[t * 3 + 1]) && Arm(f[t * 3 + 2])).SelectMany(t => new[] { f[t * 3], f[t * 3 + 1], f[t * 3 + 2] }).ToArray();
                return cut;
            }

            void Keep(Mesh from, int most, string name)
            {
                Mesh light = SoldierSkins.LightTo(from, most, name);
                AssetDatabase.AddObjectToAsset(light, MeshPath);
                Debug.Log($"[Fighter] {name}: {light.triangles.Length / 3} triangles");
            }
        }

        /// <summary>Unity reads every move from a T-pose. This body rests with hanging arms and open legs, so the rest pose is written again with straight limbs.</summary>
        static void StraightenRest(ModelImporter importer)
        {
            var body = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(importer.assetPath));
            body.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var animator = body.GetComponent<Animator>();
            Debug.Log("[Fighter] skeleton: " + string.Join(", ", new[] { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.Neck, HumanBodyBones.Head, HumanBodyBones.LeftToes }.Select(b => $"{b}={(animator.GetBoneTransform(b) == null ? "none" : animator.GetBoneTransform(b).name)}")));
            void Point(HumanBodyBones from, HumanBodyBones to, Vector3 way)
            {
                Transform a = animator.GetBoneTransform(from), b = animator.GetBoneTransform(to);
                Debug.Log($"[Fighter] rest {from}: turned {Vector3.Angle(b.position - a.position, way):0} degrees");
                a.rotation = Quaternion.FromToRotation(b.position - a.position, way) * a.rotation;
            }
            foreach (bool left in new[] { true, false })
            {
                HumanBodyBones B(string n) => (HumanBodyBones)Enum.Parse(typeof(HumanBodyBones), (left ? "Left" : "Right") + n);
                Vector3 side = left ? Vector3.left : Vector3.right;
                Point(B("UpperArm"), B("LowerArm"), side); Point(B("LowerArm"), B("Hand"), side); Point(B("Hand"), B("MiddleProximal"), side);
                Quaternion foot = animator.GetBoneTransform(B("Foot")).rotation;
                Point(B("UpperLeg"), B("LowerLeg"), Vector3.down); Point(B("LowerLeg"), B("Foot"), Vector3.down);
                animator.GetBoneTransform(B("Foot")).rotation = foot;
            }
            HumanDescription description = importer.humanDescription;
            var now = body.GetComponentsInChildren<Transform>().GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
            for (int i = 0; i < description.skeleton.Length; i++)
                if (now.TryGetValue(description.skeleton[i].name, out Transform t) && t != body.transform) { description.skeleton[i].rotation = t.localRotation; description.skeleton[i].position = t.localPosition; }
            importer.humanDescription = description;
            UnityEngine.Object.DestroyImmediate(body);
            importer.SaveAndReimport();
            Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(importer.assetPath).OfType<Avatar>().First();
            if (!avatar.isHuman || !avatar.isValid) throw new InvalidOperationException("The straightened skeleton is not valid");
        }

        static float Lean(Animator a)
        {
            Vector3 P(HumanBodyBones b) => a.GetBoneTransform(b).position;
            Vector3 up = P(HumanBodyBones.Head) - (P(HumanBodyBones.LeftFoot) + P(HumanBodyBones.RightFoot)) * 0.5f;
            return Mathf.Atan2(up.z, up.y) * Mathf.Rad2Deg;
        }

        static Material Material(string maps)
        {
            string path = $"{Folder}/{maps}.mat";
            foreach (string kind in new[] { "colour", "relief", "mask" })
            {
                var t = (TextureImporter)AssetImporter.GetAtPath($"{Folder}/{maps} {kind}.png");
                t.textureType = kind == "relief" ? TextureImporterType.NormalMap : TextureImporterType.Default;
                t.sRGBTexture = kind == "colour"; t.mipmapEnabled = true; t.anisoLevel = 4; t.maxTextureSize = 2048;
                t.SetPlatformTextureSettings(new TextureImporterPlatformSettings { name = "Android", overridden = true, maxTextureSize = 2048, format = TextureImporterFormat.ASTC_6x6 });
                t.SaveAndReimport();
            }
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) AssetDatabase.CreateAsset(m = new Material(Shader.Find("SilentRadar/Scanned")), path);
            m.SetTexture("_BaseMap", Load("colour")); m.SetTexture("_BumpMap", Load("relief")); m.SetTexture("_MaskMap", Load("mask"));
            m.SetFloat("_Tile", 0f); m.SetFloat("_Snow", 0f); m.SetFloat("_Damp", 0f);
            // Combat uniform of Aurora Unit: dark grey cloth, grey vest
            var (tint, fade) = maps switch
            {
                "Shirt" => (new Color(0.42f, 0.43f, 0.45f), 0.8f), "Trousers" => (new Color(0.62f, 0.63f, 0.66f), 0.7f), "Vest" => (new Color(0.80f, 0.82f, 0.86f), 0.65f),
                "Cap" => (new Color(0.45f, 0.46f, 0.49f), 0.8f), "Holster" => (new Color(0.75f, 0.77f, 0.80f), 0.7f), "Rifle" => (new Color(0.72f, 0.73f, 0.75f), 0.75f), _ => (Color.white, 0f)
            };
            m.SetColor("_Tint", tint); m.SetFloat("_Fade", fade); m.SetFloat("_Dull", maps == "Rifle" ? 0.6f : 0f);
            EditorUtility.SetDirty(m);
            return m;
            Texture2D Load(string kind) => AssetDatabase.LoadAssetAtPath<Texture2D>($"{Folder}/{maps} {kind}.png");
        }

        /// <summary>A soldier standing in one moment of a motion-captured move, with his rifle. Own = only the arms and sleeves the player sees of himself.</summary>
        public static Transform Stand(string move, float moment, bool own)
        {
            var person = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/SKM_Character.fbx"));
            person.name = own ? "Player body" : "Soldier";
            person.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var animator = person.GetComponent<Animator>();
            animator.applyRootMotion = false; // or the lean of the whole body is lost
            Mesh[] light = AssetDatabase.LoadAllAssetsAtPath(MeshPath).OfType<Mesh>().ToArray();
            string which = own ? " own" : " far";
            foreach (SkinnedMeshRenderer skin in person.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                var (part, maps, _, _) = Parts.FirstOrDefault(p => p.part == skin.name);
                Mesh mesh = part == null ? null : light.FirstOrDefault(l => l.name == part + which);
                if (mesh == null) { UnityEngine.Object.DestroyImmediate(skin.gameObject); continue; }
                skin.sharedMesh = mesh;
                var material = AssetDatabase.LoadAssetAtPath<Material>($"{Folder}/{maps}.mat");
                skin.sharedMaterials = Enumerable.Repeat(material, mesh.subMeshCount).ToArray();
                skin.updateWhenOffscreen = true;
            }
            Soldiers.Pose(person, move, moment);
            // Close the fingers
            var handler = new HumanPoseHandler(animator.avatar, person.transform);
            var pose = new HumanPose();
            handler.GetHumanPose(ref pose);
            for (int i = 0; i < pose.muscles.Length; i++)
            {
                string muscle = HumanTrait.MuscleName[i];
                bool finger = muscle.Contains("Index") || muscle.Contains("Middle") || muscle.Contains("Ring") || muscle.Contains("Little");
                if (finger && muscle.EndsWith("Stretched")) pose.muscles[i] = muscle.StartsWith("Left") ? (muscle.Contains(" 1 ") ? -0.1f : -0.45f) : muscle.Contains("Index") ? -0.05f : -0.70f;
                if (finger && muscle.EndsWith("Spread")) pose.muscles[i] = -0.3f;
                if (muscle.Contains("Thumb") && muscle.EndsWith("Stretched")) pose.muscles[i] = muscle.StartsWith("Left") ? 0f : -0.2f;
            }
            handler.SetHumanPose(ref pose);
            handler.Dispose();
            // Hips and legs stand exactly like the person the move was recorded with, then the soles are put on the ground
            GameObject other = Soldiers.Bare("Ally", move, moment);
            var recorded = other.GetComponent<Animator>();
            float before = Lean(animator);
            Quaternion Trunk(Animator x)
            {
                Vector3 P(HumanBodyBones b) => x.GetBoneTransform(b).position;
                Vector3 up = P(HumanBodyBones.Neck) - P(HumanBodyBones.Hips);
                return Quaternion.LookRotation(Vector3.Cross(P(HumanBodyBones.RightUpperLeg) - P(HumanBodyBones.LeftUpperLeg), up), up);
            }
            Quaternion look = animator.GetBoneTransform(HumanBodyBones.Head).rotation;
            Transform hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            hips.rotation = Trunk(recorded) * Quaternion.Inverse(Trunk(animator)) * hips.rotation;
            animator.GetBoneTransform(HumanBodyBones.Head).rotation = look;
            foreach (string side in new[] { "Left", "Right" })
                foreach (var (from, to) in new[] { ("UpperLeg", "LowerLeg"), ("LowerLeg", "Foot"), ("Foot", "Toes") })
                {
                    HumanBodyBones p = Enum.Parse<HumanBodyBones>(side + from), q = Enum.Parse<HumanBodyBones>(side + to);
                    Transform bone = animator.GetBoneTransform(p);
                    bone.rotation = Quaternion.FromToRotation(animator.GetBoneTransform(q).position - bone.position, recorded.GetBoneTransform(q).position - recorded.GetBoneTransform(p).position) * bone.rotation;
                }
            Debug.Log($"[Fighter] {person.name}: leaned {before:0.0} degrees, now {Lean(animator):0.0}, recorded {Lean(recorded):0.0}");
            UnityEngine.Object.DestroyImmediate(other);
            SkinnedMeshRenderer trousers = person.GetComponentsInChildren<SkinnedMeshRenderer>().FirstOrDefault(r => r.name == "Jeans_Tactic");
            if (trousers != null)
            {
                var baked = new Mesh(); trousers.BakeMesh(baked, true);
                float sole = baked.vertices.Min(v => trousers.transform.TransformPoint(v).y);
                hips.position += Vector3.down * sole;
                Debug.Log($"[Fighter] soles were {sole:0.000} m above the ground");
                UnityEngine.Object.DestroyImmediate(baked);
            }
            Transform Bone(HumanBodyBones b) => animator.GetBoneTransform(b);
            var rifle = new GameObject("Rifle", typeof(MeshFilter), typeof(MeshRenderer)).transform;
            rifle.GetComponent<MeshFilter>().sharedMesh = light.First(l => l.name == "Rifle" + which);
            rifle.GetComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/Rifle.mat");
            Vector3 right = Vector3.Lerp(Bone(HumanBodyBones.RightHand).position, Bone(HumanBodyBones.RightMiddleProximal).position, 0.75f), left = Vector3.Lerp(Bone(HumanBodyBones.LeftHand).position, Bone(HumanBodyBones.LeftMiddleProximal).position, 0.75f);
            Vector3 grip = new Vector3(0f, 0.02f, -0.03f), front = new Vector3(0f, 0.10f, 0.27f);
            Quaternion aim = Quaternion.LookRotation(left - right, Vector3.up) * Quaternion.Inverse(Quaternion.LookRotation(front - grip, Vector3.up));
            Vector3 ahead = Vector3.ProjectOnPlane(aim * Vector3.forward, Vector3.up).normalized;
            aim = Quaternion.LookRotation(ahead + Vector3.down * 0.06f, Vector3.up);
            rifle.SetPositionAndRotation(right - aim * grip, aim);
            // The left hand lies under the guard, palm up, fingers across
            Vector3 fingers = (rifle.forward * 0.5f + rifle.right * 0.8f + rifle.up * 0.25f).normalized, palm = Vector3.ProjectOnPlane(rifle.up + rifle.right * 0.35f, fingers).normalized;
            Transform hand = Bone(HumanBodyBones.LeftHand);
            Reach(Bone(HumanBodyBones.LeftUpperArm), Bone(HumanBodyBones.LeftLowerArm), hand, rifle.TransformPoint(new Vector3(0f, 0.104f, 0.33f)) - fingers * 0.036f - palm * 0.040f);
            Vector3 wrist = hand.position, index = Bone(HumanBodyBones.LeftIndexProximal).position - wrist, little = Bone(HumanBodyBones.LeftLittleProximal).position - wrist;
            hand.rotation = Quaternion.LookRotation(fingers, palm) * Quaternion.Inverse(Quaternion.LookRotation(index + little, Vector3.Cross(index, little))) * hand.rotation;
            Hinge(animator, "Left", "l"); Hinge(animator, "Right", "r");
            Soldiers.Remember(person);
            rifle.SetParent(Bone(HumanBodyBones.RightHand), true);
            Debug.Log($"[Fighter] {person.name}: hands {Vector3.Distance(left, right):0.00} m apart, head at {Bone(HumanBodyBones.Head).position:0.00}, rifle at {rifle.position:0.00} looking {rifle.forward:0.00}");
            if (own) Stretched(person.GetComponentsInChildren<SkinnedMeshRenderer>().First(r => r.name == "Shirt_RolledUp"));
            return person.transform;
        }

        /// <summary>Says which bones pull the cloth apart: edges much longer than at rest.</summary>
        static void Stretched(SkinnedMeshRenderer skin)
        {
            Mesh rest = skin.sharedMesh; var now = new Mesh(); skin.BakeMesh(now, true);
            Vector3[] a = rest.vertices, b = now.vertices; int[] f = rest.triangles; BoneWeight[] w = rest.boneWeights;
            // Rest and baked pictures may differ in unit, so compare with the usual change
            var change = Enumerable.Range(0, f.Length).Select(i => (from: f[i], to: f[i % 3 == 2 ? i - 2 : i + 1])).Select(e => (e.from, e.to, times: Vector3.Distance(b[e.from], b[e.to]) / Mathf.Max(1e-6f, Vector3.Distance(a[e.from], a[e.to])))).ToArray();
            float usual = change.OrderBy(c => c.times).ElementAt(change.Length / 2).times;
            var bad = change.Where(c => c.times > usual * 2.5f).ToArray();
            string Bones(int i) => $"{skin.bones[w[i].boneIndex0].name} {w[i].weight0:0.00} {skin.bones[w[i].boneIndex1].name} {w[i].weight1:0.00} {skin.bones[w[i].boneIndex2].name} {w[i].weight2:0.00}";
            Debug.Log($"[Stretch] {bad.Length} of {change.Length} edges");
            foreach (var c in bad.OrderByDescending(c => c.times).Take(14)) Debug.Log($"[Stretch] {c.times / usual:0.0}x: {Bones(c.from)} | {Bones(c.to)}");
            foreach (string n in new[] { "lowerarm_correctiveRoot_l", "upperarm_correctiveRoot_l", "lowerarm_bck_l", "upperarm_twist_01_l", "upperarm_twist_02_l", "upperarm_bicep_l", "lowerarm_twist_01_l", "lowerarm_twist_02_l", "wrist_inner_l" })
                Debug.Log($"[Stretch] {n} hangs on {skin.bones.FirstOrDefault(t => t.name == n)?.parent.name}");
            UnityEngine.Object.DestroyImmediate(now);
        }

        /// <summary>A real elbow only bends. Takes the roll out of the elbow and spreads it along the forearm; elbow and hand stay where they are.</summary>
        static void Hinge(Animator animator, string side, string end)
        {
            Transform Now(string n) => animator.GetBoneTransform(Enum.Parse<HumanBodyBones>(side + n));
            Transform upper = Now("UpperArm"), lower = Now("LowerArm"), hand = Now("Hand");
            var still = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/SKM_Character.fbx").GetComponentsInChildren<Transform>();
            Transform Rest(string n) => still.First(t => t.name == n + "_" + end);
            Transform u = Rest("upperarm"), l = Rest("lowerarm"), h = Rest("hand");
            Vector3 restUp = l.position - u.position, restLow = h.position - l.position, restAxis = Vector3.Cross(restUp, restLow);
            Vector3 up = lower.position - upper.position, low = hand.position - lower.position, axis = Vector3.Cross(up, low);
            Quaternion held = hand.rotation;
            upper.rotation = Quaternion.LookRotation(up, axis) * Quaternion.Inverse(Quaternion.LookRotation(restUp, restAxis)) * u.rotation;
            lower.rotation = Quaternion.LookRotation(low, axis) * Quaternion.Inverse(Quaternion.LookRotation(restLow, restAxis)) * l.rotation;
            hand.rotation = held;
            // How far the hand is rolled around the forearm, compared with rest
            Quaternion straight = lower.rotation * Quaternion.Inverse(l.rotation) * h.rotation;
            Vector3 way = low.normalized, across = Vector3.ProjectOnPlane(straight * Vector3.up, way);
            if (across.sqrMagnitude < 0.1f) across = Vector3.ProjectOnPlane(straight * Vector3.right, way);
            Vector3 mark = Quaternion.Inverse(straight) * across;
            float roll = Vector3.SignedAngle(across, Vector3.ProjectOnPlane(held * mark, way), way);
            foreach (Transform t in lower.GetComponentsInChildren<Transform>())
                if (t.name == "lowerarm_twist_01_" + end || t.name == "lowerarm_twist_02_" + end)
                    t.rotation = Quaternion.AngleAxis(roll * (t.name.Contains("_01_") ? 0.75f : 0.35f), way) * t.rotation;
            Debug.Log($"[Fighter] {side} hand rolled {roll:0} degrees");
        }

        /// <summary>Turns shoulder and elbow so the hand arrives at the target. The elbow stays on its side.</summary>
        static void Reach(Transform shoulder, Transform elbow, Transform hand, Vector3 target)
        {
            float a = Vector3.Distance(shoulder.position, elbow.position), b = Vector3.Distance(elbow.position, hand.position);
            Vector3 way = target - shoulder.position; float far = Mathf.Min(way.magnitude, (a + b) * 0.995f);
            Vector3 side = Vector3.ProjectOnPlane(elbow.position - shoulder.position, way).normalized;
            float along = (a * a - b * b + far * far) / (2f * far), off = Mathf.Sqrt(Mathf.Max(0f, a * a - along * along));
            Vector3 bend = shoulder.position + way.normalized * along + side * off;
            shoulder.rotation = Quaternion.FromToRotation(elbow.position - shoulder.position, bend - shoulder.position) * shoulder.rotation;
            elbow.rotation = Quaternion.FromToRotation(hand.position - elbow.position, target - elbow.position) * elbow.rotation;
        }
    }
}
