using System.Collections;
using System.IO;
using Game.Player;
using Game.UI;
using Game.Weapons;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Game.Tests
{
    /// <summary>Every play button does its work with a real touch, in both directions, and shows it in the same frame.</summary>
    public sealed class ButtonTests
    {
        static readonly Vector2Int Upright = new Vector2Int(1080, 2400), Sideways = new Vector2Int(2400, 1080);
        static readonly bool[] Both = { false, true };

        Phone phone;
        PlayerMotor motor;
        Rifle rifle;
        GrenadeThrower grenade;
        TouchControls controls;

        [UnitySetUp] public IEnumerator Load()
        {
            foreach (string key in new[] { "screen.direction", "aim.help", "second.fire", "graphics.level" }) PlayerPrefs.DeleteKey(key);
            ShootingChoice.Reset();
            AudioListener.volume = 0f;
            yield return SceneManager.LoadSceneAsync("FeelRoom");
            motor = Object.FindFirstObjectByType<PlayerMotor>();
            rifle = Object.FindFirstObjectByType<Rifle>();
            grenade = Object.FindFirstObjectByType<GrenadeThrower>();
            controls = Object.FindFirstObjectByType<TouchControls>();
            phone = new Phone(Upright, 400f);
            yield return Wait(0.3f);
        }

        [UnityTearDown] public IEnumerator Clean()
        {
            phone.PutAway();
            ShootingChoice.Reset();
            yield return null;
        }

        [UnityTest] public IEnumerator JumpLeavesTheGroundAndLands([ValueSource(nameof(Both))] bool wide)
        {
            yield return Turn(wide);
            float floor = motor.transform.position.y, top = floor;
            yield return Tap("Jump", 3);
            for (float t = 0f; t < 1.2f; t += Time.deltaTime) { top = Mathf.Max(top, motor.transform.position.y); yield return null; }
            Assert.That(top - floor, Is.InRange(0.6f, 1.0f));
            Assert.AreEqual(floor, motor.transform.position.y, 0.05f);
        }

        [UnityTest] public IEnumerator PlayerMovesResizesAndFadesButtons([ValueSource(nameof(Both))] bool wide)
        {
            for (int i = 0; i < HudLayout.Slots; i++) PlayerPrefs.DeleteKey("hud.layout." + i);
            HudLayout.Slot = 0;
            yield return Turn(wide);
            Click("Pause"); yield return null;
            Click("Move buttons"); yield return null; yield return null;
            var editor = Object.FindFirstObjectByType<LayoutEditor>();
            var jump = (RectTransform)GameObject.Find("Jump").transform;
            Vector2 home = jump.anchoredPosition, at = Middle("Jump");
            float unit = jump.GetComponentInParent<Canvas>().rootCanvas.scaleFactor;

            // Moved to a free place
            Vector2 step = wide ? new Vector2(-60f, 60f) : new Vector2(-60f, 210f);
            editor.Pick(at); Assert.AreEqual("Jump", editor.Chosen.name);
            editor.DragTo(at + step * unit); editor.Drop();
            Assert.Less(Vector2.Distance(home + step, jump.anchoredPosition), 1f);
            // On top of another button: refused
            editor.Pick(Middle("Jump")); editor.DragTo(Middle("Fire")); editor.Drop();
            Assert.Less(Vector2.Distance(home + step, jump.anchoredPosition), 1f, "a button may not cover another");
            editor.Pick(Middle("Jump")); editor.DragTo(new Vector2(-300f, -300f)); editor.Drop();
            Assert.Less(Vector2.Distance(home + step, jump.anchoredPosition), 1f, "a button may not leave the screen");
            editor.Resize(0.2f); editor.Fade(-0.3f);
            Assert.AreEqual(1.2f, jump.localScale.x, 0.01f);
            Assert.AreEqual(0.7f, jump.GetComponent<CanvasGroup>().alpha, 0.01f);
            for (int i = 0; i < 12; i++) editor.Resize(-0.2f);
            Assert.GreaterOrEqual(jump.rect.width * jump.localScale.x, 47.9f, "never smaller than a fingertip");
            yield return null; yield return null;
            Save($"layout_{(wide ? "landscape" : "portrait")}");

            // The other direction and the other layouts keep their own places
            yield return Turn(!wide);
            Assert.AreEqual(1f, jump.localScale.x, 0.001f);
            yield return Turn(wide);
            Assert.Less(Vector2.Distance(home + step, jump.anchoredPosition), 1f);
            editor.Use(1); Assert.Less(Vector2.Distance(home, jump.anchoredPosition), 0.1f);
            editor.Use(0); Assert.Less(Vector2.Distance(home + step, jump.anchoredPosition), 1f);
            editor.ResetAll(); Assert.Less(Vector2.Distance(home, jump.anchoredPosition), 0.1f);
            Click("Layout done"); yield return null;
            Click("Continue"); yield return null;
            Assert.IsTrue(controls.enabled);
        }

        static void Click(string name) => GameObject.Find(name).GetComponent<Button>().onClick.Invoke();

        [UnityTest] public IEnumerator CardsSwapTheGun([ValueSource(nameof(Both))] bool wide)
        {
            yield return Turn(wide);
            yield return Tap("Card pistol", 3);
            Assert.AreEqual(1, rifle.Slot);
            yield return Wait(0.7f);
            Assert.AreEqual(1, rifle.Shown);
            int before = rifle.Ammo.InGun, main = rifle.AmmoOf(0).InGun;
            phone.Touch(4, UnityEngine.InputSystem.TouchPhase.Began, Middle("Fire"));
            yield return Wait(0.6f);
            Assert.AreEqual(before - 1, rifle.Ammo.InGun, "a pistol fires once for each press");
            Assert.AreEqual(main, rifle.AmmoOf(0).InGun);
            phone.Touch(4, UnityEngine.InputSystem.TouchPhase.Ended, Middle("Fire"));
            yield return null;
            yield return Tap("Card rifle", 5);
            yield return Wait(0.7f);
            Assert.AreEqual(0, rifle.Shown);
        }

        [UnityTest] public IEnumerator SwapStopsAReload()
        {
            rifle.Ammo.TryFire();
            yield return Tap("Reload", 3);
            Assert.IsTrue(rifle.Reloading);
            yield return Tap("Card pistol", 4);
            Assert.IsFalse(rifle.Reloading);
            Assert.AreEqual(29, rifle.AmmoOf(0).InGun);
        }

        [UnityTest] public IEnumerator GrenadeKnocksDownBoardsAndRecharges([ValueSource(nameof(Both))] bool wide)
        {
            yield return Turn(wide);
            Put(new Vector3(-10f, 0.1f, 205f), 0f);
            yield return Wait(0.2f);
            int fell = 0;
            void Count(string name) => fell++;
            Targets.Fell += Count;
            yield return Tap("Grenade", 3);
            Assert.IsTrue(grenade.Flying);
            Assert.Less(grenade.Ready, 0.2f);
            yield return Wait(3f);
            Targets.Fell -= Count;
            Assert.IsFalse(grenade.Flying);
            Assert.Greater(fell, 0, $"it burst at {grenade.Place}");
            yield return Tap("Grenade", 4);
            Assert.IsFalse(grenade.Flying, "not ready yet");
        }

        [UnityTest] public IEnumerator SprintLockRunsWithoutAThumb([ValueSource(nameof(Both))] bool wide)
        {
            yield return Turn(wide);
            Put(new Vector3(-2f, 0.1f, 202f), 90f);
            yield return Tap("Sprint lock", 3);
            yield return Wait(0.6f);
            Assert.IsTrue(motor.Sprinting);
            yield return Tap("Sprint lock", 4);
            yield return Wait(0.5f);
            Assert.Less(motor.PlanarSpeed, 0.5f);
        }

        [UnityTest] public IEnumerator PressIsSeenInTheSameFrame()
        {
            Transform look = GameObject.Find("Crouch").transform.Find("Look");
            var disc = look.GetComponent<Image>();
            Color before = disc.color;
            phone.Touch(3, UnityEngine.InputSystem.TouchPhase.Began, Middle("Crouch"));
            int frames = 0;
            while (!controls.Held((RectTransform)look.parent) && frames++ < 5) yield return null;
            yield return null; // the picture of that frame is finished now
            Assert.Less(look.localScale.x, 0.95f);
            Assert.AreNotEqual(before, disc.color);
            phone.Touch(3, UnityEngine.InputSystem.TouchPhase.Ended, Middle("Crouch"));
            yield return Wait(0.4f);
            Assert.AreEqual(1f, look.localScale.x, 0.001f);
            Assert.AreEqual(before, disc.color);
        }

        [UnityTest] public IEnumerator FireHidesOnlyWithAutoShoot()
        {
            GameObject fire = GameObject.Find("Fire");
            ShootingChoice.HideFire = true;
            yield return null; yield return null;
            Assert.IsFalse(fire.activeSelf);
            ShootingChoice.Shoot = ShootingChoice.Auto.Off;
            yield return null; yield return null;
            Assert.IsTrue(fire.activeSelf);
        }

        [UnityTest] public IEnumerator GoalsFollowTheWork()
        {
            var goals = Object.FindFirstObjectByType<GoalTrack>();
            for (int i = 0; i < 5; i++) Targets.Fall("Target");
            yield return null;
            Assert.AreEqual(1, goals.Current);
            Assert.IsTrue(goals.HasPlace);
            Put(new Vector3(9.5f, 0.1f, 215.5f), 0f);
            yield return null; yield return null;
            Assert.AreEqual(2, goals.Current);
        }

        [UnityTest] public IEnumerator TakePictures()
        {
            foreach (bool wide in Both)
            {
                yield return Turn(wide);
                string name = wide ? "landscape" : "portrait";
                Put(new Vector3(-6f, 0.1f, 203f), 0f);
                yield return Wait(0.5f);
                Save($"buttons_1_ready_{name}");
                Targets.Fall("Target");
                yield return Wait(0.2f);
                Targets.Fall("Guard");
                yield return Tap("Grenade", 7);
                yield return Tap("Aim", 5);
                yield return Wait(0.5f);
                phone.Touch(6, UnityEngine.InputSystem.TouchPhase.Began, Middle("Jump"));
                yield return null; yield return null;
                Save($"buttons_2_aiming_{name}");
                phone.Touch(6, UnityEngine.InputSystem.TouchPhase.Ended, Middle("Jump"));
                yield return Tap("Aim", 5);
                while (rifle.Ammo.InGun > 0) rifle.Ammo.TryFire();
                yield return Tap("Reload", 8);
                yield return Wait(0.9f);
                Save($"buttons_3_reload_{name}");
                yield return Wait(2f);
                yield return Tap("Card pistol", 9);
                yield return Wait(0.8f);
                Save($"buttons_4_pistol_{name}");
                yield return Tap("Card rifle", 9);
                yield return Wait(1f);
            }
        }

        IEnumerator Turn(bool wide)
        {
            phone.Turn(wide ? Sideways : Upright, 400f);
            yield return Wait(0.35f);
        }

        void Put(Vector3 at, float turn)
        {
            var body = motor.GetComponent<CharacterController>();
            body.enabled = false;
            motor.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, turn, 0f));
            body.enabled = true;
        }

        IEnumerator Tap(string name, int finger)
        {
            Vector2 at = Middle(name);
            phone.Touch(finger, UnityEngine.InputSystem.TouchPhase.Began, at);
            yield return null;
            phone.Touch(finger, UnityEngine.InputSystem.TouchPhase.Ended, at);
            yield return null;
            yield return null;
        }

        static Vector2 Middle(string name)
        {
            var rect = (RectTransform)GameObject.Find(name).transform;
            Canvas canvas = rect.GetComponentInParent<Canvas>().rootCanvas;
            return (Vector2)canvas.transform.InverseTransformPoint(rect.position) * canvas.scaleFactor + (Vector2)ScreenInfo.Size * 0.5f;
        }

        static IEnumerator Wait(float seconds)
        {
            for (float t = 0f; t < seconds; t += Time.timeScale > 0f ? Time.deltaTime : Time.unscaledDeltaTime) yield return null; // the menu stops the clock
        }

        void Save(string name)
        {
            string folder = Path.Combine(Application.dataPath, "../../Screenshots/modern/now");
            Directory.CreateDirectory(folder);
            var copy = new Texture2D(phone.Size.x, phone.Size.y, TextureFormat.RGB24, false);
            RenderTexture before = RenderTexture.active;
            RenderTexture.active = phone.Picture;
            copy.ReadPixels(new Rect(0, 0, copy.width, copy.height), 0, 0);
            RenderTexture.active = before;
            File.WriteAllBytes(Path.Combine(folder, name + ".png"), copy.EncodeToPNG());
            Object.Destroy(copy);
        }
    }
}
