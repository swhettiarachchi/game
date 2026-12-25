using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>
    /// Imports the soldiers and their moves from Mixamo. The files are not in Git (licence), so everything here
    /// must also cope with an empty folder. Run tools/unity.ps1 -Action Soldiers after adding files.
    /// </summary>
    public static class SoldierImport
    {
        public const string Folder = "Assets/_Game/Art/Characters/Mixamo", ControllerPath = Folder + "/Soldier.controller";
        public static readonly string[] Bodies = { "Ally", "Enemy" };
        public static bool Ready => Bodies.All(b => File.Exists($"{Folder}/{b}.fbx")) && File.Exists(ControllerPath) && File.Exists(OperatorImport.PrefabPath) && RifleModel.Ready;

        public static string MeshPath(string body) => $"{Folder}/{body} meshes.asset";

        public static void Import()
        {
            AssetDatabase.Refresh();
            var report = new StringBuilder("[Soldiers]\n");
            foreach (string body in Bodies)
            {
                foreach (string old in Directory.GetFiles(Folder, $"{body} *.mat")) AssetDatabase.DeleteAsset(old.Replace('\\', '/'));
                string path = $"{Folder}/{body}.fbx";
                var importer = (ModelImporter)AssetImporter.GetAtPath(path);
                importer.animationType = ModelImporterAnimationType.Human;
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                importer.importAnimation = false;
                importer.importBlendShapes = importer.importCameras = importer.importLights = false;
                importer.meshCompression = ModelImporterMeshCompression.Medium;
                importer.maxBonesPerVertex = 4;
                importer.SaveAndReimport();
                string textures = $"{Folder}/{body} textures";
                Directory.CreateDirectory(textures);
                importer.ExtractTextures(textures);
                AssetDatabase.Refresh();
                importer.SaveAndReimport();

                var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Avatar avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
                if (avatar == null || !avatar.isHuman || !avatar.isValid) throw new InvalidOperationException($"{body} has no usable human skeleton");
                foreach (SkinnedMeshRenderer skin in model.GetComponentsInChildren<SkinnedMeshRenderer>())
                    report.AppendLine($"{body}: {skin.name}, {skin.sharedMesh.triangles.Length / 3} triangles, {skin.bones.Length} bones, size {skin.sharedMesh.bounds.size}, materials {string.Join(" + ", skin.sharedMaterials.Select(m => $"{m.name} [{m.shader.name}]"))}");

                // One light body with our own materials replaces the heavy original
                SkinnedMeshRenderer original = model.GetComponentsInChildren<SkinnedMeshRenderer>().Single();
                string library = MeshPath(body);
                AssetDatabase.DeleteAsset(library);
                Mesh[] light = SoldierSkins.LightMeshes(original.sharedMesh, body);
                AssetDatabase.CreateAsset(light[0], library);
                foreach (Mesh mesh in light.Skip(1)) AssetDatabase.AddObjectToAsset(mesh, library);
                report.AppendLine($"{body} levels: {string.Join(", ", light.Select(m => $"{m.triangles.Length / 3} triangles / {m.vertexCount} vertices"))}");
                foreach (Material part in original.sharedMaterials)
                {
                    // Named Ch15_body, Ch15_body1 ... and painted on Ch15_1001, Ch15_1002 ... in the same order
                    string number = part.name.Substring(part.name.IndexOf("_body", StringComparison.Ordinal) + 5);
                    string set = $"{part.name.Substring(0, part.name.IndexOf('_'))}_{1001 + (number.Length == 0 ? 0 : int.Parse(number))}";
                    AssetDatabase.RenameAsset(AssetDatabase.GetAssetPath(SoldierSkins.Material(body, textures, set)), $"{body} {part.name}");
                    report.AppendLine($"{body} {part.name} uses {set}");
                }
            }

            Avatar source = AssetDatabase.LoadAllAssetsAtPath($"{Folder}/Ally.fbx").OfType<Avatar>().First();
            var clips = new List<AnimationClip>();
            foreach (string path in Directory.GetFiles($"{Folder}/Moves", "*.fbx").Select(p => p.Replace('\\', '/')).OrderBy(p => p, StringComparer.Ordinal))
            {
                string name = Path.GetFileNameWithoutExtension(path);
                var importer = (ModelImporter)AssetImporter.GetAtPath(path);
                importer.animationType = ModelImporterAnimationType.Human;
                importer.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
                importer.sourceAvatar = source;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.animationCompression = ModelImporterAnimationCompression.Optimal;
                ModelImporterClipAnimation[] parts = importer.defaultClipAnimations;
                if (parts.Length != 1) throw new InvalidOperationException($"{name} has {parts.Length} clips, expected one");
                parts[0].name = name;
                parts[0].loopTime = name.StartsWith("idle") || name.StartsWith("walk") || name.StartsWith("run") || name.StartsWith("sprint");
                parts[0].lockRootRotation = parts[0].lockRootHeightY = true;
                parts[0].keepOriginalOrientation = parts[0].keepOriginalPositionY = true;
                importer.clipAnimations = parts;
                importer.SaveAndReimport();
                clips.Add(AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().First(c => c.name == name));
            }
            AssetDatabase.DeleteAsset(ControllerPath);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            AnimatorStateMachine states = controller.layers[0].stateMachine;
            foreach (AnimationClip clip in clips)
            {
                AnimatorState state = states.AddState(clip.name);
                state.motion = clip;
                if (clip.name == "idle aiming") states.defaultState = state;
                report.AppendLine($"{clip.name}: {clip.length:0.00} s, {(clip.isLooping ? "loops" : "once")}");
            }
            AssetDatabase.SaveAssets();
            Debug.Log(report);
        }
    }
}
