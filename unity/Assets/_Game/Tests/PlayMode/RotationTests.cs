using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Game.AI;
using Game.Player;
using Game.UI;
using Game.Weapons;
using NUnit.Framework;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Game.Tests
{
    /// <summary>Turns the phone in the real Last Signal scene, with real touch events.</summary>
    public sealed class RotationTests
    {
        const float Dpi = 400f;
        static readonly Vector2Int Upright = new Vector2Int(1080, 2400), Sideways = new Vector2Int(2400, 1080);
        static readonly (Vector2Int size, float dpi)[] Sizes =
        {
            (Upright, 400f), (Sideways, 400f), (new Vector2Int(1080, 1920), 400f), (new Vector2Int(1920, 1080), 400f),
            (new Vector2Int(1200, 2000), 240f), (new Vector2Int(2000, 1200), 240f)
        };

        Phone phone;
        PlayerMotor motor;
        TouchControls controls;
        PauseMenu pause;

        [UnitySetUp] public IEnumerator LoadScene()
        {
            PlayerPrefs.DeleteKey("screen.direction");
            AudioListener.volume = 0f; // tests run while the user works at this computer
            yield return SceneManager.LoadSceneAsync("LastSignal");
            Time.captureDeltaTime = 1f / 60f;
            motor = Object.FindFirstObjectByType<PlayerMotor>();
            controls = Object.FindFirstObjectByType<TouchControls>();
            pause = Object.FindFirstObjectByType<PauseMenu>();
            foreach (Game.AI.Squad group in Object.FindObjectsByType<Game.AI.Squad>(FindObjectsSortMode.None)) group.enabled = false; // CombatTests are about the enemies
            phone = new Phone(Upright, Dpi);
            yield return Frames(20);
        }

        [TearDown] public void Restore()
        {
            phone.PutAway();
            Time.captureDeltaTime = 0f;
            PlayerPrefs.DeleteKey("screen.direction");
        }

        [UnityTest] public IEnumerator RunningThumbKeepsRunningThroughTheTurn()
        {
            yield return PushStickForward();
            Assert.IsTrue(controls.Sprint);
            Vector3 before = motor.transform.position;
            phone.Turn(Sideways, Dpi);
            for (int i = 0; i < 30; i++)
            {
                phone.Touch(1, TouchPhase.Moved, new Vector2(500f, 420f)); // the same thumb, new coordinates
                yield return null;
                Assert.IsTrue(controls.Sprint, $"stopped sprinting {i} frames after the turn");
            }
            Assert.Greater(Vector3.Distance(before, motor.transform.position), 2f);
            phone.Touch(1, TouchPhase.Ended, new Vector2(500f, 420f));
            yield return Frames(2);
            Assert.AreEqual(Vector2.zero, controls.Move);
            Assert.IsFalse(controls.StickActive);
        }

        [UnityTest] public IEnumerator ThumbLostDuringTheTurnDoesNotStick()
        {
            yield return PushStickForward();
            phone.Turn(Sideways, Dpi);
            phone.Touch(1, TouchPhase.Canceled, new Vector2(500f, 420f));
            yield return Frames(2);
            Assert.AreEqual(Vector2.zero, controls.Move);
            Assert.IsFalse(controls.Sprint);
        }

        [UnityTest] public IEnumerator ViewDoesNotJumpWhenThePhoneTurns()
        {
            phone.Touch(2, TouchPhase.Began, new Vector2(800f, 1000f));
            yield return Frames(2);
            float before = motor.transform.eulerAngles.y;
            phone.Turn(Sideways, Dpi);
            phone.Touch(2, TouchPhase.Moved, new Vector2(1900f, 300f));
            yield return Frames(12);
            Assert.AreEqual(before, motor.transform.eulerAngles.y, 0.01f);
            phone.Touch(2, TouchPhase.Moved, new Vector2(2000f, 300f));
            yield return Frames(2);
            Assert.AreEqual(100f / (Dpi / 2.54f) * 42f, Mathf.DeltaAngle(before, motor.transform.eulerAngles.y), 0.5f);
        }

        [UnityTest] public IEnumerator SameThumbTravelTurnsTheSameInBothDirections()
        {
            var turned = new float[2];
            for (int i = 0; i < 2; i++)
            {
                phone.Turn(i == 0 ? Upright : Sideways, Dpi);
                yield return Frames(15);
                float before = motor.transform.eulerAngles.y;
                var from = new Vector2(phone.Size.x * 0.7f, phone.Size.y * 0.5f);
                phone.Touch(3 + i, TouchPhase.Began, from);
                yield return null;
                phone.Touch(3 + i, TouchPhase.Moved, from + Vector2.right * 150f);
                yield return null;
                phone.Touch(3 + i, TouchPhase.Ended, from + Vector2.right * 150f);
                yield return Frames(2);
                turned[i] = Mathf.DeltaAngle(before, motor.transform.eulerAngles.y);
            }
            Assert.Greater(turned[0], 10f);
            Assert.AreEqual(turned[0], turned[1], 0.1f);
        }

        [UnityTest] public IEnumerator TurningDuringAFightWaitsForATap()
        {
            yield return PushStickForward();
            FightState.Active = true;
            phone.Turn(Sideways, Dpi);
            yield return Frames(2);
            Assert.AreEqual(PauseMenu.State.TapToContinue, pause.Current);
            Vector3 before = motor.transform.position;
            yield return Frames(20);
            Assert.Less(Vector3.Distance(before, motor.transform.position), 0.001f);
            Assert.AreEqual(Vector2.zero, controls.Move);
            Press("Tap to continue");
            yield return Frames(3);
            Assert.AreEqual(PauseMenu.State.Playing, pause.Current);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreEqual(Vector2.zero, controls.Move, "an old finger moved the player after the pause");
        }

        [UnityTest] public IEnumerator MenuStaysOpenWhenThePhoneTurns()
        {
            Press("Pause");
            yield return null;
            phone.Turn(Sideways, Dpi);
            yield return Frames(3);
            Assert.AreEqual(PauseMenu.State.Menu, pause.Current);
            Assert.AreEqual(0f, Time.timeScale);
            Press("Portrait only");
            Assert.AreEqual(ScreenChoice.Mode.PortraitOnly, ScreenChoice.Current);
            Press("Continue");
            yield return null;
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest] public IEnumerator InterfaceIsBackWithinThreeTenthsOfASecond()
        {
            phone.Turn(Sideways, Dpi);
            yield return null;
            var content = GameObject.Find("Content").GetComponent<CanvasGroup>();
            Assert.Less(content.alpha, 0.5f);
            float waited = 0f;
            while (content.alpha < 1f && waited < 1f) { waited += Mathf.Min(Time.unscaledDeltaTime, 0.08f); yield return null; } // a slow computer may need longer for one frame
            Assert.LessOrEqual(waited, 0.3f);
        }

        [UnityTest] public IEnumerator EveryControlFitsOnEveryScreen()
        {
            foreach (var (size, dpi) in Sizes)
            {
                phone.Turn(size, dpi);
                yield return Frames(3);
                CheckPlaces("playing");
                Press("Pause");
                yield return Frames(3);
                CheckPlaces("menu");
                Press("Shooting");
                yield return Frames(3);
                CheckPlaces("shooting page");
                Press("Back");
                yield return null;
                Press("Continue");
                yield return Frames(2);
                foreach (string screen in new[] { "Fire", "Aim", "Reload" }) Assert.IsNotNull(GameObject.Find(screen), $"{screen} is missing at {size}");
                Assert.AreEqual(size.x > size.y, GameObject.Find("Fire 2") != null, $"second fire button at {size}");
            }
        }

        /// <summary>Pictures of every screen that exists, at the six sizes. Open them in Screenshots/rotation.</summary>
        [UnityTest] public IEnumerator TakePictures()
        {
            string folder = Path.Combine(Application.dataPath, "../../Screenshots/rotation");
            Directory.CreateDirectory(folder);
            foreach (var (size, dpi) in Sizes)
            {
                phone.Turn(size, dpi);
                var thumb = new Vector2(size.x * 0.2f, size.y * (size.x > size.y ? 0.35f : 0.18f));
                phone.Touch(5, TouchPhase.Began, thumb);
                yield return Frames(2);
                phone.Touch(5, TouchPhase.Moved, thumb + new Vector2(30f, 45f));
                yield return Frames(20);
                Save(folder, $"{size.x}x{size.y}_1_playing");
                CheckStick(thumb + new Vector2(30f, 45f));
                phone.Touch(5, TouchPhase.Ended, thumb);
                yield return Frames(2);
                Press("Pause");
                yield return Frames(3);
                Save(folder, $"{size.x}x{size.y}_2_pause");
                Press("Shooting");
                yield return Frames(3);
                Save(folder, $"{size.x}x{size.y}_8_shooting");
                Press("Back");
                Press("Continue");
                FightState.Active = true;
                phone.Turn(new Vector2Int(size.y, size.x), dpi);
                yield return Frames(3);
                phone.Turn(size, dpi);
                yield return Frames(20);
                Assert.AreEqual(PauseMenu.State.TapToContinue, pause.Current);
                Save(folder, $"{size.x}x{size.y}_3_tap");
                Press("Tap to continue");
                FightState.Active = false;
                yield return Frames(2);
            }
        }

        /// <summary>A fight at the hip, a fight through the sight, a reload and the screen after going down, at the six sizes.</summary>
        [UnityTest] public IEnumerator TakeFightPictures()
        {
            string folder = Path.Combine(Application.dataPath, "../../Screenshots/rotation");
            var rifle = Object.FindFirstObjectByType<Rifle>();
            var health = Object.FindFirstObjectByType<PlayerHealth>();
            var body = motor.GetComponent<CharacterController>();
            body.enabled = false;
            motor.transform.SetPositionAndRotation(new Vector3(-10.6f, 0.05f, 62.5f), Quaternion.Euler(0f, 9f, 0f));
            body.enabled = true;
            foreach (ITarget target in Targets.All) if (target is EnemyHealth enemy) enemy.Fighting = true;
            int finger = 20;
            foreach (var (size, dpi) in Sizes)
            {
                string name = $"{size.x}x{size.y}";
                phone.Turn(size, dpi);
                yield return Frames(20);
                health.TakeHit(new Hit(12f, Vector3.zero, new Vector3(1f, 0f, 0.4f), false));
                phone.Touch(++finger, TouchPhase.Began, Middle("Fire"));
                yield return Frames(14);
                for (int i = 0; i < 12 && rifle.SinceShot > 0f; i++) yield return null;
                yield return null; // the picture is ready one frame after the shot
                Save(folder, name + "_4_fire");
                phone.Touch(finger, TouchPhase.Ended, Middle("Fire"));
                yield return Frames(2);
                yield return Tap("Aim", ++finger);
                yield return Frames(30);
                Save(folder, name + "_5_aim");
                yield return Tap("Aim", ++finger);
                yield return Tap("Reload", ++finger);
                yield return Frames(48);
                Assert.IsTrue(rifle.Reloading);
                Save(folder, name + "_6_reload");
                yield return Frames(90);
            }
            health.TakeHit(new Hit(500f, Vector3.zero, Vector3.forward, false));
            foreach (var (size, dpi) in Sizes)
            {
                phone.Turn(size, dpi);
                yield return Frames(20);
                CheckPlaces("down");
                Save(folder, $"{size.x}x{size.y}_7_down");
            }
        }

        IEnumerator Tap(string name, int finger)
        {
            Vector2 at = Middle(name);
            phone.Touch(finger, TouchPhase.Began, at);
            yield return null;
            phone.Touch(finger, TouchPhase.Ended, at);
            yield return null;
        }

        static Vector2 Middle(string name) => OnScreen((RectTransform)GameObject.Find(name).transform).center;

        /// <summary>Draw calls and triangles from the same places in both directions. The PC counts them, not a phone.</summary>
        [UnityTest] public IEnumerator MeasureBothDirections()
        {
            var report = new StringBuilder("place,direction,draw calls,set pass,triangles,draw calls without shadow,triangles without shadow\n");
            (string name, Vector3 at, float turn)[] places =
            {
                ("forest", new Vector3(0f, 0.1f, 5f), 338f), ("yard", new Vector3(-8f, 0.1f, 64f), 345f), ("allied squad", new Vector3(-7.5f, 0.1f, 22f), 165f), ("yard east", new Vector3(8f, 0.1f, 64f), 300f),
                ("roof", new Vector3(12f, 8.1f, 93f), 313f), ("escape", new Vector3(6f, 0.1f, 158f), 196f)
            };
            var body = motor.GetComponent<CharacterController>();
            Light sun = RenderSettings.sun;
            string[] near = { "Gate guard", "Yard west", "Yard east" }; // the groups that are awake outside
            foreach (Squad group in Object.FindObjectsByType<Squad>(FindObjectsSortMode.None))
                if (System.Array.IndexOf(near, group.name) < 0) foreach (EnemyBrain sleeper in group.Members) sleeper.gameObject.SetActive(false);
            using var draws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            using var passes = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
            using var triangles = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
            foreach (var (name, at, turn) in places)
                foreach (Vector2Int size in new[] { Upright, Sideways })
                {
                    phone.Turn(size, Dpi);
                    body.enabled = false;
                    motor.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, turn, 0f));
                    body.enabled = true;
                    yield return Frames(10);
                    report.Append($"{name},{(size == Upright ? "portrait" : "landscape")},{draws.LastValue},{passes.LastValue},{triangles.LastValue}");
                    sun.shadows = LightShadows.None;
                    yield return Frames(4);
                    report.AppendLine($",{draws.LastValue},{triangles.LastValue}");
                    sun.shadows = LightShadows.Soft;
                }
            File.WriteAllText(Path.Combine(Application.dataPath, "../../Logs/view-cost.csv"), report.ToString());
            Debug.Log("[ViewCost]\n" + report);
            Assert.IsTrue(draws.Valid && triangles.Valid);
        }

        IEnumerator PushStickForward()
        {
            var thumb = new Vector2(250f, 500f);
            phone.Touch(1, TouchPhase.Began, thumb);
            yield return Frames(2);
            for (int i = 1; i <= 10; i++) { phone.Touch(1, TouchPhase.Moved, thumb + Vector2.up * 20f * i); yield return null; }
            yield return Frames(10);
        }

        /// <summary>Inside the safe area, at least 48 dp when it can be pressed, and not on top of a neighbour.</summary>
        static void CheckPlaces(string screen)
        {
            float dp = ScreenInfo.Dpi / 160f;
            string where = $"{screen} {ScreenInfo.Size.x}x{ScreenInfo.Size.y}";
            var used = new List<(string name, Rect area)>();
            foreach (TwoWayRect item in Object.FindObjectsByType<TwoWayRect>(FindObjectsSortMode.InstanceID))
            {
                Rect area = OnScreen((RectTransform)item.transform);
                Rect safe = ScreenInfo.SafeArea;
                const float slack = 1f;
                Assert.IsTrue(area.xMin >= safe.xMin - slack && area.xMax <= safe.xMax + slack && area.yMin >= safe.yMin - slack && area.yMax <= safe.yMax + slack,
                    $"{where}: {item.name} {area} leaves the safe area {safe}");
                bool pressed = item.GetComponent<Button>() != null || item.name == "Crouch" || item.name == "Aim" || item.name == "Reload" || item.name.StartsWith("Fire");
                if (pressed) Assert.IsTrue(Mathf.Min(area.width, area.height) >= 48f * dp - slack, $"{where}: {item.name} is too small, {area.size / dp} dp");
                foreach (var (name, other) in used) Assert.IsFalse(area.Overlaps(other), $"{where}: {item.name} covers {name}");
                used.Add((item.name, area));
            }
            Assert.IsNotEmpty(used);
        }

        void CheckStick(Vector2 thumb)
        {
            string where = $"{ScreenInfo.Size.x}x{ScreenInfo.Size.y}";
            Assert.IsTrue(controls.StickActive, $"{where}: the stick did not start");
            var view = Object.FindFirstObjectByType<StickView>();
            var group = view.GetComponentInChildren<CanvasGroup>();
            Assert.AreEqual(1f, group.alpha, 0.01f, $"{where}: stick is faded");
            Rect knob = OnScreen((RectTransform)group.transform.Find("Knob"));
            Assert.Less(Vector2.Distance(knob.center, thumb), 3f, $"{where}: the knob is at {knob.center}, the thumb at {thumb}");
        }

        static Rect OnScreen(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            // Measured inside the canvas: the camera may already have moved on in this frame
            Canvas canvas = rect.GetComponentInParent<Canvas>().rootCanvas;
            Vector2 low = Pixel(corners[0]), high = Pixel(corners[2]);
            Vector2 Pixel(Vector3 world) => (Vector2)canvas.transform.InverseTransformPoint(world) * canvas.scaleFactor + (Vector2)ScreenInfo.Size * 0.5f;
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        static void Press(string name)
        {
            GameObject target = GameObject.Find(name);
            Assert.IsNotNull(target, $"{name} is not on the screen");
            target.GetComponent<Button>().onClick.Invoke();
        }

        void Save(string folder, string name)
        {
            var copy = new Texture2D(phone.Size.x, phone.Size.y, TextureFormat.RGB24, false);
            RenderTexture before = RenderTexture.active;
            RenderTexture.active = phone.Picture;
            copy.ReadPixels(new Rect(0, 0, copy.width, copy.height), 0, 0);
            copy.Apply();
            RenderTexture.active = before;
            byte[] png = copy.EncodeToPNG();
            for (int attempt = 1; ; attempt++) // a picture viewer may hold the old file for a moment
            {
                try { File.WriteAllBytes(Path.Combine(folder, name + ".png"), png); break; }
                catch (IOException) when (attempt < 12) { System.Threading.Thread.Sleep(400); }
            }
            Object.Destroy(copy);
        }

        static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++) yield return null;
        }
    }
}
