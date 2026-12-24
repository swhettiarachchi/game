using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public sealed class StickMathTests
    {
        [Test] public void InsideDeadZoneDoesNotMove() =>
            Assert.AreEqual(Vector2.zero, StickMath.Evaluate(new Vector2(5f, 0f), 100f, 0.12f));

        [Test] public void FullPushGivesLengthOne() =>
            Assert.AreEqual(1f, StickMath.Evaluate(new Vector2(0f, 300f), 100f, 0.12f).magnitude, 0.001f);

        [Test] public void OriginFollowsThumbPastTheEdge()
        {
            Vector2 origin = StickMath.FollowOrigin(Vector2.zero, new Vector2(150f, 0f), 100f);
            Assert.AreEqual(50f, origin.x, 0.001f);
        }

        [Test] public void SprintNeedsFullForwardPush()
        {
            Assert.IsTrue(StickMath.IsSprint(new Vector2(0.2f, 0.98f)));
            Assert.IsFalse(StickMath.IsSprint(new Vector2(0f, 0.8f)));
            Assert.IsFalse(StickMath.IsSprint(new Vector2(1f, 0f)));
            Assert.IsFalse(StickMath.IsSprint(new Vector2(0f, -1f)));
        }
    }
}
