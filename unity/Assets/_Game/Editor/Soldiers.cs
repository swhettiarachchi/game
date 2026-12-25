using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Game.EditorTools
{
    /// <summary>Dresses the two squads and stands them in the map: allied in light camouflage with packs, enemies dark with red arm bands.</summary>
    public static class Soldiers
    {
        public static readonly Vector3 AlliedAt = new Vector3(-6.5f, 0f, 17f), EnemyAt = new Vector3(-9f, 0f, 72f);

        /// <summary>The other enemies: group, move, moment, place, the way they face, and where a patrol walks to.</summary>
        static readonly (string group, string move, float time, Vector3 at, float facing, Vector3? patrol)[] Posts =
        {
            ("Gate guard", "idle aiming", 0.15f, new Vector3(-13f, 0f, 38.5f), 190f, new Vector3(-1f, 0f, 41f)),
            ("Gate guard", "idle aiming", 0.55f, new Vector3(-18.5f, 0f, 41f), 160f, null),
            ("Gate guard", "idle crouching aiming", 0.35f, new Vector3(-5.2f, 0f, 37.5f), 200f, null),

            ("Yard east", "idle aiming", 0.05f, new Vector3(11f, 0f, 55f), 200f, new Vector3(18f, 0f, 49f)),
            ("Yard east", "idle aiming", 0.65f, new Vector3(18f, 0f, 60f), 220f, null),
            ("Yard east", "idle crouching aiming", 0.25f, new Vector3(23.5f, 0f, 53f), 230f, null),
            ("Yard east", "idle aiming", 0.85f, new Vector3(10f, 0f, 71f), 190f, null),
            ("Yard east", "idle aiming", 0.45f, new Vector3(18f, 0f, 69f), 250f, new Vector3(27f, 0f, 67f)),
            ("Yard east", "idle crouching aiming", 0.75f, new Vector3(2f, 0f, 69f), 200f, null),

            // Come from behind when the player is deep in the yard
            ("Rear patrol", "idle aiming", 0.28f, new Vector3(31f, 0f, 39f), 300f, new Vector3(24f, 0f, 38f)),
            ("Rear patrol", "idle aiming", 0.48f, new Vector3(-30f, 0f, 38f), 60f, new Vector3(-24f, 0f, 38.5f)),
            ("Rear patrol", "idle aiming", 0.68f, new Vector3(12f, 0f, 38f), 0f, null),

            ("Ground floor", "idle aiming", 0.12f, new Vector3(-10f, 0f, 95f), 150f, new Vector3(4f, 0f, 95f)),
            ("Ground floor", "idle aiming", 0.52f, new Vector3(10f, 0f, 94f), 260f, null),
            ("Ground floor", "idle aiming", 0.32f, new Vector3(0f, 0f, 108f), 180f, null),
            ("Ground floor", "idle crouching aiming", 0.72f, new Vector3(-8f, 0f, 103f), 120f, null),
            ("Ground floor", "idle aiming", 0.92f, new Vector3(-6f, 0f, 115f), 90f, null),
            ("Ground floor", "idle aiming", 0.22f, new Vector3(8f, 0f, 104f), 270f, null),

            ("Upper floor", "idle aiming", 0.42f, new Vector3(4f, 4f, 96f), 90f, new Vector3(-6f, 4f, 97f)),
            ("Upper floor", "idle crouching aiming", 0.62f, new Vector3(3f, 4f, 106f), 90f, null),
            ("Upper floor", "idle aiming", 0.82f, new Vector3(-6f, 4f, 113f), 100f, null),
            ("Upper floor", "idle aiming", 0.02f, new Vector3(13f, 4f, 105f), 0f, null),

            ("Escape", "idle aiming", 0.18f, new Vector3(-9f, 0f, 133f), 0f, new Vector3(-2f, 0f, 134f)),
            ("Escape", "idle aiming", 0.58f, new Vector3(8f, 0f, 134f), 0f, null),
            ("Escape", "idle crouching aiming", 0.38f, new Vector3(-6f, 0f, 146f), 180f, null),
            ("Escape", "idle aiming", 0.78f, new Vector3(13f, 0f, 149f), 190f, null)
        };

        // Offsets from the squad, in metres: side, ahead. CombatBuilder gives the enemies a brain; the allies stand and aim until the mission of Phase 4.
        static readonly (string body, string move, float time, float side, float ahead, float turn)[] People =
        {
            ("Ally", "idle aiming", 0.10f, 0f, 0f, 0f), ("Ally", "idle crouching aiming", 0.3f, 0.80f, -0.7f, 6f),
            ("Ally", "idle aiming", 0.45f, -1.15f, -1.9f, -6f), ("Ally", "idle aiming", 0.7f, 1.0f, -3.4f, 4f),
            ("Enemy", "idle aiming", 0.42f, 0f, 0f, 0f), ("Enemy", "idle aiming", 0.2f, 1.1f, -2.0f, 6f),
            ("Enemy", "idle crouching aiming", 0.6f, -0.75f, -0.7f, -6f), ("Enemy", "idle aiming", 0.8f, -1.1f, -3.4f, 0f)
        };

        /// <summary>Filled by Stand, read by CombatBuilder.</summary>
        public static readonly Dictionary<string, List<Animator>> Groups = new Dictionary<string, List<Animator>>();
        public static readonly Dictionary<Transform, Vector3> Patrols = new Dictionary<Transform, Vector3>();

        public static void Stand(Scenery scenery, Transform weapon)
        {
            if (!SoldierImport.Ready)
            {
                Debug.LogWarning("[Soldiers] the Mixamo files are missing, so the map has no soldiers. See design/characters.md");
                return;
            }
            held.Clear();
            poses.Clear();
            Groups.Clear();
            Patrols.Clear();
            Transform all = Blockout.Group("Soldiers");
            foreach (var (body, move, time, side, ahead, turn) in People)
            {
                bool ally = body == "Ally";
                float facing = (ally ? -18f : 168f) + turn;
                Quaternion squad = Quaternion.Euler(0f, ally ? -18f : 168f, 0f);
                Transform person = Dress(scenery, weapon, body, move, time, all);
                person.SetPositionAndRotation((ally ? AlliedAt : EnemyAt) + squad * new Vector3(side, 0f, ahead), Quaternion.Euler(0f, facing, 0f));
                if (!ally) Join(person, "Yard west");
            }
            foreach (var (group, move, time, at, facing, patrol) in Posts)
            {
                if (!UnityEngine.AI.NavMesh.SamplePosition(at, out UnityEngine.AI.NavMeshHit floor, 0.8f, UnityEngine.AI.NavMesh.AllAreas) || Abs(floor.position.y - at.y) > 0.4f) throw new InvalidOperationException($"{group}: nobody can stand at {at}");
                Transform person = Dress(scenery, weapon, "Enemy", move, time, all);
                person.SetPositionAndRotation(new Vector3(floor.position.x, at.y, floor.position.z), Quaternion.Euler(0f, facing, 0f));
                Join(person, group);
                if (patrol != null) Patrols[person] = patrol.Value;
            }

            void Join(Transform person, string group)
            {
                if (!Groups.TryGetValue(group, out List<Animator> list)) Groups[group] = list = new List<Animator>();
                list.Add(person.GetComponent<Animator>());
            }
        }

        /// <summary>One guard for a small scene, in his own group.</summary>
        public static void One(Scenery scenery, Transform weapon, string group, Vector3 at, float facing, Vector3 patrol)
        {
            held.Clear();
            poses.Clear();
            Groups.Clear();
            Patrols.Clear();
            Transform person = Dress(scenery, weapon, "Enemy", "idle aiming", 0.15f, Blockout.Group("Soldiers"));
            person.SetPositionAndRotation(at, Quaternion.Euler(0f, facing, 0f));
            Groups[group] = new List<Animator> { person.GetComponent<Animator>() };
            Patrols[person] = patrol;
        }

        /// <summary>One dressed soldier for a picture. Nothing is saved.</summary>
        public static Transform Model(Scenery scenery, Transform weapon, string body, string move, float time)
        {
            held.Clear();
            poses.Clear();
            Transform person = Dress(scenery, weapon, body, move, time, null);
            Repose("for a picture");
            return person;
        }

        static Transform Dress(Scenery scenery, Transform weapon, string body, string move, float time, Transform parent)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{SoldierImport.Folder}/{body}.fbx");
            var person = UnityEngine.Object.Instantiate(model, parent);
            person.name = $"{body} {move}";
            person.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var animator = person.GetComponent<Animator>();
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullCompletely;

            // Gear is measured and fitted in the T-pose, before the move is applied
            Transform Bone(HumanBodyBones bone) => animator.GetBoneTransform(bone);
            if (body == "Enemy")
                foreach (HumanBodyBones arm in new[] { HumanBodyBones.LeftUpperArm, HumanBodyBones.RightUpperArm })
                    ArmBand(scenery, person, Bone(arm), Bone(arm == HumanBodyBones.LeftUpperArm ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm));
            else Backpack(scenery, person, Bone(HumanBodyBones.UpperChest) ?? Bone(HumanBodyBones.Chest));

            Pose(person, move, time);
            HoldRifle(scenery, weapon, Bone(HumanBodyBones.RightHand), Bone(HumanBodyBones.LeftHand), Bone(HumanBodyBones.RightMiddleProximal), Bone(HumanBodyBones.LeftMiddleProximal));

            Lighten(scenery, person, body);
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(SoldierImport.ControllerPath);
            var start = new SerializedObject(person.AddComponent<Game.Art.StartingMove>());
            start.FindProperty("move").stringValue = move;
            start.FindProperty("moment").floatValue = time;
            start.ApplyModifiedPropertiesWithoutUndo();
            person.layer = Game.Player.GameLayers.Soldier;
            var solid = person.AddComponent<CapsuleCollider>();
            solid.radius = 0.32f;
            solid.height = move.Contains("crouching") ? 1.25f : 1.8f;
            solid.center = Vector3.up * solid.height * 0.5f;
            return person.transform;

        }

        /// <summary>The undressed body in one moment of a move.</summary>
        public static GameObject Bare(string body, string move, float time)
        {
            var person = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>($"{SoldierImport.Folder}/{body}.fbx"));
            person.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            int before = poses.Count;
            Pose(person, move, time);
            poses.RemoveRange(before, poses.Count - before); // he is thrown away again
            return person;
        }

        public static void Pose(GameObject person, string name, float moment)
        {
            AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath($"{SoldierImport.Folder}/Moves/{name}.fbx").OfType<AnimationClip>().First(c => c.name == name);
            AnimationMode.StartAnimationMode();
            AnimationMode.BeginSampling();
            AnimationMode.SampleAnimationClip(person, clip, moment * clip.length);
            AnimationMode.EndSampling();
            var bones = person.GetComponentsInChildren<Transform>().Where(t => t != person.transform).Select(t => (t, t.localPosition, t.localRotation)).ToArray();
            AnimationMode.StopAnimationMode(); // puts the T-pose back, so write the moment ourselves
            foreach (var (bone, position, rotation) in bones) bone.SetLocalPositionAndRotation(position, rotation);
            poses.AddRange(bones);
        }

        static readonly List<(Transform bone, Vector3 position, Quaternion rotation)> poses = new List<(Transform, Vector3, Quaternion)>();

        /// <summary>Keeps the pose as it is now, after hands were moved by hand.</summary>
        public static void Remember(GameObject person)
        {
            poses.RemoveAll(p => p.bone == null || p.bone.IsChildOf(person.transform));
            poses.AddRange(person.GetComponentsInChildren<Transform>().Where(t => t != person.transform).Select(t => (t, t.localPosition, t.localRotation)));
        }

        /// <summary>Start a new scene.</summary>
        public static void Forget() => poses.Clear();

        /// <summary>Unity may put an animated body back in the T-pose when parts are added. Writes every pose again; call it before measuring or saving.</summary>
        public static void Repose(string when)
        {
            poses.RemoveAll(p => p.bone == null); // the heavy body is gone by now
            int lost = poses.Count(p => Quaternion.Angle(p.bone.localRotation, p.rotation) > 1f);
            foreach (var (bone, position, rotation) in poses) bone.SetLocalPositionAndRotation(position, rotation);
            Debug.Log($"[Soldiers] {lost} of {poses.Count} bones had lost their pose {when}");
        }

        /// <summary>Swaps the heavy body for three light ones, chosen by size on the screen.</summary>
        static void Lighten(Scenery scenery, GameObject person, string body)
        {
            var heavy = person.GetComponentInChildren<SkinnedMeshRenderer>();
            Mesh[] meshes = AssetDatabase.LoadAllAssetsAtPath(SoldierImport.MeshPath(body)).OfType<Mesh>().OrderByDescending(m => m.vertexCount).ToArray();
            Material[] materials = heavy.sharedMaterials.Select(m => AssetDatabase.LoadAssetAtPath<Material>($"{SoldierImport.Folder}/{body} {m.name}.mat") ?? throw new InvalidOperationException($"No material for {m.name}")).ToArray();
            MeshRenderer[] gear = person.GetComponentsInChildren<MeshRenderer>();
            float[] heights = { 0.34f, 0.15f, 0.012f }; // about 3 m, 7 m, 90 m upright. The simple rifle is only used in the last level; nearer it looks like a box
            var levels = new LOD[meshes.Length];
            for (int i = 0; i < meshes.Length; i++)
            {
                var skin = new GameObject($"Body {i}").AddComponent<SkinnedMeshRenderer>();
                skin.transform.SetParent(heavy.transform.parent, false);
                skin.transform.SetLocalPositionAndRotation(heavy.transform.localPosition, heavy.transform.localRotation);
                skin.transform.localScale = heavy.transform.localScale;
                skin.sharedMesh = meshes[i];
                skin.bones = heavy.bones;
                skin.rootBone = heavy.rootBone;
                skin.localBounds = heavy.localBounds;
                skin.sharedMaterials = materials;
                skin.shadowCastingMode = ShadowCastingMode.Off;
                skin.quality = i == 0 ? SkinQuality.Bone4 : SkinQuality.Bone2;
                levels[i] = new LOD(heights[i], gear.Where(g => i <= 1 ? g.name != FarRifle : g.name == FarRifle || g.name == "Backpack" || g.name.Contains(" band ")).Append<Renderer>(skin).ToArray());
            }
            // One light body in one material throws the shadow for all levels
            Mesh whole = UnityEngine.Object.Instantiate(meshes[meshes.Length - 1]);
            whole.name = $"{person.name} shadow";
            int[] all = whole.triangles;
            whole.subMeshCount = 1;
            whole.SetTriangles(all, 0);
            var shade = new GameObject("Body shadow").AddComponent<SkinnedMeshRenderer>();
            shade.transform.SetParent(heavy.transform.parent, false);
            shade.transform.SetLocalPositionAndRotation(heavy.transform.localPosition, heavy.transform.localRotation);
            shade.transform.localScale = heavy.transform.localScale;
            shade.sharedMesh = scenery.KeepPerson(whole);
            shade.bones = heavy.bones;
            shade.rootBone = heavy.rootBone;
            shade.localBounds = heavy.localBounds;
            shade.sharedMaterial = materials[0];
            shade.quality = SkinQuality.Bone2;
            shade.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            foreach (MeshRenderer g in gear) if (g.name != "Backpack") g.shadowCastingMode = ShadowCastingMode.Off;
            UnityEngine.Object.DestroyImmediate(heavy.gameObject);
            var group = person.AddComponent<LODGroup>();
            group.SetLODs(levels);
            group.RecalculateBounds();
        }

        const string FarRifle = "Far rifle";
        static readonly Dictionary<string, Mesh> held = new Dictionary<string, Mesh>();

        /// <summary>The player's own rifle without the player's hands, held along the line between both palms.</summary>
        /// <summary>Where the rifle is when these two hands hold it.</summary>
        public static (Vector3 at, Quaternion turn) RifleBetween(Transform right, Transform left, Transform rightKnuckle, Transform leftKnuckle)
        {
            Vector3 grip = Vector3.Lerp(right.position, rightKnuckle.position, 0.75f), front = Vector3.Lerp(left.position, leftKnuckle.position, 0.75f);
            // In the rifle's own space the grip is behind and below the receiver and the front hand sits under the guard
            Vector3 gripPoint = new Vector3(0f, -0.115f, -0.055f), frontPoint = new Vector3(0f, -0.075f, 0.30f);
            Quaternion aim = Quaternion.LookRotation(front - grip, Vector3.up) * Quaternion.Inverse(Quaternion.LookRotation(frontPoint - gripPoint, Vector3.up));
            return (grip - aim * gripPoint, aim);
        }

        static void HoldRifle(Scenery scenery, Transform weapon, Transform right, Transform left, Transform rightKnuckle, Transform leftKnuckle)
        {
            var rifle = new GameObject("Rifle in hands").transform;
            var (at, aim) = RifleBetween(right, left, rightKnuckle, leftKnuckle);
            rifle.SetPositionAndRotation(at, aim);
            // Joined by material: every soldier near the camera costs two draws less
            foreach (var group in weapon.GetComponentsInChildren<MeshFilter>(true).Where(p => !p.name.StartsWith("Glove") && !p.name.StartsWith("Sleeve")).GroupBy(p => p.GetComponent<MeshRenderer>().sharedMaterial))
            {
                string name = $"Held {group.Key.name}";
                if (!held.TryGetValue(name, out Mesh mesh) || mesh == null)
                {
                    mesh = new Mesh { name = name };
                    mesh.CombineMeshes(group.Select(p => new CombineInstance { mesh = p.sharedMesh, transform = Matrix4x4.identity }).ToArray(), true, true);
                    held[name] = scenery.Keep(mesh);
                }
                var copy = new GameObject(name);
                copy.transform.SetParent(rifle, false);
                copy.AddComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = copy.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = group.Key;
                renderer.shadowCastingMode = ShadowCastingMode.Off; // too fine to see in a shadow
            }
            GameObject far = scenery.Place(FarRifle, () =>
            {
                var k = new MeshKit();
                k.Tube(new Vector3(0f, -0.030f, 0.30f), new Vector3(0f, -0.030f, 0.71f), 0.013f, 0.012f, 5);
                k.Box(new Vector3(0f, -0.035f, 0.045f), new Vector3(0.046f, 0.075f, 0.25f));
                k.Box(new Vector3(0f, -0.030f, 0.33f), new Vector3(0.050f, 0.058f, 0.32f));
                k.Box(new Vector3(0f, -0.150f, 0.095f), new Vector3(0.030f, 0.150f, 0.062f));
                k.Box(new Vector3(0f, -0.115f, -0.055f), new Vector3(0.032f, 0.090f, 0.042f));
                k.Box(new Vector3(0f, -0.045f, -0.200f), new Vector3(0.038f, 0.085f, 0.200f));
                k.Box(new Vector3(0f, 0.045f, 0.115f), new Vector3(0.042f, 0.055f, 0.070f));
                return k;
            }, "GunBody", Vector3.zero);
            far.isStatic = false;
            far.transform.SetParent(rifle, false);
            rifle.SetParent(right, true);
        }

        static void ArmBand(Scenery scenery, GameObject person, Transform upper, Transform lower)
        {
            Vector3 along = (lower.position - upper.position).normalized;
            float length = Vector3.Distance(upper.position, lower.position);
            float from = length * 0.42f, to = from + 0.085f;
            // Measure the sleeve itself, so the band fits any body
            Vector3 up = Vector3.ProjectOnPlane(Vector3.up, along).normalized, side = Vector3.Cross(along, up);
            const int steps = 20;
            var reach = new float[steps];
            foreach (SkinnedMeshRenderer skin in person.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                var mesh = new Mesh();
                skin.BakeMesh(mesh, true);
                int bone = Array.IndexOf(skin.bones, upper);
                BoneWeight[] weights = skin.sharedMesh.boneWeights;
                Vector3[] points = mesh.vertices;
                for (int i = 0; i < points.Length; i++)
                {
                    if (weights[i].boneIndex0 != bone) continue;
                    Vector3 p = skin.transform.TransformPoint(points[i]) - upper.position;
                    float d = Vector3.Dot(p, along);
                    if (d < from - 0.02f || d > to + 0.02f) continue;
                    float a = Atan2(Vector3.Dot(p, side), Vector3.Dot(p, up));
                    int slot = (RoundToInt(a / (2f * PI) * steps) + steps) % steps;
                    reach[slot] = Max(reach[slot], Vector3.ProjectOnPlane(p, along).magnitude);
                }
                UnityEngine.Object.DestroyImmediate(mesh);
            }
            float widest = reach.Max();
            if (widest < 0.02f || widest > 0.2f) throw new InvalidOperationException($"Arm of {person.name} measured {widest} m");
            for (int pass = 0; pass < 3; pass++) reach = reach.Select((r, i) => Max(r, (reach[(i + 1) % steps] + reach[(i + steps - 1) % steps]) * 0.5f)).ToArray();

            var k = new MeshKit();
            Vector3 P(int i, float d, float extra) { float a = i % steps * 2f * PI / steps; return along * d + (up * Cos(a) + side * Sin(a)) * (reach[i % steps] + extra); }
            foreach (var (a, b) in new[] { (from, from + 0.034f), (from + 0.048f, to) }) // two stripes, as in the reference
                for (int i = 0; i < steps; i++)
                {
                    Vector3 mid = (P(i, 0f, 0.005f) + P(i + 1, 0f, 0.005f)) * 0.5f;
                    Face(P(i, a, 0.005f), P(i + 1, a, 0.005f), P(i + 1, b, 0.005f), P(i, b, 0.005f), mid);
                    Face(P(i, a, -0.004f), P(i + 1, a, -0.004f), P(i + 1, a, 0.005f), P(i, a, 0.005f), -along);
                    Face(P(i, b, -0.004f), P(i + 1, b, -0.004f), P(i + 1, b, 0.005f), P(i, b, 0.005f), along);
                }
            Fix(scenery, k, $"{person.name} band {upper.name}", "RedCloth", upper.position, upper);

            void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward)
            {
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward) > 0f) { k.Triangle(a, b, c); k.Triangle(a, c, d); }
                else { k.Triangle(a, c, b); k.Triangle(a, d, c); }
            }
        }

        /// <summary>Radio pack with side pouches, a bed roll and a whip aerial.</summary>
        static void Backpack(Scenery scenery, GameObject person, Transform chest)
        {
            float back = 0f;
            foreach (SkinnedMeshRenderer skin in person.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                var mesh = new Mesh();
                skin.BakeMesh(mesh, true);
                foreach (Vector3 v in mesh.vertices)
                {
                    Vector3 p = skin.transform.TransformPoint(v);
                    if (Abs(p.x) < 0.10f && Abs(p.y - chest.position.y) < 0.12f) back = Min(back, p.z);
                }
                UnityEngine.Object.DestroyImmediate(mesh);
            }
            var k = new MeshKit();
            k.Bevel(new Vector3(0f, 0.02f, -0.075f), new Vector3(0.30f, 0.42f, 0.17f), 0.035f);
            k.Bevel(new Vector3(0f, -0.05f, -0.180f), new Vector3(0.23f, 0.22f, 0.07f), 0.022f);
            k.Bevel(new Vector3(0f, 0.15f, -0.170f), new Vector3(0.24f, 0.10f, 0.06f), 0.020f);
            foreach (int s in new[] { -1, 1 })
            {
                k.Bevel(new Vector3(s * 0.175f, -0.06f, -0.075f), new Vector3(0.07f, 0.20f, 0.12f), 0.020f);
                k.Bevel(new Vector3(s * 0.085f, 0.03f, -0.166f), new Vector3(0.022f, 0.40f, 0.012f), 0.003f);
            }
            k.Tube(new Vector3(-0.17f, 0.265f, -0.075f), new Vector3(0.17f, 0.265f, -0.075f), 0.060f, 0.060f, 12);
            Fix(scenery, k, "Backpack", "PackCloth", new Vector3(0f, chest.position.y, back + 0.015f), chest);
            var radio = new MeshKit();
            radio.Bevel(new Vector3(0.125f, 0.27f, -0.16f), new Vector3(0.05f, 0.13f, 0.035f), 0.006f);
            radio.Tube(new Vector3(0.125f, 0.33f, -0.16f), new Vector3(0.150f, 0.66f, -0.19f), 0.007f, 0.003f, 6);
            Fix(scenery, radio, "Pack radio", "GunBody", new Vector3(0f, chest.position.y, back + 0.015f), chest);
        }

        static void Fix(Scenery scenery, MeshKit kit, string name, string material, Vector3 at, Transform bone)
        {
            GameObject part = scenery.Place(name, () => kit, material, at);
            part.isStatic = false;
            part.transform.SetParent(bone, true);
        }
    }
}
