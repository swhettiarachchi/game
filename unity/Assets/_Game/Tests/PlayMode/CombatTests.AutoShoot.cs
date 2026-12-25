using System.Collections;
using System.Linq;
using System.Reflection;
using Game.AI;
using Game.Player;
using Game.UI;
using Game.Weapons;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Auto = Game.Weapons.ShootingChoice.Auto;
using Reload = Game.Weapons.ShootingChoice.Reload;

namespace Game.Tests
{
    /// <summary>Auto shoot and auto reload in the real scene. The guards stand still, so only the player's gun is tested.</summary>
    public sealed partial class CombatTests
    {
        int fired;

        [UnityTest] public IEnumerator AutoShootFollowsTheSettingInBothDirections()
        {
            Hands hands = ReadyToShoot();
            var target = NeedEnemy().GetComponent<EnemyHealth>();
            foreach (Vector2Int size in new[] { Upright, Sideways })
            {
                phone.Turn(size, Dpi);
                foreach (bool aimed in new[] { false, true })
                {
                    if (rifle.Aiming != aimed) yield return PressAim(hands);
                    foreach (Auto choice in new[] { Auto.Off, Auto.WhenAiming, Auto.Always })
                    {
                        ShootingChoice.Shoot = choice;
                        yield return AimAt(target, 9f);
                        yield return Count(0.4f);
                        bool expected = choice == Auto.Always || choice == Auto.WhenAiming && aimed;
                        Assert.AreEqual(expected, fired > 0, $"{size}, {choice}, aimed {aimed}: {fired} shots");
                    }
                }
                yield return PressAim(hands);
            }
        }

        [UnityTest] public IEnumerator AutoShootKeepsQuietWhileHidden()
        {
            ReadyToShoot();
            FightState.Alert = false;
            ShootingChoice.Shoot = Auto.Always;
            var target = NeedEnemy().GetComponent<EnemyHealth>();
            yield return AimAt(target, 9f);
            yield return Count(1f);
            Assert.AreEqual(0, fired, "it gave the player away");
            ShootingChoice.WhileHidden = true;
            yield return AimAt(target, 9f);
            yield return Count(0.4f);
            Assert.Greater(fired, 0);
        }

        [UnityTest] public IEnumerator AutoShootNeedsAClearWay()
        {
            ReadyToShoot();
            ShootingChoice.Shoot = Auto.Always;
            var target = NeedEnemy().GetComponent<EnemyHealth>();
            yield return AimAt(target, 9f);
            Vector3 way = target.AimPoint - eye.position;
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(way, Vector3.up));

            Block(3f, 3f);
            yield return Count(0.5f);
            Assert.AreEqual(0, fired, "through a wall");
            Block(1.6f, 0.02f);
            yield return Count(0.5f);
            Assert.AreEqual(0, fired, "through a thin board: bullets do not pass it, so auto shoot must not try");
            Block(0.8f, 0.4f);
            yield return Count(0.4f);
            Assert.Greater(fired, 0, "over half cover, at the part that can be seen");
            Object.Destroy(wall);

            void Block(float height, float thick)
            {
                Vector3 middle = eye.position + way * 0.7f;
                wall.transform.localScale = new Vector3(4f, height, thick);
                wall.transform.position = new Vector3(middle.x, target.transform.position.y + height * 0.5f, middle.z);
                Physics.SyncTransforms();
            }
        }

        [UnityTest] public IEnumerator AutoShootSparesFriendsBodiesAndPrisoners()
        {
            ReadyToShoot();
            ShootingChoice.Shoot = Auto.Always;
            var target = NeedEnemy().GetComponent<EnemyHealth>();
            Animator friend = Object.FindObjectsByType<Animator>(FindObjectsSortMode.None).First(a => a.isHuman && a.GetComponentInParent<EnemyHealth>() == null);
            yield return StandBefore(friend.transform, 5f);
            LookAt(friend.GetBoneTransform(HumanBodyBones.Chest).position);
            yield return Count(0.5f);
            Assert.AreEqual(0, fired, $"at a friend, {friend.name}");

            target.Hostile = false;
            yield return AimAt(target, 9f);
            yield return Count(0.5f);
            Assert.AreEqual(0, fired, "at somebody who surrenders");
            target.Hostile = true;
            target.TakeHit(new Hit(9999f, Vector3.zero, Vector3.forward, false));
            Assert.IsFalse(target.Alive);
            yield return Count(0.5f);
            Assert.AreEqual(0, fired, "at a body");
        }

        [UnityTest] public IEnumerator AutoShootStopsWhenTheCrosshairLeavesAndTheButtonStillWorks()
        {
            Hands hands = ReadyToShoot();
            ShootingChoice.Shoot = Auto.Always;
            var target = NeedEnemy().GetComponent<EnemyHealth>();
            var auto = Object.FindFirstObjectByType<AutoShoot>();
            yield return AimAt(target, 9f);
            LookAt(target.AimPoint, 25f);
            yield return Frames(5);
            Assert.AreEqual(0f, auto.Ready);
            LookAt(target.AimPoint);
            yield return Frames(5);
            Assert.That(auto.Ready, UnityEngine.TestTools.Constraints.Is.InRange(0.01f, 0.99f), "the crosshair shows it before the first shot");
            yield return Count(0.3f);
            Assert.Greater(fired, 0);
            LookAt(target.AimPoint, 25f);
            yield return Frames(2);
            yield return Count(0.4f);
            Assert.AreEqual(0, fired, "it went on after the target was lost");
            hands.Fire = true;
            yield return Count(0.3f);
            hands.Fire = false;
            Assert.Greater(fired, 1, "the fire button did nothing");
        }

        [UnityTest] public IEnumerator AutoShootAddsNoPower()
        {
            Hands hands = ReadyToShoot();
            var target = NeedEnemy().GetComponent<EnemyHealth>();
            var shots = new int[2];
            for (int i = 0; i < 2; i++)
            {
                ShootingChoice.Shoot = i == 0 ? Auto.Off : Auto.Always;
                ShootingChoice.Delay = 0;
                yield return Seconds(0.6f);
                yield return AimAt(target, 9f);
                hands.Fire = i == 0;
                yield return Count(0.15f);
                hands.Fire = false;
                shots[i] = fired;
                Heal(target);
            }
            Assert.AreEqual(shots[0], shots[1], 1, "it fires faster than a finger");
        }

        [UnityTest] public IEnumerator AutoReloadFollowsTheSetting()
        {
            Hands hands = ReadyToShoot();
            ShootingChoice.Shoot = Auto.Off;
            yield return Place(new Vector3(-9f, 0.05f, 50f), 180f); // nobody in view
            ShootingChoice.Reloading = Reload.Off;
            hands.Fire = true;
            yield return Seconds(3.2f);
            Assert.AreEqual(0, rifle.Ammo.InGun);
            Assert.IsFalse(rifle.Reloading, "reloaded although it is off");
            hands.Fire = false;
            yield return null;
            ShootingChoice.Reloading = Reload.WhenEmpty;
            yield return Seconds(0.3f);
            Assert.IsTrue(rifle.Reloading);
            yield return Seconds(rifle.Settings.emptyReloadTime);
            Assert.AreEqual(30, rifle.Ammo.InGun);

            hands.Fire = true;
            while (rifle.Ammo.InGun > 8) yield return null;
            hands.Fire = false;
            yield return Seconds(3f);
            Assert.IsFalse(rifle.Reloading, "eight rounds are not empty");
            ShootingChoice.Reloading = Reload.WhenSafe;
            yield return Seconds(1.5f);
            Assert.IsFalse(rifle.Reloading, "too early");
            yield return Seconds(1f);
            Assert.IsTrue(rifle.Reloading);
        }

        [UnityTest] public IEnumerator AutoReloadWaitsWhileAnEnemyIsInView()
        {
            Hands hands = ReadyToShoot();
            ShootingChoice.Shoot = Auto.Off;
            ShootingChoice.Reloading = Reload.WhenSafe;
            var target = NeedEnemy().GetComponent<EnemyHealth>();
            yield return AimAt(target, 9f);
            LookAt(target.AimPoint, 12f); // beside him, still in view
            hands.Fire = true;
            while (rifle.Ammo.InGun > 5) yield return null;
            hands.Fire = false;
            LookAt(target.AimPoint, 12f);
            yield return Seconds(3f);
            Assert.IsFalse(rifle.Reloading);
        }

        [UnityTest] public IEnumerator FireStopsAReload()
        {
            Hands hands = ReadyToShoot();
            ShootingChoice.Shoot = Auto.Off;
            yield return Pull();
            hands.ReloadPressed = true;
            yield return null;
            hands.ReloadPressed = false;
            yield return Seconds(0.4f);
            Assert.IsTrue(rifle.Reloading);
            int rounds = rifle.Ammo.InGun;
            yield return Pull();
            Assert.IsFalse(rifle.Reloading);
            Assert.AreEqual(rounds - 1, rifle.Ammo.InGun, "the press must fire, and the reload must give nothing");

            IEnumerator Pull()
            {
                hands.Fire = true;
                yield return null;
                hands.Fire = false;
                yield return null;
            }
        }

        [UnityTest] public IEnumerator AutoButtonAndMenuWorkInBothDirections()
        {
            foreach (Vector2Int size in new[] { Upright, Sideways })
            {
                phone.Turn(size, Dpi);
                yield return Frames(15);
                ShootingChoice.Shoot = Auto.Always;
                Press("Auto shoot switch");
                Assert.AreEqual(Auto.Off, ShootingChoice.Shoot);
                Press("Auto shoot switch");
                Assert.AreEqual(Auto.Always, ShootingChoice.Shoot, "the button forgot the last choice");
                Press("Pause");
                Press("Shooting");
                Press("Auto shoot");
                Assert.AreEqual(Auto.Off, ShootingChoice.Shoot);
                for (int i = 0; i < 6; i++) Press("Auto shoot delay");
                Assert.AreEqual(ShootingChoice.NormalDelay, ShootingChoice.Delay);
                Press("Auto shoot while hidden");
                Assert.IsTrue(ShootingChoice.WhileHidden);
                Press("Auto shoot while hidden");
                Press("Auto reload");
                Assert.AreEqual(Reload.WhenSafe, ShootingChoice.Reloading);
                Press("Auto reload");
                Press("Auto reload");
                Press("Back");
                Press("Continue");
                Assert.AreEqual(PauseMenu.State.Playing, Object.FindFirstObjectByType<PauseMenu>().Current);
            }
        }

        Hands ReadyToShoot()
        {
            NeedEnemy();
            ShootingChoice.Reset();
            FightState.Alert = true; // every squad is switched off, so nobody changes this
            var hands = new Hands();
            rifle.UseInput(hands);
            rifle.Fired += () => fired++;
            return hands;
        }

        IEnumerator PressAim(Hands hands)
        {
            hands.AimPressed = true;
            yield return null;
            hands.AimPressed = false;
            yield return Seconds(0.4f);
        }

        /// <summary>A healthy target in the crosshair. The camera follows in LateUpdate, so the first frame does not count.</summary>
        IEnumerator AimAt(EnemyHealth target, float distance)
        {
            rifle.Ammo.Collect(30);
            rifle.Ammo.Reload(); // a full magazine, so it never runs empty in the middle
            Heal(target);
            yield return StandBefore(target.transform, distance);
            yield return Seconds(0.3f);
            Heal(target);
            LookAt(target.AimPoint);
            yield return Frames(3);
        }

        static void Heal(EnemyHealth target) => typeof(EnemyHealth).GetField("health", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(target, 5000f);

        IEnumerator Count(float seconds)
        {
            fired = 0;
            yield return Seconds(seconds);
        }
    }
}
