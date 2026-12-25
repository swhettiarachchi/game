using System.Linq;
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
        const string RimPath = "Assets/_Game/UI/Rim.png", PanelPath = "Assets/_Game/UI/Panel.png";
        const float Reach = 1.25f; // a touch area is this much larger than the button that is seen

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
            Sprite circle = LoadOrDrawSprite(CirclePath, 0f), ring = LoadOrDrawSprite(RingPath, 0.93f), rimLine = LoadOrDrawSprite(RimPath, 0.965f), panel = LoadOrDrawPanel();
            var root = new GameObject("HUD", typeof(Canvas), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            RectTransform content = Full("Content", root.transform);
            var contentGroup = content.gameObject.AddComponent<CanvasGroup>();

            // Playing
            RectTransform hud = Full("Playing", content), hudSafe = Safe(hud);
            Vector2 lowRight = new Vector2(1f, 0f), lowMiddle = new Vector2(0.5f, 0f), topRight = Vector2.one, topLeft = Vector2.up;
            // The last two numbers are the size that is seen. Portrait first, then landscape: a curve around the fire button.
            var fire = Round("Fire", "fire", lowRight, -80f, 150f, 66f, lowRight, -96f, 96f, 64f);
            var fire2 = Round("Fire 2", "fire", topLeft, 0f, 0f, 0f, topLeft, 58f, -122f, 54f);
            var aim = Round("Aim", "aim", lowRight, -49f, 232f, 52f, lowRight, -52f, 174f, 51f);
            var crouch = Round("Crouch", "crouch", lowRight, -158f, 102f, 48f, lowRight, -176f, 74f, 48f);
            var jump = Round("Jump", "jump", lowRight, -163f, 168f, 48f, lowRight, -178f, 144f, 48f);
            var reload = Round("Reload", "reload", lowRight, -122f, 232f, 48f, lowRight, -115f, 182f, 48f);
            var grenade = Round("Grenade", "grenade", lowRight, -188f, 236f, 46f, lowRight, -246f, 103f, 46f);
            var sprint = Round("Sprint lock", "sprint", Vector2.zero, 92f, 262f, 42f, Vector2.zero, 118f, 206f, 42f);
            var auto = Round("Auto shoot switch", "auto", lowRight, -40f, 296f, 39f, lowRight, -40f, 234f, 39f);
            var pause = Round("Pause", "pause", topRight, -138f, -34f, 39f, topRight, -150f, -36f, 39f);
            RectTransform autoWord = Label("Word", auto.look, "AUTO", 9, TextAnchor.MiddleCenter);
            autoWord.sizeDelta = new Vector2(40f, 14f); autoWord.anchoredPosition = new Vector2(0f, -25f);
            Shadowed(autoWord);
            Image reloadRing = Progress(reload), grenadeRing = Progress(grenade);

            // Two weapon cards with the health bar below them
            var cardParts = new (RectTransform area, Image back, Image gun, Image line, Text inGun, Text spare, CanvasGroup group)[2];
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -63f : 63f;
                RectTransform card = Rect(i == 0 ? "Card rifle" : "Card pistol", hudSafe);
                Place(card, lowMiddle, new Vector2(x, 46f), new Vector2(122f, 48f), lowMiddle, new Vector2(x, 46f), new Vector2(122f, 48f));
                var group = card.gameObject.AddComponent<CanvasGroup>();
                RectTransform look = Rect("Look", card);
                Set(card.GetComponent<TwoWayRect>(), "fade", look.gameObject.AddComponent<CanvasGroup>());
                look.sizeDelta = new Vector2(120f, 42f);
                Image plate = AddImage(look, panel, 1f);
                plate.type = Image.Type.Sliced;
                plate.pixelsPerUnitMultiplier = 4f;
                RectTransform gun = Rect("Gun", look);
                gun.sizeDelta = new Vector2(68f, 25.5f);
                gun.anchoredPosition = new Vector2(-20f, 1f);
                Image gunImage = AddImage(gun, Icon(i == 0 ? "card rifle" : "card pistol"), 0.95f);
                RectTransform inGun = Label("In gun", look, "30", 20, TextAnchor.MiddleRight), spare = Label("Spare", look, "150", 11, TextAnchor.MiddleRight);
                inGun.sizeDelta = new Vector2(46f, 30f); inGun.anchoredPosition = new Vector2(29f, 5f); // a lower box would hide the number
                spare.sizeDelta = new Vector2(46f, 18f); spare.anchoredPosition = new Vector2(29f, -11f);
                RectTransform line = Rect("Line", look);
                line.sizeDelta = new Vector2(104f, 2f); line.anchoredPosition = new Vector2(0f, -20f);
                Image lineImage = AddImage(line, null, 1f);
                lineImage.color = Accent;
                cardParts[i] = (card, plate, gunImage, lineImage, inGun.GetComponent<Text>(), spare.GetComponent<Text>(), group);
            }
            RectTransform healthBar = Rect("Health", hudSafe);
            Place(healthBar, lowMiddle, new Vector2(0f, 12f), new Vector2(248f, 14f), lowMiddle, new Vector2(0f, 12f), new Vector2(248f, 14f));
            RectTransform cross0 = Rect("Icon", healthBar);
            cross0.sizeDelta = new Vector2(15f, 15f); cross0.anchoredPosition = new Vector2(-114f, 0f);
            AddImage(cross0, Icon("health"), 0.9f);
            Image healthBack = Strip(healthBar, 1f), healthLoss = Strip(healthBar, 1f), healthFill = Strip(healthBar, 1f);
            healthBack.color = new Color(0.03f, 0.045f, 0.065f, 0.55f);
            healthLoss.color = new Color(Accent.r, Accent.g, Accent.b, 0.75f);
            RectTransform healthNumber = Label("Number", healthBar, "100", 12, TextAnchor.MiddleRight);
            healthNumber.sizeDelta = new Vector2(30f, 16f); healthNumber.anchoredPosition = new Vector2(107f, 0f);

            // Top left: what to do now. Below it: what just fell
            RectTransform goal = Rect("Goal", hudSafe);
            Place(goal, topLeft, new Vector2(108f, -36f), new Vector2(190f, 44f), topLeft, new Vector2(116f, -36f), new Vector2(204f, 44f));
            var goalGroup = goal.gameObject.AddComponent<CanvasGroup>();
            RectTransform goalIcon = Rect("Icon", goal);
            goalIcon.anchorMin = goalIcon.anchorMax = new Vector2(0f, 0.5f);
            goalIcon.sizeDelta = new Vector2(20f, 20f); goalIcon.anchoredPosition = new Vector2(11f, 7f);
            AddImage(goalIcon, Icon("goal"), 1f).color = Accent;
            RectTransform goalWords = Label("Words", goal, "", 14, TextAnchor.MiddleLeft), goalCount = Label("Count", goal, "", 11, TextAnchor.MiddleRight);
            Stretch(goalWords, 27f, 16f, 0f, 0f); Stretch(goalCount, 130f, 0f, 0f, 26f);
            RectTransform track = Rect("Track", goal), done = Rect("Done", goal);
            foreach (RectTransform t in new[] { track, done }) { t.anchorMin = Vector2.zero; t.anchorMax = Vector2.right; t.offsetMin = new Vector2(27f, 6f); t.offsetMax = new Vector2(-42f, 9f); }
            AddImage(track, null, 0.22f);
            Image goalBar = Filled(AddImage(done, White(), 1f));
            Shadowed(goalWords); Shadowed(goalCount);

            RectTransform feed = Rect("Kill messages", hudSafe);
            Place(feed, topLeft, new Vector2(98f, -104f), new Vector2(170f, 76f), topLeft, new Vector2(186f, -110f), new Vector2(170f, 76f));
            var feedLines = new Object[3]; var feedNames = new Object[3];
            for (int i = 0; i < 3; i++)
            {
                RectTransform line = Rect("Line", feed);
                line.anchorMin = line.anchorMax = line.pivot = Vector2.zero;
                line.sizeDelta = new Vector2(150f, 21f);
                feedLines[i] = line.gameObject.AddComponent<CanvasGroup>();
                Image plate = AddImage(line, panel, 0.5f);
                plate.type = Image.Type.Sliced; plate.pixelsPerUnitMultiplier = 6f; plate.color = new Color(0.03f, 0.045f, 0.065f, 0.5f);
                RectTransform gun = Rect("Gun", line);
                gun.sizeDelta = new Vector2(38f, 14f); gun.anchoredPosition = new Vector2(-50f, 0f);
                AddImage(gun, Icon("card rifle"), 0.95f);
                RectTransform word = Label("Name", line, "", 12, TextAnchor.MiddleLeft);
                Stretch(word, 52f, 0f, 0f, 0f);
                feedNames[i] = word.GetComponent<Text>();
            }

            // Top right: map, north up
            RectTransform map = Rect("Map", hudSafe), mapName = Label("Map name", hudSafe, "", 11, TextAnchor.MiddleCenter);
            Place(map, topRight, new Vector2(-58f, -58f), new Vector2(96f, 96f), topRight, new Vector2(-64f, -60f), new Vector2(104f, 104f));
            Place(mapName, topRight, new Vector2(-58f, -116f), new Vector2(110f, 16f), topRight, new Vector2(-64f, -122f), new Vector2(118f, 16f));
            Shadowed(mapName);
            AddImage(map, null, 1f).color = new Color(0.03f, 0.045f, 0.065f, 0.55f);
            RectTransform window = Full("Window", map);
            window.gameObject.AddComponent<RectMask2D>();
            RectTransform plan = Rect("Plan", window), mapGoal = Rect("Goal mark", window), arrow = Rect("Player", window);
            var planPicture = plan.gameObject.AddComponent<RawImage>();
            planPicture.raycastTarget = false;
            planPicture.color = new Color(1f, 1f, 1f, 0.9f);
            mapGoal.sizeDelta = new Vector2(15f, 15f);
            AddImage(mapGoal, Icon("goal"), 1f).color = Accent;
            var dots = new Object[4];
            for (int i = 0; i < dots.Length; i++)
            {
                RectTransform point = Rect("Enemy", window);
                point.sizeDelta = new Vector2(7f, 7f);
                AddImage(point, circle, 1f).color = new Color(1f, 0.26f, 0.22f);
                point.gameObject.SetActive(false);
                dots[i] = point;
            }
            arrow.sizeDelta = new Vector2(16f, 16f);
            AddImage(arrow, Icon("arrow"), 1f);
            for (int i = 0; i < 4; i++) // corner marks instead of a frame
            {
                var corner = new Vector2(i % 2, i / 2);
                foreach (bool flat in new[] { true, false })
                {
                    RectTransform mark = Rect("Corner", map);
                    mark.anchorMin = mark.anchorMax = mark.pivot = corner;
                    mark.sizeDelta = flat ? new Vector2(11f, 1.6f) : new Vector2(1.6f, 11f);
                    AddImage(mark, null, 0.85f);
                }
            }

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
                arcImage.color = new Color(1f, 0.26f, 0.22f, 0.9f);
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
            AddImage(stickRing, circle, 1f).color = HudButtons.Disc;
            AddImage(Full("Rim", stickRing), rimLine, 0.45f);
            AddImage(knob, circle, 0.88f);

            // Pause menu: one column upright, two columns sideways
            RectTransform menu = Full("Pause menu", content);
            Shade(menu, 0.72f);
            RectTransform menuSafe = Safe(menu);
            Vector2 middle = Vector2.one * 0.5f;
            Place(Label("Title", menuSafe, "PAUSED", 34, TextAnchor.MiddleCenter), middle, new Vector2(0f, 292f), new Vector2(300f, 48f), middle, new Vector2(-165f, 122f), new Vector2(280f, 48f));
            Button resume = Press("Continue", menuSafe, "Continue", Color.white, Dark);
            Place((RectTransform)resume.transform, middle, new Vector2(0f, 224f), new Vector2(292f, 60f), middle, new Vector2(-165f, 54f), new Vector2(250f, 60f));
            Place(Label("Direction", menuSafe, "Screen direction", 18, TextAnchor.MiddleCenter), middle, new Vector2(0f, 142f), new Vector2(300f, 30f), middle, new Vector2(165f, 114f), new Vector2(280f, 30f));
            string[] names = { "Auto", "Portrait only", "Landscape only" };
            var choices = new Button[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                choices[i] = Press(names[i], menuSafe, names[i], new Color(1f, 1f, 1f, 0.14f), Color.white);
                Place((RectTransform)choices[i].transform, middle, new Vector2((i - 1) * 99f, 94f), new Vector2(94f, 54f), middle, new Vector2(165f + (i - 1) * 88f, 66f), new Vector2(84f, 54f));
                choices[i].GetComponentInChildren<Text>().fontSize = 13;
            }

            Color quiet = new Color(1f, 1f, 1f, 0.14f);
            Button shooting = Row("Shooting", menuSafe, "Shooting", 0f, -76f, -165f, -20f), graphicsLevel = Row("Graphics", menuSafe, "Graphics: auto (medium)", 0f, -136f, -165f, -82f), music = Row("Music", menuSafe, "Music: full", 0f, -196f, -165f, -144f), layout = Row("Move buttons", menuSafe, "Move and resize buttons", 0f, -256f, 165f, -68f), home = Row("My Base", menuSafe, "My Base", 0f, -16f, 165f, -6f);

            // Second page of the menu: everything about shooting
            RectTransform page = Full("Shooting page", content);
            Shade(page, 0.72f);
            RectTransform pageSafe = Safe(page);
            Place(Label("Title", pageSafe, "SHOOTING", 34, TextAnchor.MiddleCenter), middle, new Vector2(0f, 270f), new Vector2(300f, 48f), middle, new Vector2(0f, 134f), new Vector2(300f, 48f));
            Button autoShoot = Row("Auto shoot", pageSafe, "Auto shoot: when aiming", 0f, 200f, -165f, 74f), autoHidden = Row("Auto shoot while hidden", pageSafe, "Auto shoot while hidden: off", 0f, 140f, -165f, 12f), autoDelay = Row("Auto shoot delay", pageSafe, "Auto shoot delay: normal", 0f, 80f, -165f, -50f),
                hideFire = Row("Hide fire", pageSafe, "Hide fire with auto shoot: off", 0f, -160f, -165f, -112f),
                autoReload = Row("Auto reload", pageSafe, "Auto reload: when empty", 0f, 20f, 165f, 74f), aimHelp = Row("Aim help", pageSafe, "Aim help: full", 0f, -40f, 165f, 12f), secondFire = Row("Second fire", pageSafe, "Second fire button: on", 0f, -100f, 165f, -50f);
            Button back = Press("Back", pageSafe, "Back", Color.white, Dark);
            Place((RectTransform)back.transform, middle, new Vector2(0f, -232f), new Vector2(292f, 60f), middle, new Vector2(165f, -115f), new Vector2(260f, 60f));

            Button Row(string name, Transform parent, string words, float x, float y, float wideX, float wideY)
            {
                Button row = Press(name, parent, words, quiet, Color.white);
                row.GetComponentInChildren<Text>().fontSize = 18;
                Place((RectTransform)row.transform, middle, new Vector2(x, y), new Vector2(292f, 54f), middle, new Vector2(wideX, wideY), new Vector2(260f, 54f));
                return row;
            }

            // The page that moves the buttons. The play screen stays visible below it
            RectTransform editing = Full("Layout page", content), glass = Full("Glass", editing), editSafe = Safe(editing);
            AddImage(glass, null, 0f).raycastTarget = true;
            RectTransform chosenFrame = Rect("Chosen", editing);
            Image frameLine = AddImage(chosenFrame, rimLine, 1f);
            frameLine.color = Accent;
            RectTransform tools = Rect("Tools", editSafe);
            Place(tools, middle, new Vector2(0f, 96f), new Vector2(336f, 200f), middle, new Vector2(-18f, 34f), new Vector2(336f, 200f));
            Image barBack = AddImage(tools, panel, 0.80f);
            barBack.type = Image.Type.Sliced;
            barBack.color = new Color(0.03f, 0.045f, 0.065f, 0.86f);
            barBack.raycastTarget = true;
            RectTransform chosenName = Label("Name", tools, "", 16, TextAnchor.MiddleCenter);
            chosenName.sizeDelta = new Vector2(316f, 28f); chosenName.anchoredPosition = new Vector2(0f, 80f);
            Button Tool(string name, string words, int column, int row, int width = 1)
            {
                Button tool = Press(name, tools, words, quiet, Color.white);
                tool.GetComponentInChildren<Text>().fontSize = 15;
                var place = (RectTransform)tool.transform;
                place.anchorMin = place.anchorMax = middle;
                place.sizeDelta = new Vector2(82f * width - 4f, 48f);
                place.anchoredPosition = new Vector2(-123f + 82f * (column + (width - 1) * 0.5f), 38f - row * 52f);
                return tool;
            }
            Button smaller = Tool("Smaller", "Smaller", 0, 0), larger = Tool("Larger", "Larger", 1, 0), fainter = Tool("Fainter", "Fainter", 2, 0), stronger = Tool("Stronger", "Stronger", 3, 0);
            var slotButtons = new Button[HudLayout.Slots];
            for (int i = 0; i < slotButtons.Length; i++) slotButtons[i] = Tool($"Layout {i + 1}", (i + 1).ToString(), i, 1);
            Button resetLayout = Tool("Reset", "Reset", 3, 1), layoutDone = Tool("Layout done", "Done", 0, 2, 4);
            layoutDone.image.color = Color.white;
            layoutDone.GetComponentInChildren<Text>().color = Dark;
            var editor = glass.gameObject.AddComponent<LayoutEditor>();
            Set(editor, "canvas", canvas);
            Set(editor, "safe", hudSafe);
            SetAll(editor, "parts", new[] { fire.area, fire2.area, aim.area, crouch.area, jump.area, reload.area, grenade.area, sprint.area, auto.area, pause.area, cardParts[0].area, cardParts[1].area }.Select(a => (Object)a.GetComponent<TwoWayRect>()).ToArray());
            Set(editor, "frame", chosenFrame);
            Set(editor, "chosenName", chosenName.GetComponent<Text>());
            foreach (var (field, value) in new[] { ("smaller", smaller), ("larger", larger), ("fainter", fainter), ("stronger", stronger), ("reset", resetLayout) }) Set(editor, field, value);
            SetAll(editor, "slots", slotButtons);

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
            Set(controls, "crouchButton", crouch.area);
            Set(controls, "jumpButton", jump.area);
            Set(controls, "throwButton", grenade.area);
            Set(controls, "sprintButton", sprint.area);
            SetAll(controls, "weaponCards", new Object[] { cardParts[0].area, cardParts[1].area });
            SetAll(controls, "fireButtons", new Object[] { fire.area, fire2.area });
            Set(controls, "aimButton", aim.area);
            Set(controls, "reloadButton", reload.area);
            SetAll(controls, "menuButtons", new Object[] { pause.area, auto.area });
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

            Button pauseButton = Clicks(pause), autoButton = Clicks(auto);
            Set(auto.area.gameObject.AddComponent<AutoShootButton>(), "button", autoButton);

            var states = root.AddComponent<HudButtons>();
            Set(states, "controls", controls);
            var looks = new SerializedObject(states);
            SerializedProperty list = looks.FindProperty("looks");
            var all = new[] { fire, fire2, aim, crouch, jump, reload, grenade, sprint, auto, pause };
            list.arraySize = all.Length;
            for (int i = 0; i < all.Length; i++)
            {
                SerializedProperty item = list.GetArrayElementAtIndex(i);
                item.FindPropertyRelative("area").objectReferenceValue = all[i].area;
                item.FindPropertyRelative("look").objectReferenceValue = all[i].look;
                item.FindPropertyRelative("disc").objectReferenceValue = all[i].disc;
                item.FindPropertyRelative("icon").objectReferenceValue = all[i].icon;
            }
            looks.ApplyModifiedPropertiesWithoutUndo();
            Set(states, "firePlace", fire.area.GetComponent<TwoWayRect>());
            Set(states, "reloadRing", reloadRing);
            Set(states, "grenadeRing", grenadeRing);
            foreach (string icon in new[] { "aim", "cancel", "crouch", "stand" }) Set(states, icon + "Icon", Icon(icon));

            var cards = root.AddComponent<WeaponCards>();
            Set(cards, "controls", controls);
            Set(cards, "healthBar", healthFill);
            Set(cards, "healthLoss", healthLoss);
            Set(cards, "healthNumber", healthNumber.GetComponent<Text>());
            var cardData = new SerializedObject(cards);
            SerializedProperty cardList = cardData.FindProperty("cards");
            cardList.arraySize = 2;
            for (int i = 0; i < 2; i++)
            {
                SerializedProperty item = cardList.GetArrayElementAtIndex(i);
                var c = cardParts[i];
                foreach (var (field, value) in new (string, Object)[] { ("area", c.area), ("back", c.back), ("gun", c.gun), ("line", c.line), ("inGun", c.inGun), ("spare", c.spare), ("group", c.group) }) item.FindPropertyRelative(field).objectReferenceValue = value;
            }
            cardData.ApplyModifiedPropertiesWithoutUndo();

            var goals = root.AddComponent<GoalTrack>();
            Set(goals, "words", goalWords.GetComponent<Text>());
            Set(goals, "progress", goalCount.GetComponent<Text>());
            Set(goals, "bar", goalBar);
            Set(goals, "group", goalGroup);
            var messages = root.AddComponent<KillFeed>();
            SetAll(messages, "lines", feedLines);
            SetAll(messages, "names", feedNames);
            var small = root.AddComponent<Minimap>();
            Set(small, "window", window);
            Set(small, "picture", plan);
            Set(small, "arrow", arrow);
            Set(small, "goalMark", mapGoal);
            SetAll(small, "enemies", dots);
            Set(small, "title", mapName.GetComponent<Text>());
            Set(small, "goals", goals);

            var pauseMenu = root.AddComponent<PauseMenu>();
            Set(pauseMenu, "direction", direction);
            Set(pauseMenu, "controls", controls);
            Set(pauseMenu, "hud", hud.gameObject);
            Set(pauseMenu, "menu", menu.gameObject);
            Set(pauseMenu, "tapPrompt", tap.gameObject);
            Set(pauseMenu, "pauseButton", pauseButton);
            Set(pauseMenu, "continueButton", resume);
            Set(pauseMenu, "tapButton", tapButton);
            Set(pauseMenu, "home", home);
            SetAll(pauseMenu, "choices", choices);
            Set(pauseMenu, "downPrompt", down.gameObject);
            Set(pauseMenu, "downButton", downButton);
            Set(pauseMenu, "shootingPage", page.gameObject);
            Set(pauseMenu, "shooting", shooting);
            Set(pauseMenu, "layoutPage", editing.gameObject);
            Set(pauseMenu, "layout", layout);
            Set(pauseMenu, "layoutDone", layoutDone);
            Set(pauseMenu, "back", back);
            Set(pauseMenu, "autoShoot", autoShoot);
            Set(pauseMenu, "autoHidden", autoHidden);
            Set(pauseMenu, "autoDelay", autoDelay);
            Set(pauseMenu, "autoReload", autoReload);
            Set(pauseMenu, "aimHelp", aimHelp);
            Set(pauseMenu, "secondFire", secondFire);
            Set(pauseMenu, "hideFire", hideFire);
            Set(pauseMenu, "graphicsLevel", graphicsLevel);
            Set(pauseMenu, "music", music);
            Set(pauseMenu, "secondFireButton", fire2.area.GetComponent<TwoWayRect>());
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
            menu.gameObject.SetActive(false);
            page.gameObject.SetActive(false);
            editing.gameObject.SetActive(false);
            tap.gameObject.SetActive(false);
            return controls;

            (RectTransform area, RectTransform look, Image disc, Image icon) Round(string name, string icon, Vector2 anchor, float x, float y, float size, Vector2 wideAnchor, float wideX, float wideY, float wideSize)
            {
                RectTransform area = Rect(name, hudSafe);
                Place(area, anchor, new Vector2(x, y), Vector2.one * size * Reach, wideAnchor, new Vector2(wideX, wideY), Vector2.one * wideSize * Reach);
                RectTransform look = Rect("Look", area);
                Set(area.GetComponent<TwoWayRect>(), "fade", area.gameObject.AddComponent<CanvasGroup>());
                float inset = (1f - 1f / Reach) * 0.5f;
                look.anchorMin = Vector2.one * inset; look.anchorMax = Vector2.one * (1f - inset);
                look.offsetMin = look.offsetMax = Vector2.zero;
                Image disc = AddImage(look, circle, 1f);
                disc.color = HudButtons.Disc;
                AddImage(Full("Rim", look), rimLine, 0.42f);
                RectTransform mark = Rect("Icon", look);
                mark.anchorMin = Vector2.one * 0.13f; mark.anchorMax = Vector2.one * 0.87f;
                mark.offsetMin = mark.offsetMax = Vector2.zero;
                return (area, look, disc, AddImage(mark, Icon(icon), 1f));
            }

            Image Progress((RectTransform area, RectTransform look, Image disc, Image icon) button)
            {
                Image image = AddImage(Full("Progress", button.look), ring, 1f);
                image.type = Image.Type.Filled;
                image.fillMethod = Image.FillMethod.Radial360;
                image.fillOrigin = (int)Image.Origin360.Top;
                image.fillAmount = 0f;
                return image;
            }

            Button Clicks((RectTransform area, RectTransform look, Image disc, Image icon) button)
            {
                button.disc.raycastTarget = true;
                button.disc.raycastPadding = Vector4.one * -5f; // the touch area is larger than the disc
                var press = button.area.gameObject.AddComponent<Button>();
                press.targetGraphic = button.disc;
                press.transition = Selectable.Transition.None; // HudButtons shows the state
                return press;
            }

            Image Strip(RectTransform parent, float alpha)
            {
                RectTransform rect = Rect("Strip", parent);
                rect.sizeDelta = new Vector2(196f, 5f);
                rect.anchoredPosition = new Vector2(-6f, 0f);
                return Filled(AddImage(rect, White(), alpha));
            }
        }

        static readonly Color Accent = new Color(0.90f, 0.16f, 0.13f);

        static Image Filled(Image image)
        {
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;
            image.fillAmount = 1f;
            return image;
        }

        internal static void Stretch(RectTransform rect, float left, float bottom, float right, float top)
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom); rect.offsetMax = new Vector2(-right, -top);
        }

        /// <summary>A soft dark edge, so white words are read on snow too.</summary>
        internal static void Shadowed(RectTransform words)
        {
            var shadow = words.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
            shadow.effectDistance = new Vector2(0.8f, -0.8f);
        }

        /// <summary>Our own icons, drawn by tools/icons.js.</summary>
        static Sprite Icon(string name)
        {
            string path = $"Assets/_Game/UI/Icons/{name}.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer.textureType != TextureImporterType.Sprite || !importer.mipmapEnabled)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = true; // drawn small, so it must not flicker
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static Sprite White()
        {
            const string path = "Assets/_Game/UI/White.png";
            if (!File.Exists(path))
            {
                var texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                for (int i = 0; i < 16; i++) texture.SetPixel(i % 4, i / 4, Color.white);
                Save(path, texture);
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>A plate with small round corners that can be stretched.</summary>
        static Sprite LoadOrDrawPanel()
        {
            if (!File.Exists(PanelPath))
            {
                const int size = 64, corner = 16;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float dx = Mathf.Max(corner - x - 0.5f, x + 0.5f - (size - corner), 0f), dy = Mathf.Max(corner - y - 0.5f, y + 0.5f - (size - corner), 0f);
                        texture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(corner - Mathf.Sqrt(dx * dx + dy * dy))));
                    }
                Save(PanelPath, texture);
                var importer = (TextureImporter)AssetImporter.GetAtPath(PanelPath);
                importer.spriteBorder = Vector4.one * (corner + 2);
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(PanelPath);
        }

        internal static readonly Color Dark = new Color(0.07f, 0.09f, 0.13f);

        internal static RectTransform Full(string name, Transform parent)
        {
            RectTransform rect = Rect(name, parent);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        internal static RectTransform Safe(Transform parent)
        {
            RectTransform rect = Full("SafeArea", parent);
            rect.gameObject.AddComponent<SafeArea>();
            return rect;
        }

        internal static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size, Vector2 wideAnchor, Vector2 widePosition, Vector2 wideSize)
        {
            var places = rect.gameObject.AddComponent<TwoWayRect>();
            places.Set(new TwoWayRect.Place { anchor = anchor, position = position, size = size },
                       new TwoWayRect.Place { anchor = wideAnchor, position = widePosition, size = wideSize });
            places.Apply(false);
        }

        internal static Image Shade(RectTransform rect, float alpha)
        {
            Image image = AddImage(rect, null, 1f);
            image.color = new Color(0.03f, 0.045f, 0.075f, alpha);
            image.raycastTarget = true;
            return image;
        }

        internal static RectTransform Label(string name, Transform parent, string words, int size, TextAnchor align)
        {
            RectTransform rect = Rect(name, parent);
            var text = rect.gameObject.AddComponent<Text>();
            text.font = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Game/UI/Fonts/Inter-SemiBold.ttf");
            text.text = words;
            text.fontSize = size;
            text.alignment = align;
            text.color = Color.white;
            text.raycastTarget = false;
            return rect;
        }

        internal static Button Press(string name, Transform parent, string words, Color fill, Color ink)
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

        internal static RectTransform Rect(string name, Transform parent)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            return rect;
        }

        internal static Image AddImage(RectTransform rect, Sprite sprite, float alpha)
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
