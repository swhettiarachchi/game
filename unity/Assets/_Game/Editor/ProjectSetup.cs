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
            tags.FindProperty("layers").GetArrayElementAtIndex(Game.Player.GameLayers.Indoor).stringValue = "Indoor";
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
            PlayerSettings.enableFrameTimingStats = true;
            PlayerSettings.Android.optimizedFramePacing = true; // even steps at 30 frames a second
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan, GraphicsDeviceType.OpenGLES3 });
            EditorSettings.serializationMode = SerializationMode.ForceText;

            // Use only the Input System package (0 = old, 1 = new, 2 = both).
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            settings.FindProperty("activeInputHandler").intValue = 1;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Three quality levels, each with its own pipeline asset. GraphicsLevel chooses one on the phone.</summary>
        static void ApplyRenderPipeline()
        {
            const string rendererPath = SettingsFolder + "/URP_Renderer.asset";
            var renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, rendererPath);
                ResourceReloader.ReloadAllNullIn(renderer, "Packages/com.unity.render-pipelines.universal");
            }
            // Forward+ has no per-object light limit, so large floors and walls are lit evenly by indoor lamps.
            renderer.renderingMode = RenderingMode.ForwardPlus;
            EditorUtility.SetDirty(renderer);

            UniversalRenderPipelineAsset low = Pipeline("Low", 2, 1024, 22f, false), medium = Pipeline("Medium", 4, 2048, 48f, true), high = Pipeline("High", 4, 4096, 64f, true);
            GraphicsSettings.defaultRenderPipeline = medium;

            var quality = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
            SerializedProperty levels = quality.FindProperty("m_QualitySettings");
            levels.arraySize = 3;
            Level(0, "Low", low, 0.45f, 2, 0, 3f);
            Level(1, "Medium", medium, 1f, 4, 1, 1f);
            Level(2, "High", high, 1.5f, 4, 1, 1f);
            quality.FindProperty("m_CurrentQuality").intValue = 1;
            SerializedProperty platforms = quality.FindProperty("m_PerPlatformDefaultQuality");
            for (int i = 0; i < platforms.arraySize; i++) platforms.GetArrayElementAtIndex(i).FindPropertyRelative("second").intValue = 1;
            quality.ApplyModifiedPropertiesWithoutUndo();
            QualitySettings.SetQualityLevel(1, true);

            void Level(int index, string name, UniversalRenderPipelineAsset pipeline, float detail, int bones, int anisotropic, float meshDetail)
            {
                SerializedProperty level = levels.GetArrayElementAtIndex(index);
                level.FindPropertyRelative("name").stringValue = name;
                level.FindPropertyRelative("customRenderPipeline").objectReferenceValue = pipeline;
                level.FindPropertyRelative("lodBias").floatValue = detail;
                level.FindPropertyRelative("meshLodThreshold").floatValue = meshDetail;
                level.FindPropertyRelative("skinWeights").intValue = bones;
                level.FindPropertyRelative("anisotropicTextures").intValue = anisotropic;
                level.FindPropertyRelative("globalTextureMipmapLimit").intValue = 0;
                level.FindPropertyRelative("vSyncCount").intValue = 0;
            }

            UniversalRenderPipelineAsset Pipeline(string name, int samples, int shadowMap, float shadowDistance, bool soft)
            {
                string path = $"{SettingsFolder}/URP_{name}.asset";
                var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(path);
                if (pipeline == null) AssetDatabase.CreateAsset(pipeline = UniversalRenderPipelineAsset.Create(renderer), path);
                pipeline.supportsHDR = true;
                pipeline.renderScale = 1f;
                pipeline.upscalingFilter = UpscalingFilterSelection.Linear;
                pipeline.msaaSampleCount = samples;
                pipeline.shadowDistance = shadowDistance;
                pipeline.shadowCascadeCount = 1;
                pipeline.mainLightShadowmapResolution = shadowMap;
                pipeline.shadowDepthBias = 0.8f;
                pipeline.shadowNormalBias = 0.6f;
                pipeline.colorGradingLutSize = name == "Low" ? 16 : 32;
                var options = new SerializedObject(pipeline);
                options.FindProperty("m_SoftShadowsSupported").boolValue = soft;
                options.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(pipeline);
                return pipeline;
            }
        }

        static void CreateBootScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, BootScene);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(BootScene, true) };
        }
    }
}
