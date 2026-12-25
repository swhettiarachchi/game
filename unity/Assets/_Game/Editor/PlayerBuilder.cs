using System.IO;
using Game.Player;
using Game.UI;
using Game.Weapons;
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
            var health = player.AddComponent<PlayerHealth>();
            Set(controls.GetComponent<PauseMenu>(), "health", health);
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
            Place(crouch, new Vector2(1f, 0f), new Vector2(-152f, 66f), new Vector2(58f, 58f),
                          new Vector2(1f, 0f), new Vector2(-186f, 94f), new Vector2(58f, 58f));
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

            // Weapon buttons. Portrait: under the right thumb. Landscape: in a curve around the fire button.
            Vector2 lowRight = new Vector2(1f, 0f);
            RectTransform fire = Rect("Fire", hudSafe), fire2 = Rect("Fire 2", hudSafe), aim = Rect("Aim", hudSafe), reload = Rect("Reload", hudSafe), ammo = Rect("Ammo", hudSafe);
            Place(fire, lowRight, new Vector2(-70f, 112f), new Vector2(84f, 84f), lowRight, new Vector2(-92f, 94f), new Vector2(88f, 88f));
            Place(fire2, Vector2.up, Vector2.zero, Vector2.zero, Vector2.up, new Vector2(74f, -74f), new Vector2(68f, 68f));
            Place(aim, lowRight, new Vector2(-54f, 204f), new Vector2(62f, 62f), lowRight, new Vector2(-60f, 182f), new Vector2(62f, 62f));
            Place(reload, lowRight, new Vector2(-150f, 154f), new Vector2(54f, 54f), lowRight, new Vector2(-150f, 174f), new Vector2(54f, 54f));
            Place(ammo, lowRight, new Vector2(-72f, 258f), new Vector2(116f, 32f), lowRight, new Vector2(-92f, 26f), new Vector2(116f, 32f));
            Image fireFill = FireLook(fire), fireFill2 = FireLook(fire2);
            AddImage(aim, ring, 0.85f);
            RectTransform scope = Rect("Icon", aim);
            scope.sizeDelta = new Vector2(26f, 26f);
            AddImage(scope, ring, 0.95f);
            foreach (int turn in new[] { 0, 90, 180, 270 }) Bar(scope, Quaternion.Euler(0f, 0f, turn) * Vector3.right * 12f, 9f, turn);
            AddImage(reload, ring, 0.85f);
            RectTransform clip = Rect("Icon", reload); // a magazine with an arrow going up into the gun
            clip.sizeDelta = new Vector2(24f, 28f);
            foreach (int s in new[] { -1, 1 }) { Bar(clip, new Vector2(s * 6f, -3f), 18f, 90f); Bar(clip, new Vector2(s * 3.6f, 10f), 9f, s * -45f); }
            Bar(clip, new Vector2(0f, -12f), 15f, 0f);
            RectTransform turnRing = Rect("Progress", reload);
            turnRing.sizeDelta = new Vector2(54f, 54f);
            Image reloadRing = AddImage(turnRing, ring, 1f);
            reloadRing.color = new Color(1f, 0.72f, 0.36f);
            reloadRing.type = Image.Type.Filled;
            reloadRing.fillMethod = Image.FillMethod.Radial360;
            reloadRing.fillOrigin = (int)Image.Origin360.Top;
            reloadRing.fillAmount = 0f;
            RectTransform inGun = Label("In gun", ammo, "30", 28, TextAnchor.MiddleRight), spare = Label("Spare", ammo, "150", 17, TextAnchor.MiddleLeft);
            inGun.sizeDelta = spare.sizeDelta = new Vector2(56f, 36f);
            inGun.anchoredPosition = new Vector2(-32f, 0f);
            spare.anchoredPosition = new Vector2(34f, -2f);
            Bar(ammo, Vector2.zero, 20f, 70f);

            RectTransform auto = Rect("Auto shoot switch", hudSafe);
            Place(auto, lowRight, new Vector2(-134f, 215f), new Vector2(50f, 50f), lowRight, new Vector2(-213f, 164f), new Vector2(50f, 50f));
            Image autoArea = AddImage(auto, ring, 0.85f);
            autoArea.raycastTarget = true;
            RectTransform autoWord = Label("Word", auto, "AUTO", 13, TextAnchor.MiddleCenter);
            autoWord.sizeDelta = new Vector2(50f, 24f);

            // Middle of the screen
            RectTransform cross = Rect("Crosshair", hud);
            var crossGroup = cross.gameObject.AddComponent<CanvasGroup>();
            var crossBars = new Object[4];
            for (int i = 0; i < 4; i++) crossBars[i] = Bar(cross, Vector2.zero, 8f, i * 90f, 2f);
            RectTransform dot = Rect("Sight dot", hud);
            dot.sizeDelta = new Vector2(5f, 5f);
            Image dotImage = AddImage(dot, circle, 0f);
            dotImage.color = new Color(1f, 0.16f, 0.10f, 0f);
            RectTransform marker = Rect("Hit marker", hud);
            var markerGroup = marker.gameObject.AddComponent<CanvasGroup>();
            markerGroup.alpha = 0f;
            var hitBars = new Object[4];
            for (int i = 0; i < 4; i++) hitBars[i] = Bar(marker, Quaternion.Euler(0f, 0f, 45f + i * 90f) * Vector3.right * 15f, 12f, 45f + i * 90f, 2.4f).GetComponent<Image>();
            RectTransform edge = Full("Hurt edge", hud);
            edge.SetAsFirstSibling();
            Image edgeImage = AddImage(edge, LoadOrDrawEdge(), 0f);
            edgeImage.color = new Color(0.62f, 0.05f, 0.03f, 0f);
            var arcs = new Object[4];
            for (int i = 0; i < arcs.Length; i++)
            {
                RectTransform arc = Rect("Hurt from", hud);
                arc.gameObject.AddComponent<CanvasGroup>().alpha = 0f;
                RectTransform piece = Rect("Arc", arc);
                piece.sizeDelta = new Vector2(210f, 210f);
                piece.localRotation = Quaternion.Euler(0f, 0f, 24f);
                Image arcImage = AddImage(piece, ring, 0.9f);
                arcImage.color = new Color(1f, 0.30f, 0.22f, 0.9f);
                arcImage.type = Image.Type.Filled;
                arcImage.fillMethod = Image.FillMethod.Radial360;
                arcImage.fillOrigin = (int)Image.Origin360.Top;
                arcImage.fillAmount = 48f / 360f;
                arcs[i] = arc;
            }
            RectTransform noticeTurn = Rect("Noticed by", hud), noticePiece = Rect("Arc", noticeTurn);
            noticePiece.sizeDelta = new Vector2(148f, 148f);
            Image noticeArc = AddImage(noticePiece, ring, 0.95f);
            noticeArc.type = Image.Type.Filled;
            noticeArc.fillMethod = Image.FillMethod.Radial360;
            noticeArc.fillOrigin = (int)Image.Origin360.Top;
            noticeTurn.gameObject.SetActive(false);
            var markers = new Object[4];
            for (int i = 0; i < markers.Length; i++)
            {
                RectTransform side = Rect("Enemy outside", hud);
                foreach (int s in new[] { -1, 1 }) Bar(side, new Vector2(0f, s * 6f), 18f, s * -45f, 4f).GetComponent<Image>().color = new Color(1f, 0.30f, 0.22f, 0.95f);
                side.gameObject.SetActive(false);
                markers[i] = side;
            }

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
            Place(Label("Title", menuSafe, "PAUSED", 34, TextAnchor.MiddleCenter), middle, new Vector2(0f, 292f), new Vector2(300f, 48f), middle, new Vector2(-165f, 122f), new Vector2(280f, 48f));
            Button resume = Press("Continue", menuSafe, "Continue", Color.white, Dark);
            Place((RectTransform)resume.transform, middle, new Vector2(0f, 224f), new Vector2(292f, 60f), middle, new Vector2(-165f, 54f), new Vector2(250f, 60f));
            Place(Label("Direction", menuSafe, "Screen direction", 18, TextAnchor.MiddleCenter), middle, new Vector2(0f, 162f), new Vector2(300f, 30f), middle, new Vector2(165f, 114f), new Vector2(280f, 30f));
            string[] names = { "Auto", "Portrait only", "Landscape only" };
            var choices = new Button[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                choices[i] = Press(names[i], menuSafe, names[i], new Color(1f, 1f, 1f, 0.14f), Color.white);
                Place((RectTransform)choices[i].transform, middle, new Vector2(0f, 116f - i * 60f), new Vector2(292f, 54f), middle, new Vector2(165f, 66f - i * 62f), new Vector2(250f, 54f));
            }

            Color quiet = new Color(1f, 1f, 1f, 0.14f);
            Button shooting = Row("Shooting", menuSafe, "Shooting", 0f, -76f, -165f, -20f), graphicsLevel = Row("Graphics", menuSafe, "Graphics: auto (medium)", 0f, -136f, -165f, -82f), music = Row("Music", menuSafe, "Music: full", 0f, -196f, -165f, -144f);

            // Second page of the menu: everything about shooting
            RectTransform page = Full("Shooting page", content);
            Shade(page, 0.72f);
            RectTransform pageSafe = Safe(page);
            Place(Label("Title", pageSafe, "SHOOTING", 34, TextAnchor.MiddleCenter), middle, new Vector2(0f, 270f), new Vector2(300f, 48f), middle, new Vector2(0f, 134f), new Vector2(300f, 48f));
            Button autoShoot = Row("Auto shoot", pageSafe, "Auto shoot: when aiming", 0f, 200f, -165f, 74f), autoHidden = Row("Auto shoot while hidden", pageSafe, "Auto shoot while hidden: off", 0f, 140f, -165f, 12f), autoDelay = Row("Auto shoot delay", pageSafe, "Auto shoot delay: normal", 0f, 80f, -165f, -50f),
                autoReload = Row("Auto reload", pageSafe, "Auto reload: when empty", 0f, 20f, 165f, 74f), aimHelp = Row("Aim help", pageSafe, "Aim help: full", 0f, -40f, 165f, 12f), secondFire = Row("Second fire", pageSafe, "Second fire button: on", 0f, -100f, 165f, -50f);
            Button back = Press("Back", pageSafe, "Back", Color.white, Dark);
            Place((RectTransform)back.transform, middle, new Vector2(0f, -176f), new Vector2(292f, 60f), middle, new Vector2(0f, -124f), new Vector2(250f, 60f));

            Button Row(string name, Transform parent, string words, float x, float y, float wideX, float wideY)
            {
                Button row = Press(name, parent, words, quiet, Color.white);
                row.GetComponentInChildren<Text>().fontSize = 18;
                Place((RectTransform)row.transform, middle, new Vector2(x, y), new Vector2(292f, 54f), middle, new Vector2(wideX, wideY), new Vector2(260f, 54f));
                return row;
            }

            // The player is down
            RectTransform down = Full("Down", content);
            Image downArea = Shade(down, 0.78f);
            var downButton = down.gameObject.AddComponent<Button>();
            downButton.targetGraphic = downArea;
            downButton.transition = Selectable.Transition.None;
            RectTransform downSafe = Safe(down);
            Place(Label("You are down", downSafe, "YOU ARE DOWN", 34, TextAnchor.MiddleCenter), middle, new Vector2(0f, 40f), new Vector2(330f, 50f), middle, new Vector2(0f, 30f), new Vector2(420f, 50f));
            Place(Label("Again", downSafe, "Tap to try again", 22, TextAnchor.MiddleCenter), middle, new Vector2(0f, -20f), new Vector2(310f, 40f), middle, new Vector2(0f, -28f), new Vector2(420f, 40f));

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
            SetAll(controls, "fireButtons", new Object[] { fire, fire2 });
            Set(controls, "aimButton", aim);
            Set(controls, "reloadButton", reload);
            SetAll(controls, "menuButtons", new Object[] { pause, auto });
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
            var autoButton = auto.gameObject.AddComponent<Button>();
            autoButton.targetGraphic = autoArea;
            autoButton.transition = Selectable.Transition.None; // AutoShootButton colours it
            var autoSwitch = auto.gameObject.AddComponent<AutoShootButton>();
            Set(autoSwitch, "button", autoButton);
            SetAll(autoSwitch, "parts", new Object[] { autoArea, autoWord.GetComponent<Text>() });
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
            Set(pauseMenu, "downPrompt", down.gameObject);
            Set(pauseMenu, "downButton", downButton);
            Set(pauseMenu, "shootingPage", page.gameObject);
            Set(pauseMenu, "shooting", shooting);
            Set(pauseMenu, "back", back);
            Set(pauseMenu, "autoShoot", autoShoot);
            Set(pauseMenu, "autoHidden", autoHidden);
            Set(pauseMenu, "autoDelay", autoDelay);
            Set(pauseMenu, "autoReload", autoReload);
            Set(pauseMenu, "aimHelp", aimHelp);
            Set(pauseMenu, "secondFire", secondFire);
            Set(pauseMenu, "graphicsLevel", graphicsLevel);
            Set(pauseMenu, "music", music);
            Set(pauseMenu, "secondFireButton", fire2.GetComponent<TwoWayRect>());
            down.gameObject.SetActive(false);

            var combat = root.AddComponent<CombatHud>();
            Set(combat, "canvas", canvas);
            Set(combat, "controls", controls);
            Set(combat, "cross", crossGroup);
            SetAll(combat, "crossBars", crossBars);
            Set(combat, "dot", dotImage);
            Set(combat, "hitMarker", markerGroup);
            SetAll(combat, "hitBars", hitBars);
            Set(combat, "hurtEdge", edgeImage);
            SetAll(combat, "hurtArcs", arcs);
            SetAll(combat, "edgeMarkers", markers);
            Set(combat, "noticeTurn", noticeTurn);
            Set(combat, "noticeArc", noticeArc);
            foreach (RectTransform bar in crossBars)
            {
                var rim = bar.gameObject.AddComponent<Outline>(); // seen on snow and on lamps
                rim.effectColor = new Color(0f, 0f, 0f, 0.55f);
                rim.effectDistance = Vector2.one;
            }
            Set(combat, "inGun", inGun.GetComponent<Text>());
            Set(combat, "spare", spare.GetComponent<Text>());
            Set(combat, "reloadRing", reloadRing);
            SetAll(combat, "fireFills", new Object[] { fireFill, fireFill2 });
            menu.gameObject.SetActive(false);
            page.gameObject.SetActive(false);
            tap.gameObject.SetActive(false);
            return controls;

            Image FireLook(RectTransform button)
            {
                Image fill = AddImage(button, circle, 0.16f);
                RectTransform rim = Full("Rim", button);
                AddImage(rim, ring, 0.9f);
                foreach (int s in new[] { -1, 0, 1 }) // three rounds
                {
                    Bar(button, new Vector2(s * 10f, -3f), 17f, 90f, 6f);
                    RectTransform tip = Rect("Tip", button);
                    tip.sizeDelta = new Vector2(6f, 9f);
                    tip.anchoredPosition = new Vector2(s * 10f, 6.5f);
                    AddImage(tip, circle, 0.95f);
                }
                return fill;
            }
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

        static RectTransform Bar(RectTransform parent, Vector2 position, float length, float angle, float thick = 3.5f)
        {
            RectTransform bar = Rect("Bar", parent);
            bar.sizeDelta = new Vector2(length, thick);
            bar.anchoredPosition = position;
            bar.localRotation = Quaternion.Euler(0f, 0f, angle);
            AddImage(bar, null, 0.95f);
            return bar;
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
            image.canvasRenderer.cullTransparentMesh = true; // a clear picture over the whole screen costs time on a phone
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
                Save(path, texture);
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>Clear in the middle, solid at the border.</summary>
        static Sprite LoadOrDrawEdge()
        {
            const string path = "Assets/_Game/UI/Edge.png";
            if (!File.Exists(path))
            {
                const int size = 128;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        Vector2 p = new Vector2(x + 0.5f, y + 0.5f) / size * 2f - Vector2.one;
                        float r = Mathf.Pow(Mathf.Pow(Mathf.Abs(p.x), 3f) + Mathf.Pow(Mathf.Abs(p.y), 3f), 1f / 3f);
                        texture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1.12f, r))));
                    }
                Save(path, texture);
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static void Save(string path, Texture2D texture)
        {
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        public static void SetAll(Object target, string field, Object[] values)
        {
            var data = new SerializedObject(target);
            SerializedProperty list = data.FindProperty(field);
            if (list == null) throw new System.ArgumentException($"{target.GetType().Name} has no field '{field}'");
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void Set(Object target, string field, Object value)
        {
            var data = new SerializedObject(target);
            SerializedProperty property = data.FindProperty(field);
            if (property == null) throw new System.ArgumentException($"{target.GetType().Name} has no field '{field}'");
            property.objectReferenceValue = value;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
