using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public sealed class ViewMathTests
    {
        [TestCase(1080, 2400)] [TestCase(1080, 1920)] [TestCase(1200, 2000)]
        public void PortraitKeepsTheVerticalAngle(int width, int height) =>
            Assert.AreEqual(78f, ViewMath.VerticalFieldOfView(new Vector2Int(width, height), 78f, 85f), 0.001f);

        [TestCase(2400, 1080)] [TestCase(1920, 1080)] [TestCase(2000, 1200)]
        public void LandscapeKeepsTheHorizontalAngle(int width, int height)
        {
            float vertical = ViewMath.VerticalFieldOfView(new Vector2Int(width, height), 78f, 85f);
            Assert.AreEqual(85f, Camera.VerticalToHorizontalFieldOfView(vertical, (float)width / height), 0.01f);
        }

        [TestCase(1080, 2400, 400f)] [TestCase(2400, 1080, 400f)] [TestCase(1200, 2000, 240f)] [TestCase(720, 1600, 320f)]
        public void OneUnitIsNeverSmallerThanOneDp(int width, int height, float dpi) =>
            Assert.GreaterOrEqual(ViewMath.InterfaceScale(new Vector2Int(width, height), dpi), dpi / 160f);
    }
}
