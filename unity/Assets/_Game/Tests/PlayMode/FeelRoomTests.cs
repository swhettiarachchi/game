using System.Collections;
using System.IO;
using System.Linq;
using Game.AI;
using Game.Player;
using Game.UI;
using Game.Weapons;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Game.Tests
{
    /// <summary>The room of studio step B: boards, a guard who can be fooled, and the marks that make hiding readable.</summary>
    public sealed class FeelRoomTests
    {
        Phone phone;
        PlayerMotor motor;
        FeelRoom room;

        [UnitySetUp] public IEnumerator Load()
        {
            ShootingChoice.Reset();
            foreach (string key in new[] { "screen.direction", "graphics.level" }) PlayerPrefs.DeleteKey(key);
            Random.InitState(412);
            AudioListener.volume = 0f;
            yield return SceneManager.LoadSceneAsync("FeelRoom");
            Time.captureDeltaTime = 1f / 30f;
            motor = Object.FindFirstObjectByType<PlayerMotor>();
            room = Object.FindFirstObjectByType<FeelRoom>();
            phone = new Phone(new Vector2Int(1080, 2400), 400f);
            yield return Seconds(0.5f);
        }

        [TearDown] public void Restore()
        {
            phone.PutAway();
            Time.captureDeltaTime = 0f;
        }

        [UnityTest] public IEnumerator PlayerStartsUnseen()
        {
            yield return Seconds(6f);
            Assert.AreEqual(EnemyBrain.State.Guard, room.Guard.Current);
            Assert.IsFalse(FightState.Alert);
        }

        [UnityTest] public IEnumerator BoardFallsAndStandsUpAgain()
        {
            var board = Object.FindObjectsByType<PracticeTarget>(FindObjectsSortMode.None).OrderBy(b => b.transform.position.z).First();
            Transform eye = Camera.main.transform;
            Vector3 from = eye.position;
            var rifle = Object.FindFirstObjectByType<Rifle>();
            Assert.IsTrue(Physics.Raycast(board.AimPoint + Vector3.back * 8f, Vector3.forward, out RaycastHit hit, 20f), "nothing to hit");
            var area = hit.collider.GetComponent<HitArea>();
            Assert.AreSame(board, area.Owner);
            int shots = 0;
            while (board.Alive && shots < 20) { area.Owner.TakeHit(new Hit(rifle.Settings.DamageAt(10f), hit.point, Vector3.forward, false)); shots++; }
            Assert.That(shots, NUnit.Framework.Is.InRange(2, 6));
            yield return Seconds(0.6f);
            Assert.Greater(board.transform.localEulerAngles.x, 80f);
            yield return Seconds(4f);
            Assert.IsTrue(board.Alive);
            Assert.Less(board.transform.localEulerAngles.x, 1f);
        }

        [UnityTest] public IEnumerator GuardNoticesSlowlyAndTheArcShowsIt([Values(false, true)] bool landscape)
        {
            if (landscape) { phone.Turn(new Vector2Int(2400, 1080), 400f); yield return Seconds(0.5f); }
            StandInFront(15f);
            Transform arc = Object.FindFirstObjectByType<CombatHud>().GetComponentsInChildren<RectTransform>(true).First(t => t.name == "Noticed by");
            float shownFor = 0f, most = 0f;
            for (float t = 0f; t < 4f && !room.Guard.InContact; t += Time.deltaTime)
            {
                yield return null;
                if (!arc.gameObject.activeSelf) continue;
                shownFor += Time.deltaTime;
                most = Mathf.Max(most, room.Guard.GetComponent<EnemyHealth>().Notice);
                if (most > 0.5f && shownFor < 10f) { yield return null; yield return null; Save($"feel_notice_{(landscape ? "landscape" : "portrait")}"); shownFor += 10f; }
            }
            Assert.IsTrue(room.Guard.InContact, "he never saw somebody standing in front of him");
            Assert.Greater(shownFor % 10f, 0.25f, "no time to react");
            yield return Seconds(0.3f);
            Assert.IsFalse(arc.gameObject.activeSelf, "the arc stays after the fight began");
        }

        [UnityTest] public IEnumerator LowCoverHidesACrouchedPlayer()
        {
            motor.UseInput(new Down());
            Put(new Vector3(8f, 0.1f, 218.1f), 0f);
            yield return Seconds(3.5f); // what he saw before the player was down is forgotten
            Assert.AreEqual(PlayerMotor.Stance.Crouch, motor.Current);
            for (float t = 0f; t < 25f; t += Time.deltaTime)
            {
                yield return null;
                Assert.Less(room.Guard.GetComponent<EnemyHealth>().Notice, 0.05f, $"seen behind low cover from {room.Guard.transform.position}");
            }
            Assert.AreEqual(EnemyBrain.State.Guard, room.Guard.Current);
        }

        [UnityTest, Timeout(600000)] public IEnumerator GuardGivesUpAndGoesBackToHisRound()
        {
            StandInFront(12f);
            for (float t = 0f; t < 4f && !room.Guard.InContact; t += Time.deltaTime) yield return null;
            Assert.IsTrue(room.Guard.InContact);
            Put(new Vector3(-10f, 0.1f, 202f), 0f); // behind two walls
            float calmAfter = -1f;
            for (float t = 0f; t < 90f; t += Time.deltaTime)
            {
                yield return null;
                if (room.Guard.Current != EnemyBrain.State.Guard) continue;
                calmAfter = t;
                break;
            }
            Assert.That(calmAfter, NUnit.Framework.Is.InRange(8f, 89f), "he forgets too soon or never");
            Vector3 before = room.Guard.transform.position;
            yield return Seconds(12f);
            Assert.Greater(Vector3.Distance(before, room.Guard.transform.position), 1f, "he does not walk his round again");
        }

        [UnityTest] public IEnumerator ANewGuardComesAfterTheLastOneFell()
        {
            EnemyBrain first = room.Guard;
            first.GetComponent<EnemyHealth>().TakeHit(new Hit(500f, first.Eye, Vector3.forward, true));
            yield return Seconds(2f);
            Assert.IsFalse(room.Guard.Alive);
            yield return Seconds(8f);
            Assert.AreNotSame(first, room.Guard);
            Assert.IsTrue(room.Guard.Alive);
            Assert.IsFalse(FightState.Active);
        }

        [UnityTest] public IEnumerator TakePictures()
        {
            foreach (var (name, size) in new[] { ("portrait", new Vector2Int(1080, 2400)), ("landscape", new Vector2Int(2400, 1080)) })
            {
                phone.Turn(size, 400f);
                Put(new Vector3(-1f, 0.1f, 203f), 350f); yield return Seconds(0.6f); yield return null; yield return null; Save($"feel_start_{name}");
                Put(new Vector3(-8f, 0.1f, 207f), 0f); yield return Seconds(0.6f); yield return null; yield return null; Save($"feel_range_{name}");
                Put(new Vector3(9.5f, 0.1f, 214.5f), 345f); yield return Seconds(0.2f); yield return null; yield return null; Save($"feel_guard_{name}");
                Put(new Vector3(-1f, 0.1f, 203f), 0f);
            }
        }

        [UnityTest] public IEnumerator FarDoorLeadsToTheMission()
        {
            Put(new Vector3(9f, 0.1f, 248.5f), 0f);
            for (int i = 0; i < 600 && SceneManager.GetActiveScene().name != "LastSignal"; i++) yield return null;
            Assert.AreEqual("LastSignal", SceneManager.GetActiveScene().name);
        }

        sealed class Down : IPlayerInput
        {
            bool sent;
            public Vector2 Move => Vector2.zero;
            public Vector2 LookDegrees => Vector2.zero;
            public bool Sprint => false;
            public bool CrouchPressed { get { bool now = !sent; sent = true; return now; } }
        }

        void StandInFront(float distance)
        {
            // An open lane in the guard half of the room
            Transform guard = room.Guard.transform;
            var spots = from x in Enumerable.Range(-3, 14) from z in Enumerable.Range(215, 30) select new Vector3(x, 0.1f, z);
            Vector3 best = spots.Where(p => Vector3.Angle(guard.forward, p - guard.position) < 35f && !Physics.CheckCapsule(p + Vector3.up * 0.5f, p + Vector3.up * 1.6f, 0.4f, GameLayers.WorldMask)
                    && !Physics.Linecast(room.Guard.Eye, p + Vector3.up * 1.6f, GameLayers.WorldMask) && !Physics.Linecast(room.Guard.Eye, p + Vector3.up * 1.2f, GameLayers.WorldMask))
                .OrderBy(p => Mathf.Abs(Vector3.Distance(p, guard.position) - distance)).First();
            Put(best, Quaternion.LookRotation(guard.position - best).eulerAngles.y);
        }

        void Put(Vector3 at, float turn)
        {
            var body = motor.GetComponent<CharacterController>();
            body.enabled = false;
            motor.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, turn, 0f));
            body.enabled = true;
            Physics.SyncTransforms();
        }

        void Save(string name)
        {
            RenderTexture.active = phone.Picture;
            var copy = new Texture2D(phone.Picture.width, phone.Picture.height, TextureFormat.RGB24, false);
            copy.ReadPixels(new Rect(0, 0, copy.width, copy.height), 0, 0);
            RenderTexture.active = null;
            string folder = Path.Combine(Application.dataPath, "../../Screenshots/feel");
            Directory.CreateDirectory(folder);
            File.WriteAllBytes(Path.Combine(folder, name + ".png"), copy.EncodeToPNG());
            Object.Destroy(copy);
        }

        static IEnumerator Seconds(float time)
        {
            for (float t = 0f; t < time; t += Time.deltaTime)
            {
                Assert.Greater(Time.timeScale, 0f, "the game stopped: the player fell or the pause menu opened");
                yield return null;
            }
        }
    }
}
