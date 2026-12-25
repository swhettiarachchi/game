using System;

namespace Game.Home
{
    /// <summary>The seven small steps of a morning. One is shown at a time.</summary>
    public static class DayPlan
    {
        public static readonly (string name, string words)[] Steps =
        {
            ("Wake up", "Sit up. Open the curtains or turn on a light."),
            ("Water", "Drink a glass of water, slowly."),
            ("Make the bed", "Make your bed. Two minutes is enough."),
            ("Move", "Move for three minutes, standing or seated, at your own pace. Stop if you feel pain, dizzy or unwell. If you have a health condition, ask a doctor first."),
            ("Calm", "Sit still for one minute and breathe slowly, in a way that feels comfortable."),
            ("Plan", "Choose the one job that matters most today. You can write it in your log."),
            ("Kindness", "Choose one small kind thing to do for someone today.")
        };

        /// <summary>One clear action. Step is -1 when there is nothing to tick off.</summary>
        public static (int step, string words) Now(DateTime now, Func<int, bool> done)
        {
            if (now.Hour >= 22 || now.Hour < 4) return (-1, "It is late. Put the phone down and rest. The base will be here tomorrow.");
            if (now.Hour < 11)
            {
                for (int i = 0; i < Steps.Length; i++) if (!done(i)) return (i, Steps[i].words);
                return (-1, "Your morning is done. Put the phone down and start your day.");
            }
            // Later in the day waking up and the bed are no longer asked for. A missed step costs nothing.
            foreach (int i in now.Hour < 18 ? new[] { 1, 5, 3, 6 } : new[] { 1, 4, 6 }) if (!done(i)) return (i, Steps[i].words);
            return (-1, now.Hour < 18 ? "You have done enough for now. Take a real break away from the screen." : "Look back at your day. Add one update: what went well?");
        }
    }
}
