using System;
using System.Collections.Generic;
using System.Linq;
using Game.Art;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations.Rigging;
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
            poses.Clear();
            Groups.Clear();
            Patrols.Clear();
            Transform person = Dress(scenery, weapon, "Enemy", "idle aiming", 0.15f, Blockout.Group("Soldiers"));
            person.SetPositionAndRotation(at, Quaternion.Euler(0f, facing, 0f));
            Groups[group] = new List<Animator> { person.GetComponent<Animator>() };
            Patrols[person] = patrol;
        }

        /// <summary>One dressed soldier for a picture. Nothing is saved.</summary>
        public static Transform Model(Scenery scenery, Transform weapon, string body, string move, float time, string name = null)
        {
            if (name == null) poses.Clear();
            Transform person = Dress(scenery, weapon, body, move, time, null);
            if (name != null) person.name = name;
            Repose("for a picture");
            return person;
        }

        /// <summary>Same body and skeleton for both sides; the uniform tells them apart. The rifle sits in the right hand, the left hand is locked to it.</summary>
        static Transform Dress(Scenery scenery, Transform weapon, string body, string move, float time, Transform parent)
        {
            var person = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(OperatorImport.PrefabPath), parent);
            person.name = $"{body} {move}";
            person.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var animator = person.GetComponent<Animator>();
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullCompletely;
            Transform Bone(HumanBodyBones bone) => animator.GetBoneTransform(bone);

            // The rifle is fitted once, in the aiming pose, and then stays in the right hand in every move
            Pose(person, "idle aiming", 0.1f);
            Grip.Close(animator);
            var rifle = new GameObject("Rifle in hands").transform;
            Grip.Take(animator, rifle, person.transform.forward);
            rifle.SetParent(Bone(HumanBodyBones.RightHand), true);
            foreach (string part in new[] { "far", "tiny" })
            {
                var item = new GameObject(part == "far" ? "Rifle" : FarRifle, typeof(MeshFilter), typeof(MeshRenderer));
                item.transform.SetParent(rifle, false);
                item.GetComponent<MeshFilter>().sharedMesh = RifleModel.Part(part);
                item.GetComponent<MeshRenderer>().sharedMaterial = RifleModel.Material;
                item.GetComponent<MeshRenderer>().shadowCastingMode = part == "far" ? ShadowCastingMode.On : ShadowCastingMode.Off;
            }
            var (wrist, turn) = Grip.LeftHand(animator, rifle);
            Transform hold = new GameObject("Left hand place").transform;
            hold.SetParent(rifle, false);
            hold.SetPositionAndRotation(wrist, turn);
            HandLock keeper = Lock(person, animator, hold);
            Transform right = Bone(HumanBodyBones.RightHand);
            var fit = new SerializedObject(keeper);
            fit.FindProperty("eye").vector3Value = OperatorImport.Eye;
            fit.FindProperty("wrist").vector3Value = rifle.InverseTransformPoint(right.position);
            fit.FindProperty("wristTurn").quaternionValue = Quaternion.Inverse(rifle.rotation) * right.rotation;
            fit.FindProperty("sight").vector3Value = RifleModel.Sight;
            fit.ApplyModifiedPropertiesWithoutUndo();

            Pose(person, move, time);
            Grip.Close(animator);
            if (SoldierMoves.Aiming(move))
            {
                var (at, way) = keeper.AimHand(Bone(HumanBodyBones.Head), person.transform.forward);
                Grip.Reach(Bone(HumanBodyBones.RightUpperArm), Bone(HumanBodyBones.RightLowerArm), right, at, way);
            }
            if (!move.StartsWith("reload") && !move.StartsWith("death")) Grip.Reach(Bone(HumanBodyBones.LeftUpperArm), Bone(HumanBodyBones.LeftLowerArm), Bone(HumanBodyBones.LeftHand), hold.position, hold.rotation);
            Remember(person);

            Levels(person, body);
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

        /// <summary>Animation Rigging: two bones of the left arm follow the place on the rifle.</summary>
        static HandLock Lock(GameObject person, Animator animator, Transform hold)
        {
            var rig = new GameObject("Hand rig").AddComponent<Rig>();
            rig.transform.SetParent(person.transform, false);
            var elbow = new GameObject("Left elbow side").transform;
            elbow.SetParent(animator.GetBoneTransform(HumanBodyBones.UpperChest), false);
            elbow.position = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm).position + (Vector3.down + Vector3.left * 0.6f) * 0.4f;
            var arm = new GameObject("Left arm").AddComponent<TwoBoneIKConstraint>();
            arm.transform.SetParent(rig.transform, false);
            TwoBoneIKConstraintData data = arm.data;
            data.root = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            data.mid = animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            data.tip = animator.GetBoneTransform(HumanBodyBones.LeftHand);
            data.target = hold; data.hint = elbow;
            data.targetPositionWeight = data.targetRotationWeight = 1f; data.hintWeight = 0.6f;
            data.maintainTargetPositionOffset = data.maintainTargetRotationOffset = false;
            arm.data = data;
            // The right arm first, because the left one follows the rifle in the right hand
            var place = new GameObject("Right hand place").transform;
            place.SetParent(person.transform, false);
            var aim = new GameObject("Right arm").AddComponent<TwoBoneIKConstraint>();
            aim.transform.SetParent(rig.transform, false); aim.transform.SetAsFirstSibling();
            TwoBoneIKConstraintData lift = aim.data;
            lift.root = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
            lift.mid = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
            lift.tip = animator.GetBoneTransform(HumanBodyBones.RightHand);
            lift.target = place; lift.targetPositionWeight = lift.targetRotationWeight = 1f; lift.hintWeight = 0f;
            lift.maintainTargetPositionOffset = lift.maintainTargetRotationOffset = false;
            aim.data = lift; aim.weight = 0f;
            var builder = person.AddComponent<RigBuilder>();
            builder.layers.Clear();
            builder.layers.Add(new RigLayer(rig));
            var keeper = person.AddComponent<HandLock>();
            var links = new SerializedObject(keeper);
            links.FindProperty("arm").objectReferenceValue = arm;
            links.FindProperty("aimArm").objectReferenceValue = aim;
            links.ApplyModifiedPropertiesWithoutUndo();
            return keeper;
        }

        /// <summary>Three levels of detail, chosen by size on the screen. The rifle is in every one of them.</summary>
        static void Levels(GameObject person, string body)
        {
            float[] heights = { 0.42f, 0.15f, 0.012f }; // about 2.5 m, 7 m, 90 m upright
            var skins = person.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            MeshRenderer near = person.GetComponentsInChildren<MeshRenderer>().First(r => r.name == "Rifle"), far = person.GetComponentsInChildren<MeshRenderer>().First(r => r.name == FarRifle);
            var levels = new LOD[heights.Length];
            for (int l = 0; l < heights.Length; l++)
            {
                var shown = skins.Where(k => k.name.EndsWith($" {l}")).ToArray();
                foreach (SkinnedMeshRenderer skin in shown)
                {
                    skin.gameObject.SetActive(true);
                    skin.sharedMaterial = OperatorImport.Dress(body, skin.name);
                    skin.shadowCastingMode = l == 0 ? ShadowCastingMode.Off : ShadowCastingMode.On;
                }
                levels[l] = new LOD(heights[l], shown.Append<Renderer>(l < 2 ? near : far).ToArray());
            }
            // Close up, the lighter body throws the shadow
            foreach (SkinnedMeshRenderer skin in skins.Where(k => k.name.EndsWith(" 1")).ToArray())
            {
                SkinnedMeshRenderer shade = UnityEngine.Object.Instantiate(skin, skin.transform.parent);
                shade.name = skin.name.Replace(" 1", " shadow"); shade.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
                levels[0].renderers = levels[0].renderers.Append(shade).ToArray();
            }
            var group = person.AddComponent<LODGroup>();
            group.SetLODs(levels);
            group.RecalculateBounds();
        }

        const string FarRifle = "Far rifle";

        /// <summary>The undressed body in one moment of a move.</summary>
        public static GameObject Bare(string body, string move, float time)
        {
            var person = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(OperatorImport.PrefabPath));
            person.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            int before = poses.Count;
            Pose(person, move, time);
            poses.RemoveRange(before, poses.Count - before); // he is thrown away again
            return person;
        }

        public static void Pose(GameObject person, string name, float moment)
        {
            AnimationClip clip = SoldierMoves.Get(name);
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
    }
}
