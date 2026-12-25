using System;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Measures how straight each body stands in each rifle move, as the Animator really plays it. Changes nothing.</summary>
    public static class PostureAudit
    {
        static readonly string[] Moves = { "idle", "idle aiming", "idle crouching aiming", "walk forward", "run forward", "fire standing", "reload standing", "hit standing" };

        public static void Measure()
        {
            var report = new StringBuilder("[Posture]\n");
            foreach (string path in new[] { SoldierImport.Folder + "/Ally.fbx", SoldierImport.Folder + "/Enemy.fbx", FighterImport.Folder + "/SKM_Character.fbx" })
            {
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var importer = (ModelImporter)AssetImporter.GetAtPath(path);
                report.AppendLine($"{asset.name}: scale {importer.globalScale} unit {importer.useFileScale} bakeAxis {importer.bakeAxisConversion}, root turn {asset.transform.eulerAngles}, avatar {importer.avatarSetup}");
                Animator rest = asset.GetComponent<Animator>();
                Vector3 R(HumanBodyBones b) => rest.GetBoneTransform(b).position;
                report.AppendLine($"  rest: arm {Vector3.Angle(R(HumanBodyBones.LeftLowerArm) - R(HumanBodyBones.LeftUpperArm), Vector3.left):0} from level, leg {Vector3.Angle(R(HumanBodyBones.LeftLowerLeg) - R(HumanBodyBones.LeftUpperLeg), Vector3.down):0} from straight, spine {Vector3.Angle(R(HumanBodyBones.Neck) - R(HumanBodyBones.Hips), Vector3.up):0} from upright");
                report.AppendLine("  bones: " + string.Join(" ", new[] { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.Neck, HumanBodyBones.LeftShoulder }.Select(b => $"{b}={rest.GetBoneTransform(b)?.name}")));
                foreach (string move in Moves)
                    foreach (bool rootMotion in new[] { false, true })
                    {
                        AnimationClip clip = AssetDatabase.LoadAllAssetsAtPath($"{SoldierImport.Folder}/Moves/{move}.fbx").OfType<AnimationClip>().First(c => c.name == move);
                        GameObject body = UnityEngine.Object.Instantiate(asset);
                        body.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                        Animator a = body.GetComponent<Animator>(); a.applyRootMotion = rootMotion;
                        AnimationMode.StartAnimationMode();
                        float side = 0, ahead = 0, hips = 0, off = 0, tilt = 0; const int N = 8;
                        for (int i = 0; i < N; i++)
                        {
                            AnimationMode.BeginSampling(); AnimationMode.SampleAnimationClip(body, clip, clip.length * i / N); AnimationMode.EndSampling();
                            Vector3 P(HumanBodyBones b) => a.GetBoneTransform(b).position;
                            Vector3 right = Vector3.ProjectOnPlane(P(HumanBodyBones.RightUpperLeg) - P(HumanBodyBones.LeftUpperLeg), Vector3.up).normalized, front = Vector3.Cross(right, Vector3.up);
                            Vector3 up = P(HumanBodyBones.Neck) - P(HumanBodyBones.Hips), feet = (P(HumanBodyBones.LeftFoot) + P(HumanBodyBones.RightFoot)) * 0.5f - P(HumanBodyBones.Hips);
                            side += Mathf.Atan2(Vector3.Dot(up, right), up.y) * Mathf.Rad2Deg / N; ahead += Mathf.Atan2(Vector3.Dot(up, front), up.y) * Mathf.Rad2Deg / N;
                            Vector3 h = P(HumanBodyBones.RightUpperLeg) - P(HumanBodyBones.LeftUpperLeg); hips += Mathf.Asin(h.normalized.y) * Mathf.Rad2Deg / N;
                            off += Vector3.Dot(feet, front) * 100f / N;
                            tilt = Mathf.Max(tilt, Vector3.Angle(body.transform.up, Vector3.up));
                        }
                        AnimationMode.StopAnimationMode();
                        UnityEngine.Object.DestroyImmediate(body);
                        report.AppendLine($"  {move,-24} rootMotion {rootMotion,-5} sideways {side,6:0.0}  forward {ahead,6:0.0}  hips tilt {hips,6:0.0}  feet ahead of hips {off,6:0.0} cm  parent tilt {tilt:0.0}");
                    }
            }
            Debug.Log(report);
        }
    }
}
