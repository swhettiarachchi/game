using Game.AI;
using Game.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public sealed class WeaponTests
    {
        [Test] public void ReloadWithARoundInTheChamberGivesOneMore()
        {
            var ammo = new Ammo(30, 60);
            Assert.IsTrue(ammo.TryFire());
            ammo.Reload();
            Assert.AreEqual(31, ammo.InGun);
            Assert.AreEqual(58, ammo.Spare);
            Assert.IsFalse(ammo.CanReload);
        }

        [Test] public void EmptyReloadFillsOnlyTheMagazine()
        {
            var ammo = new Ammo(30, 60);
            for (int i = 0; i < 30; i++) Assert.IsTrue(ammo.TryFire());
            Assert.IsFalse(ammo.TryFire());
            ammo.Reload();
            Assert.AreEqual(30, ammo.InGun);
            Assert.AreEqual(30, ammo.Spare);
        }

        [Test] public void ReloadNeverInventsRounds()
        {
            var ammo = new Ammo(30, 7);
            for (int i = 0; i < 30; i++) ammo.TryFire();
            ammo.Reload();
            Assert.AreEqual(7, ammo.InGun);
            Assert.AreEqual(0, ammo.Spare);
            Assert.IsFalse(ammo.CanReload);
        }

        [Test] public void LongBurstsHaveRecoilForEveryShot()
        {
            var settings = ScriptableObject.CreateInstance<WeaponSettings>();
            for (int i = 0; i < 100; i++) Assert.Greater(settings.Recoil(i).y, 0f);
            Assert.AreEqual(settings.damage, settings.DamageAt(5f), 0.001f);
            Assert.AreEqual(settings.damage * settings.farDamage, settings.DamageAt(500f), 0.001f);
        }

        [Test] public void FirstEnemyBulletNeverHitsAndMovingHelps()
        {
            var s = ScriptableObject.CreateInstance<EnemySettings>();
            Assert.AreEqual(0f, EnemyAim.HitChance(s, 0, 3f, 0f, false, 100f));
            float still = EnemyAim.HitChance(s, 2, 20f, 0f, false, 3f);
            Assert.Greater(still, EnemyAim.HitChance(s, 2, 20f, 6f, false, 3f));
            Assert.Greater(still, EnemyAim.HitChance(s, 2, 40f, 0f, false, 3f));
            Assert.Greater(still, EnemyAim.HitChance(s, 2, 20f, 0f, false, 0f));
            Assert.LessOrEqual(EnemyAim.HitChance(s, 9, 1f, 0f, false, 100f), 0.6f);
        }

        [Test] public void AMissPassesOutsideTheBody([Values(0f, 0.5f, 1f)] float random, [Values(0f, 1f)] float side)
        {
            Vector3 from = new Vector3(0f, 1.5f, 0f), target = new Vector3(3f, 1.2f, 20f);
            Vector3 line = (EnemyAim.MissPoint(from, target, random, side) - from).normalized;
            Vector3 axis = Vector3.ProjectOnPlane(target - from, Vector3.up), flat = Vector3.ProjectOnPlane(line, Vector3.up).normalized;
            Assert.Greater(Vector3.Cross(flat, axis).magnitude, 0.5f);
        }
    }
}
