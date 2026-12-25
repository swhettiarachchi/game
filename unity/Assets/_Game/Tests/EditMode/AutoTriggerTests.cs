using Game.Weapons;
using NUnit.Framework;
using UnityEngine;
using Auto = Game.Weapons.ShootingChoice.Auto;

namespace Game.Tests
{
    /// <summary>The rules of auto shoot for every way a weapon can fire.</summary>
    public sealed class AutoTriggerTests
    {
        const float Frame = 1f / 60f;

        static WeaponSettings Gun(FireStyle style)
        {
            var gun = ScriptableObject.CreateInstance<WeaponSettings>();
            gun.style = style;
            return gun;
        }

        [Test] public void SettingDecidesHipOrAim([Values] Auto choice, [Values(FireStyle.Automatic, FireStyle.Single, FireStyle.Shotgun)] FireStyle style, [Values] bool aimed)
        {
            bool expected = choice == Auto.Always || choice == Auto.WhenAiming && aimed;
            Assert.AreEqual(expected, AutoTrigger.Allowed(choice, style, aimed, false, true, false));
        }

        [Test] public void NeverWhileHiddenUnlessThePlayerWantsIt([Values] Auto choice, [Values] FireStyle style, [Values] bool aimed)
        {
            Assert.IsFalse(AutoTrigger.Allowed(choice, style, aimed, true, false, false));
            Assert.AreEqual(AutoTrigger.Allowed(choice, style, aimed, true, true, false), AutoTrigger.Allowed(choice, style, aimed, true, false, true));
        }

        [Test] public void SniperNeedsTheScopeAndAStillHand([Values] bool aimed, [Values] bool steady)
        {
            Assert.AreEqual(aimed && steady, AutoTrigger.Allowed(Auto.Always, FireStyle.Sniper, aimed, steady, true, false));
        }

        [TestCase(0f)] [TestCase(0.12f)] [TestCase(0.25f)] [TestCase(0.4f)]
        public void WaitsTheChosenTimeAndStopsAtOnce(float delay)
        {
            WeaponSettings gun = Gun(FireStyle.Automatic);
            var trigger = new AutoTrigger();
            float waited = 0f;
            trigger.Step(Frame, gun, delay, true, 10f);
            while (!trigger.Pull && waited < 1f) { trigger.Step(Frame, gun, delay, true, 10f); waited += Frame; }
            Assert.AreEqual(delay, waited, Frame * 1.1f);
            trigger.Step(Frame, gun, delay, false, 10f);
            Assert.IsFalse(trigger.Pull);
            Assert.AreEqual(0f, trigger.Ready);
        }

        [Test] public void AutomaticGunIsContinuousNearAndFiresBurstsFar()
        {
            WeaponSettings gun = Gun(FireStyle.Automatic);
            Assert.AreEqual(0f, RestedShare(gun, 8f), 0.001f);
            Assert.Greater(RestedShare(gun, 40f), 0.3f);
        }

        [Test] public void SingleShotGunsRestAfterEachShot([Values(FireStyle.Single, FireStyle.Shotgun, FireStyle.Sniper)] FireStyle style)
        {
            Assert.AreEqual(1, Gun(style).AutoBurst(5f));
            Assert.AreEqual(1, Gun(style).AutoBurst(50f));
        }

        [Test] public void NothingBeyondTheUsefulRange()
        {
            WeaponSettings gun = Gun(FireStyle.Shotgun);
            gun.autoRange = 12f;
            var trigger = new AutoTrigger();
            for (int i = 0; i < 60; i++) trigger.Step(Frame, gun, 0f, true, 13f);
            Assert.IsFalse(trigger.Pull);
            trigger.Step(Frame, gun, 0f, true, 11f);
            Assert.IsTrue(trigger.Pull);
        }

        /// <summary>Share of three seconds in which the trigger rests, with a shot about every fifth frame.</summary>
        static float RestedShare(WeaponSettings gun, float distance)
        {
            var trigger = new AutoTrigger();
            int rested = 0, since = 9;
            for (int i = 0; i < 180; i++)
            {
                trigger.Step(Frame, gun, 0f, true, distance);
                since++;
                if (!trigger.Pull) rested++;
                else if (since >= 5) { since = 0; trigger.Shot(gun, distance); }
            }
            return rested / 180f;
        }
    }
}
