using System.IO;
using Game.Player;
using Game.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Game.EditorTools
{
    /// <summary>Creates the player, the camera and the touch HUD, and connects them.</summary>
    public static class PlayerBuilder
    {
        const string SettingsPath = "Assets/_Game/Settings/Movement.asset";
        const string CirclePath = "Assets/_Game/UI/Circle.png";
        const string RingPath = "Assets/_Game/UI/Ring.png";

        public static Transform Build(Vector3 position, Vector3 lookAt)
        {
            var player = new GameObject("Player") { layer = 2 };
            player.transform.position = position + Vector3.up * 0.1f;
            player.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(lookAt - position, Vector3.up));
            var body = player.AddComponent<CharacterController>();
            body.radius = 0.35f;
            body.height = 1.8f;
            body.center = Vector3.up * 0.9f;
            body.stepOffset = 0.35f;
            body.slopeLimit = 50f;

            var eye = new GameObject("View") { tag = "MainCamera" };
            eye.transform.SetParent(player.transform, false);
            eye.transform.localPosition = Vector3.up * 1.66f;
            var camera = eye.AddComponent<Camera>();
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 1200f;
            camera.fieldOfView = 78f;
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            eye.AddComponent<AudioListener>();

            TouchControls controls = BuildHud();
            var motor = player.AddComponent<PlayerMotor>();
            Set(motor, "settings", LoadOrCreateSettings());
            Set(motor, "inputSource", controls);
            var view = eye.AddComponent<PlayerView>();
            Set(view, "motor", motor);
            Set(view, "inputSource", controls);
            Set(view, "view", camera);
            return eye.transform;
        }

        static TouchControls BuildHud()
        {
            Sprite circle = LoadOrDrawSprite(CirclePath, 0f), ring = LoadOrDrawSprite(RingPath, 0.93f);
            var root = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(400f, 880f); // about one unit per dp
            scaler.matchWidthOrHeight = 0f;

            RectTransform safe = Rect("SafeArea", root.transform);
            safe.anchorMin = Vector2.zero;
            safe.anchorMax = Vector2.one;
            safe.offsetMin = safe.offsetMax = Vector2.zero;
            safe.gameObject.AddComponent<SafeArea>();

            RectTransform crouch = Rect("Crouch", safe);
            crouch.anchorMin = crouch.anchorMax = new Vector2(1f, 0f);
            crouch.anchoredPosition = new Vector2(-52f, 60f);
            crouch.sizeDelta = new Vector2(64f, 64f);
            AddImage(crouch, ring, 0.85f);
            RectTransform icon = Rect("Icon", crouch); // a down arrow made of two bars
            icon.sizeDelta = new Vector2(28f, 28f);
            Bar(icon, -45f, 6f);
            Bar(icon, 45f, -6f);

            RectTransform stick = Rect("Stick", root.transform);
            var group = stick.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            RectTransform stickRing = Rect("Ring", stick), knob = Rect("Knob", stick);
            AddImage(stickRing, ring, 0.55f);
            AddImage(knob, circle, 0.75f);

            var controls = root.AddComponent<TouchControls>();
            Set(controls, "crouchButton", crouch);
            var stickView = stick.gameObject.AddComponent<StickView>();
            Set(stickView, "controls", controls);
            Set(stickView, "ring", stickRing);
            Set(stickView, "knob", knob);
            Set(stickView, "group", group);
            Set(stickView, "canvas", canvas);
            return controls;

            void Bar(RectTransform parent, float angle, float x)
            {
                RectTransform bar = Rect("Bar", parent);
                bar.sizeDelta = new Vector2(20f, 3.5f);
                bar.anchoredPosition = new Vector2(-x, 0f);
                bar.localRotation = Quaternion.Euler(0f, 0f, angle);
                AddImage(bar, null, 0.95f);
            }
        }

        static RectTransform Rect(string name, Transform parent)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            return rect;
        }

        static void AddImage(RectTransform rect, Sprite sprite, float alpha)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = new Color(1f, 1f, 1f, alpha);
            image.raycastTarget = false;
        }

        static MovementSettings LoadOrCreateSettings()
        {
            var settings = AssetDatabase.LoadAssetAtPath<MovementSettings>(SettingsPath);
            if (settings != null) return settings;
            settings = ScriptableObject.CreateInstance<MovementSettings>();
            AssetDatabase.CreateAsset(settings, SettingsPath);
            return settings;
        }

        /// <summary>Draws a smooth white disc, or a ring when hole is above zero.</summary>
        static Sprite LoadOrDrawSprite(string path, float hole)
        {
            if (!File.Exists(path))
            {
                const int size = 256;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float r = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), Vector2.one * (size * 0.5f));
                        float outer = Mathf.Clamp01(size * 0.5f - 1f - r);
                        float inner = hole > 0f ? Mathf.Clamp01(r - size * 0.5f * hole) : 1f;
                        texture.SetPixel(x, y, new Color(1f, 1f, 1f, outer * inner));
                    }
                File.WriteAllBytes(path, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static void Set(Object target, string field, Object value)
        {
            var data = new SerializedObject(target);
            SerializedProperty property = data.FindProperty(field);
            if (property == null) throw new System.ArgumentException($"{target.GetType().Name} has no field '{field}'");
            property.objectReferenceValue = value;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
