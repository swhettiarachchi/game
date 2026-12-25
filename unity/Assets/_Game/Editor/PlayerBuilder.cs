using System.IO;
using Game.Player;
using Game.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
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

        /// <summary>Every rect has a place for portrait and one for landscape. One unit is about one dp.</summary>
        static TouchControls BuildHud()
        {
            Sprite circle = LoadOrDrawSprite(CirclePath, 0f), ring = LoadOrDrawSprite(RingPath, 0.93f);
            var root = new GameObject("HUD", typeof(Canvas), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            RectTransform content = Full("Content", root.transform);
            var contentGroup = content.gameObject.AddComponent<CanvasGroup>();

            // Playing
            RectTransform hud = Full("Playing", content), hudSafe = Safe(hud);
            RectTransform crouch = Rect("Crouch", hudSafe);
            Place(crouch, new Vector2(1f, 0f), new Vector2(-52f, 60f), new Vector2(64f, 64f),
                          new Vector2(1f, 0f), new Vector2(-52f, 48f), new Vector2(60f, 60f));
            AddImage(crouch, ring, 0.85f);
            RectTransform icon = Rect("Icon", crouch); // a down arrow made of two bars
            icon.sizeDelta = new Vector2(28f, 28f);
            Bar(icon, new Vector2(-6f, 0f), 20f, -45f);
            Bar(icon, new Vector2(6f, 0f), 20f, 45f);
            RectTransform pause = Rect("Pause", hudSafe);
            Place(pause, new Vector2(1f, 1f), new Vector2(-40f, -40f), new Vector2(54f, 54f),
                         new Vector2(1f, 1f), new Vector2(-46f, -38f), new Vector2(54f, 54f));
            Image pauseArea = AddImage(pause, circle, 0.10f);
            Bar(pause, new Vector2(-5f, 0f), 18f, 90f);
            Bar(pause, new Vector2(5f, 0f), 18f, 90f);

            RectTransform stick = Rect("Stick", hud);
            var stickGroup = stick.gameObject.AddComponent<CanvasGroup>();
            stickGroup.alpha = 0f;
            RectTransform stickRing = Rect("Ring", stick), knob = Rect("Knob", stick);
            AddImage(stickRing, ring, 0.55f);
            AddImage(knob, circle, 0.75f);

            // Pause menu: one column upright, two columns sideways
            RectTransform menu = Full("Pause menu", content);
            Shade(menu, 0.72f);
            RectTransform menuSafe = Safe(menu);
            Vector2 middle = Vector2.one * 0.5f;
            Place(Label("Title", menuSafe, "PAUSED", 34, TextAnchor.MiddleCenter), middle, new Vector2(0f, 176f), new Vector2(300f, 48f), middle, new Vector2(-165f, 56f), new Vector2(280f, 48f));
            Button resume = Press("Continue", menuSafe, "Continue", Color.white, Dark);
            Place((RectTransform)resume.transform, middle, new Vector2(0f, 92f), new Vector2(292f, 60f), middle, new Vector2(-165f, -20f), new Vector2(250f, 60f));
            Place(Label("Direction", menuSafe, "Screen direction", 18, TextAnchor.MiddleCenter), middle, new Vector2(0f, 14f), new Vector2(300f, 30f), middle, new Vector2(165f, 114f), new Vector2(280f, 30f));
            string[] names = { "Auto", "Portrait only", "Landscape only" };
            var choices = new Button[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                choices[i] = Press(names[i], menuSafe, names[i], new Color(1f, 1f, 1f, 0.14f), Color.white);
                Place((RectTransform)choices[i].transform, middle, new Vector2(0f, -36f - i * 62f), new Vector2(292f, 54f), middle, new Vector2(165f, 66f - i * 62f), new Vector2(250f, 54f));
            }

            // After a turn during a fight
            RectTransform tap = Full("Tap to continue", content);
            Image tapArea = Shade(tap, 0.55f);
            var tapButton = tap.gameObject.AddComponent<Button>();
            tapButton.targetGraphic = tapArea;
            tapButton.transition = Selectable.Transition.None;
            Place(Label("Prompt", Safe(tap), "Tap to continue", 28, TextAnchor.MiddleCenter), middle, Vector2.zero, new Vector2(310f, 60f), middle, Vector2.zero, new Vector2(420f, 60f));

            var controls = root.AddComponent<TouchControls>();
            Set(controls, "canvas", canvas);
            Set(controls, "crouchButton", crouch);
            SetAll(controls, "menuButtons", new Object[] { pause });
            var stickView = stick.gameObject.AddComponent<StickView>();
            Set(stickView, "controls", controls);
            Set(stickView, "ring", stickRing);
            Set(stickView, "knob", knob);
            Set(stickView, "group", stickGroup);
            Set(stickView, "canvas", canvas);

            var direction = root.AddComponent<ScreenDirection>();
            Set(direction, "canvas", canvas);
            Set(direction, "content", contentGroup);
            SetAll(direction, "safeAreas", root.GetComponentsInChildren<SafeArea>(true));
            SetAll(direction, "rects", root.GetComponentsInChildren<TwoWayRect>(true));

            var pauseButton = pause.gameObject.AddComponent<Button>();
            pauseButton.targetGraphic = pauseArea;
            pauseArea.raycastTarget = true;
            var pauseMenu = root.AddComponent<PauseMenu>();
            Set(pauseMenu, "direction", direction);
            Set(pauseMenu, "controls", controls);
            Set(pauseMenu, "hud", hud.gameObject);
            Set(pauseMenu, "menu", menu.gameObject);
            Set(pauseMenu, "tapPrompt", tap.gameObject);
            Set(pauseMenu, "pauseButton", pauseButton);
            Set(pauseMenu, "continueButton", resume);
            Set(pauseMenu, "tapButton", tapButton);
            SetAll(pauseMenu, "choices", choices);
            menu.gameObject.SetActive(false);
            tap.gameObject.SetActive(false);
            return controls;
        }

        static readonly Color Dark = new Color(0.07f, 0.09f, 0.13f);

        static RectTransform Full(string name, Transform parent)
        {
            RectTransform rect = Rect(name, parent);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        static RectTransform Safe(Transform parent)
        {
            RectTransform rect = Full("SafeArea", parent);
            rect.gameObject.AddComponent<SafeArea>();
            return rect;
        }

        static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size, Vector2 wideAnchor, Vector2 widePosition, Vector2 wideSize)
        {
            var places = rect.gameObject.AddComponent<TwoWayRect>();
            places.Set(new TwoWayRect.Place { anchor = anchor, position = position, size = size },
                       new TwoWayRect.Place { anchor = wideAnchor, position = widePosition, size = wideSize });
            places.Apply(false);
        }

        static Image Shade(RectTransform rect, float alpha)
        {
            Image image = AddImage(rect, null, 1f);
            image.color = new Color(0.03f, 0.045f, 0.075f, alpha);
            image.raycastTarget = true;
            return image;
        }

        static RectTransform Label(string name, Transform parent, string words, int size, TextAnchor align)
        {
            RectTransform rect = Rect(name, parent);
            var text = rect.gameObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = words;
            text.fontSize = size;
            text.alignment = align;
            text.color = Color.white;
            text.raycastTarget = false;
            return rect;
        }

        static Button Press(string name, Transform parent, string words, Color fill, Color ink)
        {
            RectTransform rect = Rect(name, parent);
            Image image = AddImage(rect, null, 1f);
            image.color = fill;
            image.raycastTarget = true;
            RectTransform label = Label("Text", rect, words, 20, TextAnchor.MiddleCenter);
            label.anchorMin = Vector2.zero;
            label.anchorMax = Vector2.one;
            label.offsetMin = label.offsetMax = Vector2.zero;
            label.GetComponent<Text>().color = ink;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            return button;
        }

        static void Bar(RectTransform parent, Vector2 position, float length, float angle)
        {
            RectTransform bar = Rect("Bar", parent);
            bar.sizeDelta = new Vector2(length, 3.5f);
            bar.anchoredPosition = position;
            bar.localRotation = Quaternion.Euler(0f, 0f, angle);
            AddImage(bar, null, 0.95f);
        }

        static RectTransform Rect(string name, Transform parent)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            return rect;
        }

        static Image AddImage(RectTransform rect, Sprite sprite, float alpha)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = new Color(1f, 1f, 1f, alpha);
            image.raycastTarget = false;
            return image;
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

        static void SetAll(Object target, string field, Object[] values)
        {
            var data = new SerializedObject(target);
            SerializedProperty list = data.FindProperty(field);
            if (list == null) throw new System.ArgumentException($"{target.GetType().Name} has no field '{field}'");
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            data.ApplyModifiedPropertiesWithoutUndo();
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
