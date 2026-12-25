using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Game.EditorTools
{
    /// <summary>
    /// Close pictures of the soldier in the corner's light: every important move from the front, side and back with a vertical line through the hips,
    /// and details (face, both hands from two sides, chest, boots). CHECK = moves or details, SIDE = Ally or Enemy.
    /// </summary>
    public static class SoldierCheck
    {
        static readonly (string move, float part)[] Moves =
        {
            ("idle", 0.3f), ("idle aiming", 0.3f), ("walk forward", 0.25f), ("walk forward", 0.75f), ("run forward", 0.3f), ("fire standing", 0.3f), ("reload standing", 0.25f), ("reload standing", 0.6f), ("hit standing", 0.4f), ("idle crouching aiming", 0.3f)
        };

        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/_Game/Scenes/Corner.unity");
            string side = Environment.GetEnvironmentVariable("SIDE") ?? "Ally", folder = Path.Combine(Application.dataPath, "../../Screenshots/soldier");
            bool details = Environment.GetEnvironmentVariable("CHECK") == "details";
            Directory.CreateDirectory(folder);
            GameObject.Find("Player eye").SetActive(false);
            GameObject before = GameObject.Find("Soldier"); Vector3 place = before.transform.position; Quaternion turn = before.transform.rotation;
            before.SetActive(false);
            Game.Art.GraphicsLevel.Apply(2);
            QualitySettings.lodBias = 4f;
            var camera = new GameObject("Picture camera").AddComponent<Camera>();
            camera.nearClipPlane = 0.03f; camera.farClipPlane = 600f; camera.clearFlags = CameraClearFlags.Skybox;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            DynamicGI.UpdateEnvironment();
            const int W = 400, H = 560;
            var target = new RenderTexture(W, H, 24) { antiAliasing = 4 };
            camera.targetTexture = target;
            camera.Render();

            if (details)
            {
                var spots = new List<(HumanBodyBones bone, Vector3 from, float field)>
                {
                    (HumanBodyBones.Head, new Vector3(0.25f, 0.05f, 1.1f), 24f), (HumanBodyBones.Head, new Vector3(1.1f, 0.05f, 0.1f), 26f),
                    (HumanBodyBones.RightHand, new Vector3(0.75f, 0.05f, 0.35f), 24f), (HumanBodyBones.RightHand, new Vector3(-0.55f, -0.25f, 0.65f), 24f),
                    (HumanBodyBones.LeftHand, new Vector3(-0.75f, 0.05f, 0.35f), 24f), (HumanBodyBones.LeftHand, new Vector3(0.55f, 0.20f, 0.65f), 24f),
                    (HumanBodyBones.Chest, new Vector3(-0.2f, 0f, 1.5f), 30f), (HumanBodyBones.Chest, new Vector3(0.2f, 0.1f, -1.5f), 30f),
                    (HumanBodyBones.RightFoot, new Vector3(0.8f, 0.4f, 0.8f), 32f), (HumanBodyBones.LeftFoot, new Vector3(-0.8f, 0.4f, 0.8f), 32f)
                };
                Transform person = Soldiers.Model(null, null, side, "idle aiming", 0.3f, "Checked");
                person.SetPositionAndRotation(place, turn);
                var sheet = new Texture2D(W * 5, H * 2, TextureFormat.RGB24, false);
                for (int i = 0; i < spots.Count; i++)
                {
                    Vector3 at = person.GetComponent<Animator>().GetBoneTransform(spots[i].bone).position + (spots[i].bone == HumanBodyBones.Head ? Vector3.up * 0.06f : Vector3.zero);
                    Picture(sheet, i % 5, 1 - i / 5, at + turn * spots[i].from, at, spots[i].field, null);
                }
                Save(sheet, $"{side.ToLower()}_details");
            }
            else
            {
                var sheet = new Texture2D(W * Moves.Length, H * 3, TextureFormat.RGB24, false);
                for (int m = 0; m < Moves.Length; m++)
                {
                    float time = SoldierMoves.Get(Moves[m].move).length * Moves[m].part;
                    Transform person = Soldiers.Model(null, null, side, Moves[m].move, time, "Checked");
                    person.SetPositionAndRotation(place, turn);
                    var animator = person.GetComponent<Animator>();
                    Vector3 hips = animator.GetBoneTransform(HumanBodyBones.Hips).position; hips.y = place.y + 0.92f;
                    var (lean, ahead) = SoldierMoves.Lean(animator);
                    float left = animator.GetBoneTransform(HumanBodyBones.LeftFoot).position.y - place.y, right = animator.GetBoneTransform(HumanBodyBones.RightFoot).position.y - place.y;
                    Transform rifle = person.GetComponentsInChildren<Transform>().First(t => t.name == "Rifle in hands");
                    Vector3 eye = animator.GetBoneTransform(HumanBodyBones.Head).TransformPoint(OperatorImport.Eye), sight = rifle.TransformPoint(RifleModel.Sight);
                    Debug.Log($"[Check] {Moves[m].move,-24} side {lean:0.0} forward {ahead:0.0}, ankles {left:0.00} {right:0.00}, left palm to rifle {Vector3.Distance(Grip.Of(animator, true).at, rifle.TransformPoint(RifleModel.Front)):0.000}, sight under eye {eye.y - sight.y:0.000}, barrel down {-Mathf.Asin(rifle.forward.y) * Mathf.Rad2Deg:0.0}");
                    Picture(sheet, m, 2, hips + turn * new Vector3(0f, 0.1f, 3.2f), hips, 42f, hips);
                    Picture(sheet, m, 1, hips + turn * new Vector3(-3.2f, 0.1f, 0f), hips, 42f, hips);
                    Picture(sheet, m, 0, hips + turn * new Vector3(0f, 0.1f, -3.2f), hips, 42f, hips);
                    UnityEngine.Object.DestroyImmediate(person.gameObject);
                }
                Save(sheet, $"{side.ToLower()}_moves");
            }

            void Picture(Texture2D sheet, int column, int row, Vector3 from, Vector3 to, float field, Vector3? line)
            {
                camera.fieldOfView = field; camera.transform.position = from; camera.transform.LookAt(to);
                camera.Render();
                RenderTexture.active = target;
                sheet.ReadPixels(new Rect(0, 0, W, H), column * W, row * H);
                RenderTexture.active = null;
                if (line == null) return;
                for (int y = 0; y < H; y++) sheet.SetPixel(column * W + W / 2, row * H + y, new Color(1f, 0.1f, 0.1f));
            }

            void Save(Texture2D sheet, string name)
            {
                File.WriteAllBytes(Path.Combine(folder, name + ".jpg"), sheet.EncodeToJPG(90));
                UnityEngine.Object.DestroyImmediate(sheet);
                Debug.Log($"[Check] {name} written");
            }
        }
    }
}
