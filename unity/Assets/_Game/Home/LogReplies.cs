using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Home
{
    /// <summary>
    /// What a teammate answers to an update. Two written halves, chosen by type and feeling, give at least 40 answers for each type.
    /// An answer is not used again within 14 days. The game never claims to see what is in a photo.
    /// </summary>
    public static class LogReplies
    {
        public struct Answer { public string Speaker, Words, Next; public bool Rest; public int Step; }

        static readonly Dictionary<UpdateType, string[]> First = new Dictionary<UpdateType, string[]>
        {
            [UpdateType.Morning] = new[] { "Good morning. You showed up, and that counts.", "First light, and you are already on your feet.", "A steady start. I like that.", "Morning logged. The base feels more awake now.", "You began the day on purpose.", "Good to hear from you this early.", "One quiet win before the day gets loud.", "That is how a good day begins: small and real." },
            [UpdateType.Food] = new[] { "Thank you for looking after yourself.", "A meal is care, not a chore. Well done.", "Good. A fed team is a steady team.", "You made time to eat. That matters.", "Noted. The kitchen approves.", "Eating well starts with stopping for a moment. You did.", "Meals are better when we notice them.", "Good to know you have eaten something." },
            [UpdateType.Training] = new[] { "You moved today. That is the whole job.", "Good work. Your body will thank you later.", "Training logged. Steady beats hard.", "You made the time. Most of it is just that.", "Nice. Small sessions add up.", "That took some will. I noticed.", "Good session. No need to do more today.", "You kept a promise to yourself." },
            [UpdateType.Study] = new[] { "Good focus. That kind of work is quiet and hard.", "One more piece done. Well played.", "You stayed with it. That is a skill too.", "Work logged. The board looks better already.", "Good. Progress you can point at.", "That took patience. Nicely done.", "You did the thinking part. Few people enjoy that.", "Solid work. Let it rest now." },
            [UpdateType.Kindness] = new[] { "That will stay with someone longer than you think.", "Thank you for doing that.", "You made someone's day lighter.", "That is the sort of thing this team is built on.", "Kindness done without noise. The best kind.", "I am glad you were there for them.", "Small act, long echo.", "You noticed somebody. That is rare." },
            [UpdateType.Win] = new[] { "Yes! That one is yours.", "Great news. The hangar heard me cheer.", "You earned that.", "I knew you had it in you.", "A real win. Enjoy it for a minute.", "That goes on the wall, no question.", "Well flown. Truly.", "Good things happen when you keep going." },
            [UpdateType.HardDay] = Listen()
        };

        static string[] Listen() => new[] { "Thank you for telling me. That sounds heavy.", "I am sorry today was like this.", "I hear you. You do not have to fix it tonight.", "Some days are just hard. You are not failing.", "That is a lot to carry. I am glad you said it.", "You do not need to be strong in here.", "Thank you for trusting us with that.", "I am listening. Take your time." };

        static readonly Dictionary<Feeling, string[]> Second = new Dictionary<Feeling, string[]>
        {
            [Feeling.Great] = new[] { "Keep some of that energy for tomorrow.", "Remember this feeling. It is yours.", "It is good to hear you sound like this.", "Share a little of it with someone.", "Days like this are worth writing down.", "Enjoy it. You do not owe anyone more." },
            [Feeling.Good] = new[] { "Good is plenty.", "A calm, good day is worth a lot.", "Let us keep it simple from here.", "That is a nice place to be.", "Steady suits you.", "Hold on to what made it work." },
            [Feeling.Okay] = new[] { "Okay is a fine place to stand.", "Not every day needs to shine.", "Ordinary days build everything else.", "That is honest. Thank you.", "Okay still counts.", "We go on from here, one step at a time." },
            [Feeling.Tired] = new[] { "You sound tired, so go gently now.", "Tired is a signal, not a weakness.", "Rest counts as progress here.", "Do less for the next hour. That is an order I give kindly.", "Nothing here is urgent. Slow down.", "Let the next thing be an easy one." },
            [Feeling.Low] = Gentle()
        };

        static string[] Gentle() => new[] { "Nothing is asked of you right now.", "Rest if you can. The rest can wait.", "If there is someone you trust, let them know how today was.", "Sit with a warm drink for a minute. That is enough.", "Be as kind to yourself as you would be to a friend.", "You can come back tomorrow, or not. Both are fine." };

        static readonly string[] Danger = { "kill myself", "killing myself", "end my life", "want to die", "wanna die", "hurt myself", "hurting myself", "harm myself", "self harm", "self-harm", "suicide", "suicidal", "cut myself", "cutting myself", "no reason to live", "better off without me", "make myself sick", "make myself throw up", "starve myself", "starving myself", "stopped eating", "afraid to eat" };

        public static bool NeedsHelp(string words)
        {
            string plain = (words ?? "").ToLowerInvariant().Replace('\u2019', '\'');
            return Danger.Any(plain.Contains);
        }

        public static int Choices(UpdateType type, Feeling feeling) => First[type].Length * Ends(type, feeling).Length;
        static bool Heavy(UpdateType type, Feeling feeling) => type == UpdateType.HardDay || feeling == Feeling.Low;
        static string[] Ends(UpdateType type, Feeling feeling) => Second[Heavy(type, feeling) ? Feeling.Low : feeling];

        public static Answer To(UpdateType type, Feeling feeling, string words, PlayerLog log, DateTime now, Func<int, int> roll)
        {
            if (NeedsHelp(words))
                return new Answer
                {
                    Speaker = "CAPTAIN CLAIRE BENNETT", Rest = true, Step = -1,
                    Words = "I am really glad you wrote that down. This matters more than any mission, and you should not carry it alone.",
                    Next = "Please talk to someone you trust now, or call a helpline or doctor near you. If you are in danger, call your local emergency number."
                };

            bool heavy = Heavy(type, feeling);
            string[] starts = heavy ? First[UpdateType.HardDay] : First[type], ends = Ends(type, feeling);
            string group = heavy ? "Heavy" : type.ToString(), tail = heavy ? "Low" : feeling.ToString(), last = log.LastSaid;
            var free = new List<(int a, int b)>();
            for (int a = 0; a < starts.Length; a++) for (int b = 0; b < ends.Length; b++) if (!log.WasSaid($"{group}/{a}/{tail}/{b}", now)) free.Add((a, b));
            // More than 48 updates of one kind in 14 days: start over, but never the same answer twice in a row
            if (free.Count == 0) for (int a = 0; a < starts.Length; a++) for (int b = 0; b < ends.Length; b++) if ($"{group}/{a}/{tail}/{b}" != last) free.Add((a, b));
            var fresh = free.Where(f => !last.StartsWith($"{group}/{f.a}/")).ToList();
            var (x, y) = fresh.Count > 0 ? fresh[roll(fresh.Count)] : free[roll(free.Count)];
            log.Say($"{group}/{x}/{tail}/{y}", now);

            var next = heavy ? (step: -1, words: "No task now. Rest, take a calm minute, or talk to someone you trust.") : DayPlan.Now(now, i => log.IsDone(i, now));
            return new Answer { Speaker = type == UpdateType.Win ? "LIEUTENANT NOOR HALDEN" : "CAPTAIN CLAIRE BENNETT", Words = starts[x] + " " + ends[y], Next = next.words, Step = next.step, Rest = heavy };
        }
    }
}
