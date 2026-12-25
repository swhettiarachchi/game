using Game.Art;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public sealed class GraphicsTests
    {
        const float Wanted = 1f / 30f;

        static void Run(ResolutionKeeper keeper, float frame, float seconds)
        {
            for (float t = 0f; t < seconds; t += frame) keeper.Tick(frame, Wanted);
        }

        [Test] public void SharpnessFallsWhenFramesAreLateAndStopsAtTheLowest()
        {
            var keeper = new ResolutionKeeper(0.5f, 0.8f);
            Run(keeper, 0.05f, 30f);
            Assert.AreEqual(0.5f, keeper.Scale, 0.001f);
            Assert.Greater(keeper.Struggling, 8f);
        }

        [Test] public void SharpnessComesBackSlowly()
        {
            var keeper = new ResolutionKeeper(0.5f, 0.8f);
            Run(keeper, 0.05f, 3.5f);
            float low = keeper.Scale;
            Assert.Less(low, 0.8f);
            Run(keeper, Wanted, 4f);
            Assert.AreEqual(low, keeper.Scale, 0.001f);
            Run(keeper, Wanted, 60f);
            Assert.AreEqual(0.8f, keeper.Scale, 0.001f);
        }

        [Test] public void OneLongFrameChangesNothing()
        {
            var keeper = new ResolutionKeeper(0.5f, 0.8f);
            keeper.Tick(4f, Wanted);
            Run(keeper, Wanted, 3f);
            Assert.AreEqual(0.8f, keeper.Scale);
        }

        [TestCase(3700, "PowerVR Rogue GE8320", 0)]
        [TestCase(5800, "Mali-G57 MC2", 1)]
        [TestCase(3700, "Mali-G57 MC2", 0)]
        [TestCase(11500, "Adreno (TM) 740", 2)]
        public void FirstGuessFitsThePhone(int memory, string chip, int level) => Assert.AreEqual(level, GraphicsLevel.Guess(memory, chip));

        [Test] public void PictureIsNeverTooSmallOrTooLarge()
        {
            foreach (int level in new[] { 0, 1, 2 })
                foreach (var screen in new[] { new Vector2Int(720, 1600), new Vector2Int(2400, 1080), new Vector2Int(1440, 3200) })
                    Assert.That(GraphicsLevel.HighestScale(level, screen) * Mathf.Min(screen.x, screen.y), Is.InRange(500f, 1440f));
        }
    }
}
