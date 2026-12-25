using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// Copies the recorded moves and takes sideways lean out of them, a little in each spine bone, as an animator does with a recording.
    /// Then writes the controller: the moves, and one layer for the fingers of each hand.
    /// </summary>
    public static class SoldierMoves
    {
        public const string Folder = SoldierImport.Folder + "/Straight", ControllerPath = SoldierImport.ControllerPath;
        /// <summary>Lean that may stay: a living body is never exactly straight.</summary>
        const float Allowed = 1.8f;
        static readonly (string muscle, float range, float part)[] Spine = { ("Spine Left-Right", 40f, 0.4f), ("Chest Left-Right", 40f, 0.4f), ("UpperChest Left-Right", 20f, 0.2f) };

        public static AnimationClip Recorded(string name) => AssetDatabase.LoadAllAssetsAtPath($"{SoldierImport.Folder}/Moves/{name}.fbx").OfType<AnimationClip>().First(c => c.name == name);
        public static AnimationClip Get(string name) => AssetDatabase.LoadAssetAtPath<AnimationClip>($"{Folder}/{name}.anim") ?? Recorded(name);
        /// <summary>He looks through the sight in these.</summary>
        public static bool Aiming(string move) => move.StartsWith("fire") || move.EndsWith("aiming");
        /// <summary>Falling and jumping people may lean.</summary>
        public static bool Upright(string move) => !move.StartsWith("death") && !move.StartsWith("jump");
        public static string[] Names => Directory.GetFiles(SoldierImport.Folder + "/Moves", "*.fbx").Select(Path.GetFileNameWithoutExtension).OrderBy(n => n, StringComparer.Ordinal).ToArray();

        /// <summary>Degrees from upright of the line hips to neck: to the soldier's right, and forward.</summary>
        public static (float side, float ahead) Lean(Animator a)
        {
            Vector3 P(HumanBodyBones b) => a.GetBoneTransform(b).position;
            Vector3 right = Vector3.ProjectOnPlane(P(HumanBodyBones.RightUpperLeg) - P(HumanBodyBones.LeftUpperLeg), Vector3.up).normalized, front = Vector3.Cross(right, Vector3.up);
            Vector3 up = P(HumanBodyBones.Neck) - P(HumanBodyBones.Hips);
            return (Mathf.Atan2(Vector3.Dot(up, right), up.y) * Mathf.Rad2Deg, Mathf.Atan2(Vector3.Dot(up, front), up.y) * Mathf.Rad2Deg);
        }

        public static float[] Leans(GameObject body, AnimationClip clip, int samples)
        {
            var animator = body.GetComponent<Animator>(); var result = new float[samples + 1];
            AnimationMode.StartAnimationMode();
            for (int i = 0; i <= samples; i++)
            {
                AnimationMode.BeginSampling(); AnimationMode.SampleAnimationClip(body, clip, clip.length * Mathf.Min(i / (float)samples, 0.9999f)); AnimationMode.EndSampling();
                result[i] = Lean(animator).side;
            }
            AnimationMode.StopAnimationMode();
            return result;
        }

        public static void Again() => Import(AssetDatabase.LoadAssetAtPath<GameObject>(OperatorImport.PrefabPath));

        public static void Import(GameObject prefab)
        {
            Directory.CreateDirectory(Folder);
            GameObject body = UnityEngine.Object.Instantiate(prefab);
            body.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            foreach (string name in Names)
            {
                AnimationClip from = Recorded(name);
                var clip = new AnimationClip { name = name, frameRate = from.frameRate };
                foreach (EditorCurveBinding b in AnimationUtility.GetCurveBindings(from)) AnimationUtility.SetEditorCurve(clip, b, AnimationUtility.GetEditorCurve(from, b));
                AnimationUtility.SetAnimationClipSettings(clip, AnimationUtility.GetAnimationClipSettings(from));
                int samples = Mathf.Clamp(Mathf.CeilToInt(clip.length * 15f), 8, 120);
                float[] first = Leans(body, clip, samples);
                float worst = first.Max(Mathf.Abs), now = worst;
                if (Upright(name))
                {
                    var offset = new float[samples + 1];
                    for (int pass = 0; pass < 14; pass++)
                    {
                        float[] lean = pass == 0 ? first : Leans(body, clip, samples);
                        if (pass > 3 && lean.Max(Mathf.Abs) < 2.7f) break;
                        for (int i = 0; i <= samples; i++) offset[i] = lean[i] - Mathf.Clamp(lean[i], -Allowed, Allowed);
                        // Soft in time, and the ends of a loop stay joined
                        for (int k = 0; k < 2; k++) { var c = (float[])offset.Clone(); for (int i = 1; i < samples; i++) offset[i] = (c[i - 1] + 2f * c[i] + c[i + 1]) / 4f; }
                        if (clip.isLooping) offset[0] = offset[samples] = (offset[0] + offset[samples]) * 0.5f;
                        foreach (var (muscle, range, part) in Spine)
                        {
                            var binding = EditorCurveBinding.FloatCurve("", typeof(Animator), muscle);
                            AnimationCurve old = AnimationUtility.GetEditorCurve(clip, binding) ?? AnimationCurve.Constant(0f, clip.length, 0f);
                            var keys = new Keyframe[samples + 1];
                            for (int i = 0; i <= samples; i++) { float t = clip.length * i / samples; keys[i] = new Keyframe(t, old.Evaluate(t) + Sign * Mathf.Clamp(offset[i] * Strength, -14f, 14f) * part / range); }
                            var curve = new AnimationCurve(keys);
                            for (int i = 0; i <= samples; i++) curve.SmoothTangents(i, 0f);
                            AnimationUtility.SetEditorCurve(clip, binding, curve);
                        }
                    }
                    now = Leans(body, clip, samples).Max(Mathf.Abs);
                }
                float tilt = 0f, level = 0f;
                if (Upright(name)) (tilt, level) = Level(body, clip, samples);
                AssetDatabase.DeleteAsset($"{Folder}/{name}.anim");
                AssetDatabase.CreateAsset(clip, $"{Folder}/{name}.anim");
                Debug.Log($"[Moves] {name,-32} most sideways lean {worst:0.0} -> {now:0.0}, head {tilt:0} -> {level:0}");
            }
            UnityEngine.Object.DestroyImmediate(body);
            Controller();
            AssetDatabase.SaveAssets();
        }

        /// <summary>Degrees the head hangs to the soldier's right. The head bone looks along its own z.</summary>
        static float[] Heads(GameObject body, AnimationClip clip, int samples)
        {
            Transform head = body.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head); var result = new float[samples + 1];
            AnimationMode.StartAnimationMode();
            for (int i = 0; i <= samples; i++)
            {
                AnimationMode.BeginSampling(); AnimationMode.SampleAnimationClip(body, clip, clip.length * Mathf.Min(i / (float)samples, 0.9999f)); AnimationMode.EndSampling();
                Vector3 flat = Vector3.ProjectOnPlane(Vector3.up, head.forward);
                result[i] = flat.magnitude < 0.3f ? 0f : -Vector3.SignedAngle(flat, head.up, head.forward);
            }
            AnimationMode.StopAnimationMode();
            return result;
        }

        /// <summary>Brings the head nearer to level: a cheek on the stock may tilt it 4 degrees.</summary>
        static (float before, float after) Level(GameObject body, AnimationClip clip, int samples)
        {
            float[] tilt = Heads(body, clip, samples); float before = tilt.Max(Mathf.Abs), after = before, sign = 1f;
            var bones = new[] { ("Neck Tilt Left-Right", 40f, 0.4f), ("Head Tilt Left-Right", 40f, 0.6f) };
            for (int pass = 0; pass < 8 && after > 5f; pass++)
            {
                foreach (var (muscle, range, part) in bones)
                {
                    var binding = EditorCurveBinding.FloatCurve("", typeof(Animator), muscle);
                    AnimationCurve old = AnimationUtility.GetEditorCurve(clip, binding) ?? AnimationCurve.Constant(0f, clip.length, 0f);
                    var keys = new Keyframe[samples + 1];
                    for (int i = 0; i <= samples; i++) { float t = clip.length * i / samples; keys[i] = new Keyframe(t, Mathf.Clamp(old.Evaluate(t) + sign * (tilt[i] - Mathf.Clamp(tilt[i], -4f, 4f)) * part / range, -1f, 1f)); }
                    var curve = new AnimationCurve(keys);
                    for (int i = 0; i <= samples; i++) curve.SmoothTangents(i, 0f);
                    AnimationUtility.SetEditorCurve(clip, binding, curve);
                }
                tilt = Heads(body, clip, samples); float now = tilt.Max(Mathf.Abs);
                if (pass == 0 && now > after) sign = -1f;
                after = now;
            }
            return (before, after);
        }

        // A positive Left-Right muscle bends the spine to the right
        const float Sign = -1f;
        // Unity keeps the middle of the body still, so the hips turn back a little and more bend is needed
        const float Strength = 3f;

        static void Controller()
        {
            AssetDatabase.DeleteAsset(ControllerPath);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            AnimatorStateMachine states = controller.layers[0].stateMachine;
            foreach (string name in Names)
            {
                AnimatorState state = states.AddState(name);
                state.motion = Get(name);
                // In these moves the left hand leaves the gun
                if (name.StartsWith("reload") || name.StartsWith("death") || name == "hit standing") state.tag = "free hand";
                if (Aiming(name)) state.tag = "aim";
                if (name == "idle aiming") states.defaultState = state;
            }
            foreach (bool left in new[] { false, true })
            {
                string side = left ? "Left" : "Right";
                var clip = new AnimationClip { name = $"{side} fingers" };
                foreach (var (muscle, curve, value) in Grip.Fingers()) if (muscle.StartsWith(side)) AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Animator), curve), AnimationCurve.Constant(0f, 1f, value));
                var mask = new AvatarMask { name = $"{side} hand only" };
                for (AvatarMaskBodyPart p = 0; p < AvatarMaskBodyPart.LastBodyPart; p++) mask.SetHumanoidBodyPartActive(p, p == (left ? AvatarMaskBodyPart.LeftFingers : AvatarMaskBodyPart.RightFingers));
                AssetDatabase.AddObjectToAsset(clip, ControllerPath); AssetDatabase.AddObjectToAsset(mask, ControllerPath);
                var machine = new AnimatorStateMachine { name = clip.name, hideFlags = HideFlags.HideInHierarchy };
                AssetDatabase.AddObjectToAsset(machine, ControllerPath);
                machine.AddState("hold").motion = clip;
                controller.AddLayer(new AnimatorControllerLayer { name = clip.name, defaultWeight = 1f, avatarMask = mask, stateMachine = machine });
            }
        }
    }
}
