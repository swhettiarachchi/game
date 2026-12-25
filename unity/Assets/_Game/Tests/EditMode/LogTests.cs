using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Home;
using NUnit.Framework;

namespace Game.Tests
{
    /// <summary>The diary keeps, changes and really removes what the player writes, and the answers follow the safety rules.</summary>
    public sealed class LogTests
    {
        static readonly DateTime Noon = new DateTime(2026, 3, 4, 12, 0, 0);
        string folder;
        PlayerLog log;

        [SetUp] public void Open() { folder = Path.Combine(Path.GetTempPath(), "silent-radar-log-" + Guid.NewGuid().ToString("N")); log = new PlayerLog(folder); }
        [TearDown] public void Remove() => Directory.Delete(folder, true);

        string Photo() { string name = Guid.NewGuid().ToString("N") + ".jpg"; File.WriteAllText(log.PathOf(name), "x"); File.WriteAllText(log.PathOf(PlayerLog.Small(name)), "x"); return name; }

        [Test] public void UpdatesSurviveANewStart()
        {
            log.Add(UpdateType.Food, Feeling.Good, "  Soup with \"beans\" \u263A ", new[] { Photo() }, Noon);
            LogUpdate read = new PlayerLog(folder).List().Single();
            Assert.AreEqual("Soup with \"beans\" \u263A", read.words);
            Assert.AreEqual(Noon, read.When);
            Assert.AreEqual(1, read.photos.Count);
        }

        [Test] public void NewestIsFirstAndTheFilterWorks()
        {
            log.Add(UpdateType.Food, Feeling.Good, "one", null, Noon);
            log.Add(UpdateType.Win, Feeling.Good, "two", null, Noon.AddHours(1));
            Assert.AreEqual("two", log.List()[0].words);
            Assert.AreEqual("one", log.List(UpdateType.Food).Single().words);
        }

        [Test] public void EditRemovesPhotosThatWereTakenOut()
        {
            string keep = Photo(), drop = Photo();
            string id = log.Add(UpdateType.Food, Feeling.Good, "", new[] { keep, drop }, Noon).id;
            log.Edit(id, UpdateType.Win, Feeling.Great, "better", new[] { keep });
            Assert.IsTrue(File.Exists(log.PathOf(keep)));
            Assert.IsFalse(File.Exists(log.PathOf(drop)) || File.Exists(log.PathOf(PlayerLog.Small(drop))));
        }

        [Test] public void DeletedWordsAreInNoFile()
        {
            string id = log.Add(UpdateType.HardDay, Feeling.Low, "private words", new[] { Photo() }, Noon).id;
            log.Add(UpdateType.Food, Feeling.Good, "lunch", null, Noon);
            log.Delete(id);
            foreach (string file in Directory.GetFiles(folder)) StringAssert.DoesNotContain("private words", File.ReadAllText(file));
            Assert.IsEmpty(Directory.GetFiles(log.Photos));
            log.DeleteAll();
            foreach (string file in Directory.GetFiles(folder)) StringAssert.DoesNotContain("lunch", File.ReadAllText(file));
            Assert.AreEqual(0, new PlayerLog(folder).Count);
        }

        [Test] public void ABrokenFileFallsBackToTheOlderCopy()
        {
            log.Add(UpdateType.Food, Feeling.Good, "first", null, Noon);
            log.Add(UpdateType.Food, Feeling.Good, "second", null, Noon);
            File.WriteAllText(Path.Combine(folder, "log.json"), "{ half a fi");
            UnityEngine.TestTools.LogAssert.Expect(UnityEngine.LogType.Warning, new System.Text.RegularExpressions.Regex("could not be read"));
            Assert.AreEqual("first", new PlayerLog(folder).List().Single().words);
        }

        [Test] public void EveryTypeHasFortyAnswersAndNoneRepeatsInFourteenDays()
        {
            foreach (UpdateType type in Enum.GetValues(typeof(UpdateType)))
                foreach (Feeling feeling in Enum.GetValues(typeof(Feeling)))
                    Assert.GreaterOrEqual(LogReplies.Choices(type, feeling), 40, $"{type} {feeling}");
            var random = new Random(4);
            var seen = new HashSet<string>();
            for (int i = 0; i < 48; i++) Assert.IsTrue(seen.Add(LogReplies.To(UpdateType.Food, Feeling.Good, "", log, Noon.AddHours(i * 6), random.Next).Words), $"repeated at {i}");
            string last = null;
            for (int i = 0; i < 80; i++) { string words = LogReplies.To(UpdateType.Food, Feeling.Good, "", log, Noon.AddDays(13), random.Next).Words; Assert.AreNotEqual(last, words); last = words; }
        }

        [Test] public void AHardDayGetsNoTask()
        {
            foreach (var (type, feeling) in new[] { (UpdateType.HardDay, Feeling.Good), (UpdateType.Training, Feeling.Low) })
            {
                LogReplies.Answer answer = LogReplies.To(type, feeling, "", log, Noon, _ => 0);
                Assert.IsTrue(answer.Rest);
                Assert.AreEqual(-1, answer.Step);
            }
        }

        [TestCase("I want to die", true)] [TestCase("i\u2019m scared, I might HURT MYSELF", true)] [TestCase("I stopped eating", true)] [TestCase("Dinner was to die for", false)] [TestCase("Killed the last exam", false)]
        public void SignsOfDangerChangeTheAnswer(string words, bool help)
        {
            Assert.AreEqual(help, LogReplies.NeedsHelp(words));
            LogReplies.Answer answer = LogReplies.To(UpdateType.Win, Feeling.Great, words, log, Noon, _ => 0);
            Assert.AreEqual(help, answer.Next.Contains("emergency number"));
            if (help) Assert.AreEqual(-1, answer.Step);
        }

        [Test] public void OneStepAtATimeAndRestAtNight()
        {
            var morning = new DateTime(2026, 3, 4, 7, 0, 0);
            Assert.AreEqual(0, DayPlan.Now(morning, i => log.IsDone(i, morning)).step);
            log.Finish(0, morning);
            Assert.AreEqual(1, DayPlan.Now(morning, i => log.IsDone(i, morning)).step);
            Assert.AreEqual(0, DayPlan.Now(morning.AddDays(1), i => log.IsDone(i, morning.AddDays(1))).step, "a new day starts fresh");
            Assert.AreEqual(-1, DayPlan.Now(morning.AddHours(16), _ => false).step);
        }

        [Test] public void NothingSpeaksOfCaloriesOrWeight()
        {
            var words = new List<string>(DayPlan.Steps.Select(s => s.words));
            foreach (UpdateType type in Enum.GetValues(typeof(UpdateType)))
                foreach (Feeling feeling in Enum.GetValues(typeof(Feeling)))
                    for (int i = 0; i < 48; i++) words.Add(LogReplies.To(type, feeling, "", log, Noon, n => i % n).Words);
            foreach (string line in words)
                foreach (string never in new[] { "calorie", "weight", "fasting", "skinny", "cheat", "burn" }) StringAssert.DoesNotContain(never, line.ToLowerInvariant());
        }
    }
}
