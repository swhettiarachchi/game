using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Game.EditorTools
{
    /// <summary>Applies every project setting from code, so setup can be repeated at any time.</summary>
    public static class ProjectSetup
    {
        public const string BootScene = "Assets/_Game/Scenes/Boot.unity";
        const string SettingsFolder = "Assets/_Game/Settings";

        [MenuItem("Game/Apply Project Setup")]
        public static void Apply()
        {
            Directory.CreateDirectory(SettingsFolder);
            Directory.CreateDirectory(Path.GetDirectoryName(BootScene));
            AssetDatabase.Refresh();
            ApplyPlayerSettings();
            NameLayers();
            ApplyRenderPipeline();
            CreateBootScene();
            AssetDatabase.SaveAssets();
            Debug.Log("[ProjectSetup] done");
        }

        static void NameLayers()
        {
            var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            tags.FindProperty("layers").GetArrayElementAtIndex(Game.Player.GameLayers.Soldier).stringValue = "Soldier";
            tags.ApplyModifiedPropertiesWithoutUndo();
        }

        static void ApplyPlayerSettings()
        {
            PlayerSettings.companyName = "Silent Radar";
            PlayerSettings.productName = "Silent Radar";
            PlayerSettings.bundleVersion = "0.0.1";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.silentradar.game");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)28;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.Android.autoRotationBehavior = AndroidAutoRotationBehavior.User; // follow the phone's rotation lock
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
            EditorSettings.serializationMode = SerializationMode.ForceText;

            // Use only the Input System package (0 = old, 1 = new, 2 = both).
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            settings.FindProperty("activeInputHandler").intValue = 1;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        static void ApplyRenderPipeline()
        {
            string assetPath = SettingsFolder + "/URP_Medium.asset";
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(assetPath);
            if (pipeline == null)
            {
                var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, SettingsFolder + "/URP_Renderer.asset");
                ResourceReloader.ReloadAllNullIn(renderer, "Packages/com.unity.render-pipelines.universal");
                pipeline = UniversalRenderPipelineAsset.Create(renderer);
                AssetDatabase.CreateAsset(pipeline, assetPath);
            }
            // Forward+ has no per-object light limit, so large floors and walls are lit evenly by indoor lamps.
            var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(SettingsFolder + "/URP_Renderer.asset");
            rendererData.renderingMode = RenderingMode.ForwardPlus;
            EditorUtility.SetDirty(rendererData);
            pipeline.supportsHDR = true;
            pipeline.msaaSampleCount = 4;
            QualitySettings.lodBias = 1f;
            pipeline.shadowDistance = 48f;
            pipeline.shadowCascadeCount = 1;
            pipeline.mainLightShadowmapResolution = 2048;
            pipeline.shadowDepthBias = 0.8f;
            pipeline.shadowNormalBias = 0.6f;
            var options = new SerializedObject(pipeline);
            options.FindProperty("m_SoftShadowsSupported").boolValue = true;
            options.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(pipeline);
            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
        }

        static void CreateBootScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, BootScene);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(BootScene, true) };
        }
    }
}
