using System.Collections;
using System.Linq;
using Game.AI;
using Game.Player;
using Game.UI;
using Game.Weapons;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Game.Tests
{
    /// <summary>Shooting, reloading and fighting in the real scene, with real touches where the player uses a button.</summary>
    public sealed partial class CombatTests
    {
        sealed class Hands : IWeaponInput
        {
            public bool Fire { get; set; }
            public bool AimPressed { get; set; }
            public bool ReloadPressed { get; set; }
        }

        const float Dpi = 400f;
        static readonly Vector2Int Upright = new Vector2Int(1080, 2400), Sideways = new Vector2Int(2400, 1080);

        Phone phone;
        PlayerMotor motor;
        PlayerHealth health;
        TouchControls controls;
        Rifle rifle;
        Squad squad;
        Squad[] groups;
        Transform eye;
        EnemyBrain[] enemies;

        [UnitySetUp] public IEnumerator LoadScene()
        {
            foreach (string key in new[] { "screen.direction", "aim.help", "second.fire", "music.level", "graphics.level" }) PlayerPrefs.DeleteKey(key);
            ShootingChoice.Reset();
            Random.InitState(412);
            AudioListener.volume = 0f; // tests run while the user works at this computer
            yield return SceneManager.LoadSceneAsync("LastSignal");
            Time.captureDeltaTime = 1f / 60f;
            motor = Object.FindFirstObjectByType<PlayerMotor>();
            health = motor.GetComponent<PlayerHealth>();
            controls = Object.FindFirstObjectByType<TouchControls>();
            rifle = Object.FindFirstObjectByType<Rifle>();
            groups = Object.FindObjectsByType<Squad>(FindObjectsSortMode.None);
            foreach (Squad group in groups) group.enabled = false;
            squad = groups.First(g => g.name == "Yard west");
            eye = Camera.main.transform;
            enemies = squad.Members;
            phone = new Phone(Upright, Dpi);
            yield return Frames(15);
        }

        [TearDown] public void Restore()
        {
            phone.PutAway();
            ShootingChoice.Reset();
            Time.captureDeltaTime = 0f;
            foreach (string key in new[] { "screen.direction", "aim.help", "second.fire", "music.level", "graphics.level" }) PlayerPrefs.DeleteKey(key);
        }

        [UnityTest] public IEnumerator FireKeepsGoingThroughATurnAndStopsWithTheFinger()
        {
            phone.Touch(1, TouchPhase.Began, Middle("Fire"));
            yield return Frames(20);
            Assert.IsTrue(controls.Fire);
            int before = rifle.Ammo.InGun;
            Assert.Less(before, 30);
            phone.Turn(Sideways, Dpi);
            for (int i = 0; i < 30; i++)
            {
                phone.Touch(1, TouchPhase.Moved, new Vector2(2100f, 260f));
                yield return null;
                Assert.IsTrue(controls.Fire, $"stopped firing {i} frames after the turn");
            }
            Assert.Less(rifle.Ammo.InGun, before - 3);
            phone.Touch(1, TouchPhase.Ended, new Vector2(2100f, 260f));
            yield return Frames(3);
            int after = rifle.Ammo.InGun;
            yield return Frames(20);
            Assert.IsFalse(controls.Fire);
            Assert.AreEqual(after, rifle.Ammo.InGun, "still firing without a finger");
        }

        [UnityTest] public IEnumerator FireFingerLostDuringTheTurnStops()
        {
            phone.Touch(1, TouchPhase.Began, Middle("Fire"));
            yield return Frames(10);
            phone.Turn(Sideways, Dpi);
            phone.Touch(1, TouchPhase.Canceled, new Vector2(2100f, 260f));
            yield return Frames(3);
            Assert.IsFalse(controls.Fire);
        }

        [UnityTest] public IEnumerator ReloadFinishesThroughATurn()
        {
            yield return Tap("Fire", 1);
            Assert.AreEqual(29, rifle.Ammo.InGun);
            yield return Tap("Reload", 2);
            Assert.IsTrue(rifle.Reloading);
            Assert.IsFalse(rifle.EmptyReload);
            float part = rifle.ReloadPart;
            phone.Turn(Sideways, Dpi);
            yield return Frames(5);
            Assert.Greater(rifle.ReloadPart, part, "the turn started the reload again");
            yield return Seconds(rifle.Settings.reloadTime);
            Assert.IsFalse(rifle.Reloading);
            Assert.AreEqual(31, rifle.Ammo.InGun, "one round stays in the chamber");
            Assert.AreEqual(148, rifle.Ammo.Spare);
        }

        [UnityTest] public IEnumerator SecondFireButtonExistsOnlySidewaysAndCanBeSwitchedOff()
        {
            Assert.IsNull(GameObject.Find("Fire 2"));
            phone.Turn(Sideways, Dpi);
            yield return Frames(15);
            yield return Tap("Fire 2", 1);
            Assert.AreEqual(29, rifle.Ammo.InGun);
            Press("Pause");
            Press("Shooting");
            Press("Second fire");
            Press("Back");
            Press("Continue");
            yield return null;
            Assert.IsNull(GameObject.Find("Fire 2"));
            phone.Turn(Upright, Dpi);
            yield return Frames(3);
            phone.Turn(Sideways, Dpi);
            yield return Frames(3);
            Assert.IsNull(GameObject.Find("Fire 2"), "came back after a turn");
        }

        [UnityTest] public IEnumerator SightIsInTheMiddleInBothDirections()
        {
            yield return Tap("Aim", 1);
            foreach (Vector2Int size in new[] { Upright, Sideways })
            {
                phone.Turn(size, Dpi);
                yield return Seconds(1.5f);
                Assert.IsTrue(rifle.Aiming, "aiming was lost in the turn");
                Vector3 sight = eye.InverseTransformPoint(Object.FindFirstObjectByType<RifleView>().transform.TransformPoint(new Vector3(0f, 0.056f, 0.10f)));
                Assert.Less(new Vector2(sight.x, sight.y).magnitude, 0.003f, $"{size}: the sight is at {sight}");
            }
        }

        [UnityTest] public IEnumerator RateOfFireIsTheSameAtThirtyFrames()
        {
            var fired = new int[2];
            var hands = new Hands();
            rifle.UseInput(hands);
            for (int i = 0; i < 2; i++)
            {
                Time.captureDeltaTime = i == 0 ? 1f / 60f : 1f / 30f;
                yield return Seconds(0.5f);
                int before = rifle.Ammo.InGun;
                hands.Fire = true;
                yield return Seconds(1f);
                hands.Fire = false;
                yield return null;
                fired[i] = before - rifle.Ammo.InGun;
            }
            Assert.AreEqual(fired[0], fired[1], 1);
            Assert.AreEqual(rifle.Settings.roundsPerMinute / 60f, fired[0], 1.1f);
        }

        [UnityTest] public IEnumerator AimedShotsKillAnEnemy()
        {
            EnemyBrain enemy = NeedEnemy();
            var target = enemy.GetComponent<EnemyHealth>();
            yield return StandBefore(enemy.transform, 9f);
            var hands = new Hands();
            rifle.UseInput(hands);
            hands.AimPressed = true;
            yield return null;
            hands.AimPressed = false;
            yield return Seconds(0.4f);
            int hits = 0, kills = 0;
            rifle.TargetHit += (head, killed) => { hits++; if (killed) kills++; };
            for (int i = 0; i < 12 && target.Alive; i++)
            {
                LookAt(target.AimPoint);
                yield return null; // the camera follows in LateUpdate
                hands.Fire = true;
                yield return null;
                hands.Fire = false;
                yield return Seconds(0.45f);
            }
            Assert.IsFalse(target.Alive, $"alive after {hits} hits");
            Assert.AreEqual(1, kills);
            Assert.LessOrEqual(hits, 4);
            Assert.AreEqual(EnemyBrain.State.Dead, enemy.Current);
            Assert.IsTrue(enemy.GetComponentsInChildren<Collider>().All(c => !c.enabled), "the body still stops bullets");
            yield return Seconds(3.5f);
            Assert.Less(enemy.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head).position.y, 0.6f, "he did not fall");
        }

        [UnityTest] public IEnumerator EnemyBulletsStopAtAWall()
        {
            EnemyBrain enemy = NeedEnemy();
            yield return StandBefore(enemy.transform, 9f);
            var gun = enemy.GetComponent<EnemyGun>();
            Vector3 chest = motor.transform.position + Vector3.up * 1.2f;
            Assert.IsTrue(gun.Shoot(enemy.Eye, chest, true), "an open shot must hit");
            Assert.Less(health.Health, 100f);
            float before = health.Health;
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.position = (enemy.Eye + chest) * 0.5f;
            wall.transform.localScale = Vector3.one * 3f;
            Physics.SyncTransforms();
            for (int i = 0; i < 10; i++) Assert.IsFalse(gun.Shoot(enemy.Eye, chest, true));
            Assert.AreEqual(before, health.Health);
            Object.Destroy(wall);
        }

        [UnityTest] public IEnumerator EnemiesHearShotsAndLeaveTheirPost()
        {
            NeedEnemy();
            squad.enabled = true;
            yield return Seconds(1f);
            Assert.IsTrue(enemies.All(e => e.Current == EnemyBrain.State.Guard), "they noticed the player through the rocks");
            Noise.Make(new Vector3(-9f, 1f, 50f), 60f);
            yield return Seconds(1f);
            Assert.IsTrue(enemies.All(e => e.Current != EnemyBrain.State.Guard));
        }

        [UnityTest, Timeout(240000)] public IEnumerator AFightIsDangerousButFair()
        {
            NeedEnemy();
            yield return Place(new Vector3(-9f, 0.05f, 50f), 0f);
            squad.enabled = true;
            float firstHurt = -1f, clock = 0f;
            int inCover = 0, most = 0;
            bool fight = false, ran = false, shot = false;
            health.Hurt += _ => { if (firstHurt < 0f) firstHurt = clock; };
            var feet = enemies.Select(e => e.transform.position).ToArray();
            while (clock < 25f && health.Alive)
            {
                yield return null;
                clock += Time.deltaTime;
                fight |= FightState.Active;
                ran |= enemies.Any(e => e.Current == EnemyBrain.State.Run);
                int shooting = enemies.Count(e => e.Current == EnemyBrain.State.Shoot);
                shot |= shooting > 0;
                most = Mathf.Max(most, shooting);
                inCover = Mathf.Max(inCover, enemies.Count(e => e.InCover && !e.SeesPlayer));
            }
            Debug.Log($"[Fight] first hit after {firstHurt:0.0} s, ended at {clock:0.0} s with {health.Health:0} health, {inCover} in cover at once, {most} shooting at once");
            Assert.IsTrue(fight && ran && shot, $"fight {fight}, ran {ran}, shot {shot}");
            Assert.Greater(inCover, 0, "nobody used cover");
            Assert.LessOrEqual(most, 2, "too many shoot at once");
            Assert.Greater(firstHurt, 1.5f, "hit before the player could react");
            Assert.Greater(clock, 6f, "a player who stands still dies too fast");
            for (int i = 0; i < feet.Length; i++) Assert.Less(enemies[i].transform.position.y, 0.4f);
            Assert.IsTrue(enemies.Where((e, i) => Vector3.Distance(e.transform.position, feet[i]) > 2f).Any());
        }

        [UnityTest] public IEnumerator TurningThePhoneInARealFightWaitsForATap()
        {
            EnemyBrain enemy = NeedEnemy();
            yield return StandBefore(enemy.transform, 9f);
            squad.enabled = true;
            for (int i = 0; i < 180 && !FightState.Active; i++) yield return null;
            Assert.IsTrue(FightState.Active);
            phone.Touch(1, TouchPhase.Began, Middle("Fire"));
            yield return Frames(6);
            phone.Turn(Sideways, Dpi);
            yield return Frames(3);
            var pause = Object.FindFirstObjectByType<PauseMenu>();
            Assert.AreEqual(PauseMenu.State.TapToContinue, pause.Current);
            Assert.IsFalse(controls.Fire);
            int rounds = rifle.Ammo.InGun;
            Press("Tap to continue");
            yield return Frames(20);
            Assert.AreEqual(rounds, rifle.Ammo.InGun, "an old finger fired after the pause");
        }

        [UnityTest] public IEnumerator PlayerGoesDownAndMayTryAgain()
        {
            health.TakeHit(new Hit(500f, Vector3.zero, Vector3.forward, false));
            yield return null;
            var pause = Object.FindFirstObjectByType<PauseMenu>();
            Assert.AreEqual(PauseMenu.State.Down, pause.Current);
            phone.Turn(Sideways, Dpi);
            yield return Frames(3);
            Assert.AreEqual(PauseMenu.State.Down, pause.Current);
            Press("Down");
            yield return Frames(3);
            Assert.IsTrue(Object.FindFirstObjectByType<PlayerHealth>().Alive);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(FightState.Active);
        }

        [UnityTest] public IEnumerator HealthComesBack()
        {
            health.TakeHit(new Hit(50f, Vector3.zero, Vector3.forward, false));
            yield return Seconds(3f);
            Assert.AreEqual(50f, health.Health, 0.01f);
            yield return Seconds(3f);
            Assert.AreEqual(100f, health.Health, 0.01f);
        }

        [UnityTest] public IEnumerator AimHelpIsTheSameInBothDirections()
        {
            EnemyBrain enemy = NeedEnemy();
            var target = enemy.GetComponent<EnemyHealth>();
            var help = Object.FindFirstObjectByType<AimAssist>();
            var scale = new float[4];
            var turned = new float[4];
            for (int i = 0; i < 4; i++)
            {
                phone.Turn(i % 2 == 0 ? Upright : Sideways, Dpi);
                yield return StandBefore(enemy.transform, 9f);
                yield return Frames(20);
                LookAt(target.AimPoint, 2f);
                yield return Frames(12);
                scale[i] = help.Scale;
                float before = motor.transform.eulerAngles.y;
                var from = new Vector2(phone.Size.x * 0.6f, phone.Size.y * 0.7f);
                phone.Touch(7 + i, TouchPhase.Began, from);
                yield return Frames(2);
                for (int step = 1; step <= 20; step++) { phone.Touch(7 + i, TouchPhase.Moved, from + Vector2.right * step); yield return null; }
                phone.Touch(7 + i, TouchPhase.Ended, from);
                yield return Frames(2);
                turned[i] = Mathf.DeltaAngle(before, motor.transform.eulerAngles.y);
            }
            Assert.Less(scale[0], 0.9f, "no help near an enemy");
            Assert.AreEqual(scale[0], scale[1], 0.02f);
            // The target is looked for 12 times a second, so single tries differ by a few percent in the same direction too
            Assert.AreEqual(turned[0] + turned[2], turned[1] + turned[3], 0.2f, string.Join(", ", turned));
            AimAssist.Level = 0;
            yield return Frames(2);
            Assert.AreEqual(1f, help.Scale);
        }

        [UnityTest] public IEnumerator FightingMakesNoGarbage()
        {
            NeedEnemy();
            yield return StandBefore(enemies[0].transform, 12f);
            var hands = new Hands { Fire = true };
            rifle.UseInput(hands);
            squad.enabled = true;
            yield return Seconds(2f);
            var parts = new MonoBehaviour[] { controls, rifle, Object.FindFirstObjectByType<RifleView>(), Object.FindFirstObjectByType<AimAssist>(), Object.FindFirstObjectByType<AutoShoot>(), Object.FindFirstObjectByType<AutoReload>(), Object.FindFirstObjectByType<CombatHud>(), squad, enemies[0], enemies[1], motor, Object.FindFirstObjectByType<Game.Sound.MusicPlayer>(), Object.FindFirstObjectByType<Game.Sound.Surroundings>() };
            foreach (MonoBehaviour part in parts)
            {
                string call = part.GetType().GetMethod("Update", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) != null ? "Update" : "LateUpdate";
                var work = (System.Action)System.Delegate.CreateDelegate(typeof(System.Action), part, call);
                work();
                Assert.That(() => { for (int i = 0; i < 10; i++) work(); }, Is.Not.AllocatingGCMemory(), part.GetType().Name);
            }
        }

        [UnityTest] public IEnumerator FarGroupsSleepAndNeverAppearInView()
        {
            NeedEnemy();
            Squad[] sleepers = groups.Where(g => g.name != "Gate guard" && g.name != "Yard west").ToArray();
            Assert.AreEqual(5, sleepers.Length);
            foreach (Squad group in groups) group.enabled = true;
            yield return Frames(3);
            Assert.AreEqual(0, sleepers.Sum(g => g.Members.Count(m => m.gameObject.activeSelf)), "awake at the start of the mission");
            Squad east = sleepers.First(g => g.name == "Yard east");
            foreach (Squad group in groups) if (group != east) group.enabled = false;
            yield return Place(new Vector3(-30f, 0.05f, 38.5f), 270f); // he looks away
            yield return Seconds(2.5f);
            Assert.IsTrue(east.IsAwake);
            foreach (EnemyBrain member in east.Members) Assert.Greater(Vector3.Distance(member.transform.position, motor.transform.position), 18f);
        }

        [UnityTest] public IEnumerator EveryGroupCanWakeAndHasCover()
        {
            NeedEnemy();
            foreach (Squad group in groups)
            {
                foreach (Squad other in groups) other.enabled = other == group;
                yield return null;
                group.WakeAll();
                yield return Frames(3);
                foreach (EnemyBrain member in group.Members)
                {
                    Assert.IsTrue(member.GetComponent<UnityEngine.AI.NavMeshAgent>().isOnNavMesh, $"{group.name}: {member.transform.position}");
                    int near = Enumerable.Range(0, group.Cover.Count).Count(i => Mathf.Abs(group.Cover[i].hide.y - member.transform.position.y) < 2f && Vector3.Distance(group.Cover[i].hide, member.transform.position) < 16f);
                    Assert.Greater(near, 1, $"{group.name}: no cover near {member.transform.position}");
                }
            }
        }

        [UnityTest, Timeout(240000)] public IEnumerator AllGroupsTogetherKeepToTwoShooters()
        {
            NeedEnemy();
            foreach (Squad group in groups) group.enabled = group.name.StartsWith("Yard") || group.name == "Gate guard";
            yield return Place(new Vector3(-1f, 0.05f, 56f), 0f);
            foreach (Squad group in groups) if (group.enabled) group.WakeAll();
            Noise.Make(motor.transform.position, 60f);
            EnemyBrain[] yard = groups.Where(g => g.enabled).SelectMany(g => g.Members).ToArray();
            Assert.AreEqual(13, yard.Length);
            int most = 0, coming = 0, sides = 0;
            for (float clock = 0f; clock < 15f && health.Alive; clock += Time.deltaTime)
            {
                yield return null;
                most = Mathf.Max(most, yard.Count(e => e.Current == EnemyBrain.State.Shoot));
                coming = Mathf.Max(coming, yard.Count(e => e.Alarmed));
                sides = Mathf.Max(sides, yard.Where(e => e.Alarmed && Vector3.Distance(e.transform.position, motor.transform.position) < 40f).Select(e => Squad.SideOf(e.transform.position - motor.transform.position)).Distinct().Count());
            }
            Debug.Log($"[Fight] thirteen enemies: {coming} joined from {sides} of {Squad.Sides} sides, {most} shooting at once, {health.Health:0} health left");
            Assert.Greater(coming, 8);
            Assert.GreaterOrEqual(sides, 4, "they all come from the same direction");
            Assert.That(most, Is.InRange(1, 2));
        }

        [UnityTest] public IEnumerator FallenEnemiesGiveRoundsOnce()
        {
            EnemyBrain enemy = NeedEnemy();
            squad.enabled = true;
            yield return null;
            enemy.GetComponent<EnemyHealth>().TakeHit(new Hit(500f, Vector3.zero, Vector3.forward, false));
            int spare = rifle.Ammo.Spare;
            yield return Place(enemy.transform.position + Vector3.right * 0.8f, 0f);
            yield return Frames(40);
            Assert.AreEqual(spare + 15, rifle.Ammo.Spare);
        }

        [UnityTest] public IEnumerator MusicFollowsTheFightAndStaysInStep()
        {
            var music = Object.FindFirstObjectByType<Game.Sound.MusicPlayer>();
            yield return Seconds(3f);
            Assert.AreEqual(Game.Sound.MusicPlayer.Mood.Calm, music.Current);
            Assert.Greater(music.Loudness(0), 0.2f);
            Assert.AreEqual(0f, music.Loudness(2));
            FightState.Active = true;
            yield return Seconds(2f);
            Assert.AreEqual(Game.Sound.MusicPlayer.Mood.Combat, music.Current);
            Assert.Greater(music.Loudness(2), 0.3f);
            Assert.IsTrue(music.InStep, "the layers run apart");
            FightState.Active = false;
            yield return Seconds(6f);
            Assert.AreEqual(Game.Sound.MusicPlayer.Mood.Tension, music.Current);
            Press("Pause");
            foreach (int level in new[] { 0, 1, 2 }) { Press("Music"); Assert.AreEqual(level, Game.Sound.MusicChoice.Level); }
            Press("Continue");
        }

        [UnityTest] public IEnumerator GraphicsButtonChangesTheLevelInBothDirections()
        {
            int before = QualitySettings.GetQualityLevel();
            Press("Pause");
            foreach (int level in new[] { 0, 1, 2 })
            {
                phone.Turn(level % 2 == 0 ? Sideways : Upright, Dpi);
                yield return null;
                Press("Graphics");
                Assert.AreEqual(level, QualitySettings.GetQualityLevel());
                Assert.IsTrue(Shader.IsKeywordEnabled("SR_SIMPLE") == (level == 0));
            }
            Press("Graphics"); // automatic again
            Assert.AreEqual(before, QualitySettings.GetQualityLevel());
        }

        EnemyBrain NeedEnemy()
        {
            if (enemies.Length == 0) Assert.Ignore("The Mixamo files are not on this computer (they stay out of Git).");
            return enemies[0];
        }

        IEnumerator StandBefore(Transform other, float distance)
        {
            Vector3 at = other.position + other.forward * distance;
            yield return Place(new Vector3(at.x, 0.05f, at.z), 0f);
            LookAt(other.position + Vector3.up * 1.2f);
            yield return Frames(2);
        }

        IEnumerator Place(Vector3 at, float turn)
        {
            var body = motor.GetComponent<CharacterController>();
            body.enabled = false;
            motor.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, turn, 0f));
            body.enabled = true;
            yield return Frames(10);
        }

        void LookAt(Vector3 point, float aside = 0f)
        {
            Vector3 to = point - eye.position;
            motor.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(to, Vector3.up)) * Quaternion.Euler(0f, aside, 0f);
            var view = eye.GetComponent<PlayerView>();
            typeof(PlayerView).GetField("pitch", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(view, -Mathf.Atan2(to.y, Vector3.ProjectOnPlane(to, Vector3.up).magnitude) * Mathf.Rad2Deg);
        }

        static Vector2 Middle(string name)
        {
            var rect = (RectTransform)GameObject.Find(name).transform;
            Canvas canvas = rect.GetComponentInParent<Canvas>().rootCanvas;
            return (Vector2)canvas.transform.InverseTransformPoint(rect.TransformPoint(rect.rect.center)) * canvas.scaleFactor + (Vector2)ScreenInfo.Size * 0.5f;
        }

        IEnumerator Tap(string name, int id)
        {
            Vector2 at = Middle(name);
            phone.Touch(id, TouchPhase.Began, at);
            yield return null;
            phone.Touch(id, TouchPhase.Ended, at);
            yield return Frames(2);
        }

        static void Press(string name) => GameObject.Find(name).GetComponent<UnityEngine.UI.Button>().onClick.Invoke();

        static IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++) yield return null;
        }

        static IEnumerator Seconds(float time)
        {
            for (float t = 0f; t < time; t += Time.deltaTime) yield return null;
        }
    }
}
