using System;
using System.IO;
using System.Linq;
using UnityEditor;
using Game.Weapons;
using UnityEngine;
using static System.Math;

namespace Game.EditorTools
{
    /// <summary>Makes every fight sound from noise and sine waves. Our own work, so no licence is needed.</summary>
    public static class SoundMaker
    {
        const int Rate = 44100;
        const string Folder = WaveFile.Folder;

        public static AudioClip Get(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>($"{Folder}/{name}.wav") ?? throw new ArgumentException($"No sound {name}");

        public static void WriteAll()
        {
            Directory.CreateDirectory(Folder);
            MusicMaker.WriteAll();
            for (int k = 1; k <= 3; k++) // crack, body, low thump and bolt. The ring of the place is a separate sound
            {
                double low = 46 + k * 2.5, body = 0.040 + k * 0.004, late = 0.048 + k * 0.004;
                Write($"rifle shot {k}", 0.42f, 0.95, (t, n) =>
                    n.High(0.80) * Fall(t, 0.005) * 1.3 + n.Low(0.34) * Fall(t, body) * 1.6 + n.Deep(0.10) * Fall(t, 0.075) * 1.6
                    + Sin(2 * PI * (low * t + 6.0 * (1 - Exp(-t * 34)))) * Fall(t, 0.080) * 1.1
                    + n.High(0.4) * Fall(t - late, 0.005) * 0.20 + Sin(2 * PI * 1870 * (t - late)) * Fall(t - late, 0.010) * 0.07, 411 + k);
            }
            // Outside the shot rolls away and comes back from three mountain walls. Inside it is short and thick.
            Wide("tail outside", 2.6f, 0.62, (t, n) =>
                n.Deep(0.060) * Fall(t, 0.34) * 1.5 + n.Low(0.14) * Fall(t, 0.13) * 0.8
                + n.Deep(0.045) * (Bell(t, 0.42, 0.07) * 0.55 + Bell(t, 0.86, 0.12) * 0.34 + Bell(t, 1.45, 0.20) * 0.20) * 2.2);
            Wide("tail inside", 1.1f, 0.66, (t, n) =>
                n.Low(0.22) * Fall(t, 0.16) * 1.0 + n.Deep(0.10) * Fall(t, 0.24) * 1.2 + n.High(0.4) * (Fall(t - 0.021, 0.03) + Fall(t - 0.047, 0.03) * 0.6) * 0.28);
            for (int k = 1; k <= 2; k++)
            {
                double low = 37 + k * 3;
                Write($"enemy shot {k}", 1.5f, 0.85, (t, n) =>
                    n.High(0.55) * Fall(t, 0.007) * 1.0 + n.Low(0.18) * Fall(t, 0.06) * 1.7 + Sin(2 * PI * (low * t + 3.4 * (1 - Exp(-t * 26)))) * Fall(t, 0.09) * 0.9
                    + n.Deep(0.045) * (Fall(t, 0.30) * 1.7 + Bell(t, 0.46, 0.09) * 0.7 + Bell(t, 0.90, 0.14) * 0.4), 420 + k);
                Write($"bullet pass {k}", 0.32f, 0.6, (t, n) => // a crack and the air closing behind the bullet
                    n.High(0.8) * Fall(t - 0.03, 0.004) * 1.4 + n.Low(0.5) * Bell(t, 0.07, 0.035) * 0.8 + Sin(2 * PI * ((2600 - k * 300) * t - 3400 * t * t)) * Bell(t, 0.08, 0.045) * 0.22, 430 + k);
            }
            for (int k = 1; k <= StepSounds.Each; k++)
            {
                double p = 1 + (k - 2.5) * 0.09, roll = 0.07 + k * 0.008; // heel, then toe
                int seed = 440 + k * 10;
                Write($"step concrete {k}", 0.26f, 0.55, (t, n) => Sin(2 * PI * 92 * p * t) * Fall(t, 0.022) * 0.9 + n.Low(0.35 * p) * Fall(t, 0.012) * 1.1 + n.High(0.3) * Bell(t, roll, 0.022) * 0.30, seed);
                Write($"step metal {k}", 0.42f, 0.50, (t, n) => Sin(2 * PI * 118 * p * t) * Fall(t, 0.030) * 0.8 + n.Low(0.4) * Fall(t, 0.010) + Sin(2 * PI * 487 * p * t) * Fall(t, 0.085) * 0.30 + Sin(2 * PI * 1130 * p * t) * Fall(t, 0.050) * 0.16 + n.High(0.4) * Fall(t - roll, 0.012) * 0.35, seed + 1);
                Write($"step wood {k}", 0.26f, 0.55, (t, n) => Sin(2 * PI * 165 * p * t) * Fall(t, 0.030) + n.Low(0.25) * Fall(t, 0.014) + n.High(0.3) * Bell(t, roll, 0.02) * 0.2, seed + 2);
                Write($"step snow {k}", 0.36f, 0.50, (t, n) => // the crunch is many small breaks, not one hiss
                    n.Low(0.55) * (Bell(t, 0.05, 0.035) + Bell(t, 0.10 + roll, 0.045) * 0.75) * (0.35 + 0.65 * Pow(Abs(Sin(2 * PI * (61 + k * 7) * t + 2 * Sin(t * 210))), 3)) * 1.5 + Sin(2 * PI * 74 * p * t) * Fall(t, 0.030) * 0.5, seed + 3);
                Write($"step rock {k}", 0.26f, 0.55, (t, n) => n.High(0.4) * Fall(t, 0.010) * 0.8 + n.Low(0.30 * p) * Fall(t, 0.020) * 1.1 + n.High(0.5) * Bell(t, roll, 0.026) * 0.45, seed + 4);
            }
            Write("heart", 0.42f, 0.8, (t, n) => Sin(2 * PI * (52 * t + 0.5 * (1 - Exp(-t * 30)))) * Fall(t, 0.055) + Sin(2 * PI * 47 * (t - 0.17)) * Fall(t - 0.17, 0.050) * 0.7);
            Write("pick up", 0.34f, 0.6, (t, n) => Click(t, 0, n, 1500) + n.High(0.25) * Bell(t, 0.07, 0.03) * 0.4 + Click(t, 0.13, n, 2100) * 0.9 + Click(t, 0.16, n, 1250) * 0.8);
            Write("radio call", 0.62f, 0.5, (t, n) => // a radio opens, broken speech that nobody can understand, and it closes
                Click(t, 0, n, 1900) * 0.6 + n.High(0.6) * Bell(t, 0.04, 0.03) * 0.5
                + Tanh(3 * Sin(2 * PI * (330 * t + 9 * Sin(2 * PI * 3.1 * t))) * Sin(2 * PI * 1240 * t)) * Pow(Abs(Sin(2 * PI * 4.2 * (t - 0.08))), 0.7) * (t > 0.08 && t < 0.52 ? 0.5 : 0)
                + n.High(0.5) * (t > 0.05 && t < 0.55 ? 0.12 : 0) + n.High(0.6) * Bell(t, 0.56, 0.02) * 0.6);
            Wide("far battle", 4.2f, 0.45, (t, n) =>
                n.Deep(0.020) * (Bell(t, 0.5, 0.16) + Bell(t, 0.75, 0.12) * 0.7 + Bell(t, 1.9, 0.30) * 1.2 + Bell(t, 2.6, 0.45) * 0.6) * 4);
            Wide("far metal", 4.5f, 0.35, (t, n) =>
                (Sin(2 * PI * (143 * t + 2.2 * Sin(2 * PI * 0.31 * t))) + 0.6 * Sin(2 * PI * (217 * t + 3.1 * Sin(2 * PI * 0.27 * t))) + 0.35 * Sin(2 * PI * (391 * t + 2 * Sin(2 * PI * 0.5 * t)))) * (Bell(t, 1.2, 0.55) + Bell(t, 2.8, 0.7) * 0.7) * 0.5 + n.Deep(0.03) * Bell(t, 2, 1.1));
            Loop("wind", 14f, 0.5, (t, n) =>
                n.Deep(0.028 + 0.012 * Sin(2 * PI * t / 14 * 2)) * (0.7 + 0.3 * Sin(2 * PI * t / 14 * 3 + 1)) * 2.4 + n.Low(0.16 + 0.07 * Sin(2 * PI * t / 14 + 2)) * (0.10 + 0.09 * Sin(2 * PI * t / 14 * 2 + 4)));
            Loop("machines", 8f, 0.4, (t, n) =>
                Sin(2 * PI * 50 * t) * 0.5 + Sin(2 * PI * 100 * t) * 0.32 + Sin(2 * PI * 150 * t) * 0.10 + Sin(2 * PI * 149.5 * t) * 0.10 + n.Low(0.10) * 0.45 + Sin(2 * PI * 1000 * t) * 0.006 * (0.5 + 0.5 * Sin(2 * PI * t / 2)));
            for (int k = 1; k <= 2; k++)
            {
                double p = k == 1 ? 1 : 0.94;
                Write($"pistol shot {k}", 0.34f, 0.9, (t, n) => n.High(0.7) * Fall(t, 0.005) * 1.4 + n.Low(0.42 * p) * Fall(t, 0.030) * 1.8 + Sin(2 * PI * (150 * p * t + 3 * (1 - Exp(-t * 60)))) * Fall(t, 0.030) + n.Low(0.10) * Fall(t, 0.09) * 0.9 + Click(t, 0.055, n, 2300) * 0.18, 700 + k);
            }
            Write("explosion", 2.2f, 0.98, (t, n) => Tanh(2.2 * (n.High(0.6) * Fall(t, 0.010) + n.Low(0.30) * Fall(t, 0.10) * 1.5 + n.Deep(0.045) * Fall(t, 0.55) * 5 + Sin(2 * PI * (46 * t + 3 * (1 - Exp(-t * 18)))) * Fall(t, 0.28) * 1.3)) + n.High(0.4) * Fall(t - 0.25, 0.5) * 0.05);
            Write("dry click", 0.09f, 0.5, (t, n) => Click(t, 0, n, 2900) + Click(t, 0.028, n, 2100) * 0.5);
            Write("magazine out", 0.30f, 0.6, (t, n) => Click(t, 0, n, 1900) + n.High(0.25) * Bell(t, 0.09, 0.05) * 0.28 + Click(t, 0.17, n, 900) * 0.5);
            Write("magazine in", 0.32f, 0.7, (t, n) => n.High(0.25) * Bell(t, 0.05, 0.03) * 0.3 + Click(t, 0.11, n, 1100) * 1.2 + Click(t, 0.128, n, 2300) * 0.8);
            Write("bolt", 0.34f, 0.7, (t, n) => Click(t, 0, n, 1700) + n.High(0.35) * Bell(t, 0.06, 0.03) * 0.35 + Click(t, 0.15, n, 1300) * 1.3 + Click(t, 0.165, n, 2600) * 0.7);
            Write("hit", 0.07f, 0.45, (t, n) => Sin(2 * PI * 1750 * t) * Fall(t, 0.012) + n.High(0.5) * Fall(t, 0.004) * 0.6);
            Write("head hit", 0.34f, 0.5, (t, n) => Sin(2 * PI * 2350 * t) * Fall(t, 0.075) + Sin(2 * PI * 3710 * t) * Fall(t, 0.045) * 0.5 + n.High(0.6) * Fall(t, 0.004));
            Write("kill", 0.26f, 0.55, (t, n) => Sin(2 * PI * 640 * t) * Fall(t, 0.035) + Sin(2 * PI * 960 * (t - 0.07)) * Fall(t - 0.07, 0.055) + n.Low(0.3) * Fall(t, 0.02) * 0.5);
            Write("hurt", 0.30f, 0.75, (t, n) => Sin(2 * PI * (70 * t + 2 * (1 - Exp(-t * 40)))) * Fall(t, 0.07) * 1.2 + n.Low(0.12) * Fall(t, 0.05) * 1.2);
            Write("impact concrete", 0.24f, 0.7, (t, n) => n.Low(0.45) * Fall(t, 0.016) * 1.3 + n.High(0.3) * Fall(t - 0.03, 0.05) * 0.18);
            Write("impact metal", 0.45f, 0.65, (t, n) => n.High(0.5) * Fall(t, 0.006) + Sin(2 * PI * 1130 * t) * Fall(t, 0.09) * 0.55 + Sin(2 * PI * 2870 * t) * Fall(t, 0.06) * 0.4 + Sin(2 * PI * 4210 * t) * Fall(t, 0.035) * 0.25);
            Write("impact wood", 0.20f, 0.7, (t, n) => n.Low(0.25) * Fall(t, 0.014) * 1.3 + Sin(2 * PI * 310 * t) * Fall(t, 0.028) * 0.8);
            Write("impact snow", 0.22f, 0.5, (t, n) => n.Low(0.12) * Fall(t, 0.04) * 1.8);
            Write("impact rock", 0.26f, 0.7, (t, n) => n.High(0.35) * Fall(t, 0.012) + n.Low(0.35) * Fall(t, 0.022) + n.High(0.4) * Fall(t - 0.05, 0.04) * 0.15);
        }

        static double Fall(double t, double time) => t < 0 ? 0 : Exp(-t / time) * Min(1, t * 6000);
        static double Bell(double t, double centre, double width) => Exp(-(t - centre) * (t - centre) / (width * width));
        static double Click(double t, double at, Hiss n, double tone) => n.High(0.5) * Fall(t - at, 0.004) + Sin(2 * PI * tone * (t - at)) * Fall(t - at, 0.009) * 0.5;

        /// <summary>One random stream, heard through three filters.</summary>
        sealed class Hiss
        {
            readonly System.Random random;
            public Hiss(int seed) => random = new System.Random(seed);
            double now, before, low, deep, deeper;

            public void Next() { before = now; now = random.NextDouble() * 2 - 1; }
            public double Low(double share) => low += (now - low) * share;
            public double Deep(double share) { deep += (now - deep) * share; return deeper += (deep - deeper) * share * 2; }
            public double High(double share) => (now - before) * share + now * (1 - share) * 0.5;
        }

        static void Write(string name, float seconds, double peak, Func<double, Hiss, double> wave, int seed = 412) =>
            WaveFile.Save(name, Samples((int)(seconds * Rate), 0, peak, wave, seed), null, Rate, false);

        /// <summary>Different noise on the left and on the right, so it stands around the listener.</summary>
        static void Wide(string name, float seconds, double peak, Func<double, Hiss, double> wave) =>
            WaveFile.Save(name, Samples((int)(seconds * Rate), 0, peak, wave, 701), Samples((int)(seconds * Rate), 0, peak, wave, 702), Rate, false);

        /// <summary>The first second is mixed into the end, so the loop has no seam.</summary>
        static void Loop(string name, float seconds, double peak, Func<double, Hiss, double> wave) =>
            WaveFile.Save(name, Samples((int)(seconds * Rate), Rate, peak, wave, 703), Samples((int)(seconds * Rate), Rate, peak, wave, 704), Rate, true);

        static float[] Samples(int count, int overlap, double peak, Func<double, Hiss, double> wave, int seed)
        {
            var hiss = new Hiss(seed);
            var samples = new double[count];
            for (int i = 0; i < count + overlap; i++)
            {
                hiss.Next();
                double value = Tanh(wave(i / (double)Rate, hiss) * 1.4);
                if (overlap == 0) samples[i] = value * Min(1, (count - i) / 900.0);
                else if (i < overlap) samples[i] = value * Sqrt(i / (double)overlap);
                else if (i < count) samples[i] = value;
                else samples[i - count] += value * Sqrt(1 - (i - count) / (double)overlap);
            }
            double loudest = samples.Max(s => Abs(s));
            return Array.ConvertAll(samples, s => (float)(s / loudest * peak));
        }
    }
}
