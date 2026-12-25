using System;
using static System.Math;

namespace Game.EditorTools
{
    /// <summary>
    /// Composes the mission music: 16 bars in D minor at 96 beats a minute, as three layers of the same length that fit on top of each other.
    /// Every note is written around the end of the loop into its start, so there is no seam. Our own work.
    /// </summary>
    public static class MusicMaker
    {
        const string Version = "3";
        const int Rate = 32000, Bars = 16;
        const double Beat = 60.0 / 96, Bar = Beat * 4, Step = Beat / 4;
        const int Length = (int)(Rate * Bars * Bar);

        // Two bars each: Dm, Bb, Gm, A, Dm, F, Gm, A. MIDI note numbers.
        static readonly int[][] Chords =
        {
            new[] { 50, 57, 62, 65 }, new[] { 46, 58, 62, 65 }, new[] { 43, 58, 62, 67 }, new[] { 45, 57, 61, 64 },
            new[] { 50, 57, 62, 69 }, new[] { 41, 57, 60, 65 }, new[] { 43, 58, 62, 67 }, new[] { 45, 57, 61, 64 }
        };
        static readonly int[] Roots = { 38, 34, 31, 33, 38, 29, 31, 33 };

        sealed class Track
        {
            public readonly float[] L = new float[Length], R = new float[Length];
            public void Add(int i, double value, double pan)
            {
                i %= Length;
                L[i] += (float)(value * Sqrt(0.5 - pan * 0.5));
                R[i] += (float)(value * Sqrt(0.5 + pan * 0.5));
            }
        }

        static Random dice;
        static double Hz(double note) => 440 * Pow(2, (note - 69) / 12);
        static double Saw(double phase) => 2 * (phase - Floor(phase)) - 1;

        public static void WriteAll()
        {
            // Composing takes a while, so it only happens again when this number changes
            if (WaveFile.IsVersion("music combat", Version)) return;
            dice = new Random(412);
            Finish("music calm", Calm(), 0.62);
            Finish("music tension", Tension(), 0.60);
            Finish("music combat", Combat(), 0.80);
        }

        static Track Calm()
        {
            Track dry = new Track(), wet = new Track();
            for (int c = 0; c < 8; c++)
            {
                double at = c * 2 * Bar;
                for (int v = 0; v < 4; v++) Pad(wet, at - 0.3, 2 * Bar + 0.3, Chords[c][v], 0.10, (v - 1.5) * 0.4);
                Drone(dry, at, 2 * Bar, Roots[c], 0.30);
            }
            return Join(dry, Room(wet, 0.86, 0.5));
        }

        static Track Tension()
        {
            Track dry = new Track(), wet = new Track();
            int[] line = { 0, 0, 7, 0, 3, 0, 7, 2 };
            for (int bar = 0; bar < Bars; bar++)
            {
                int root = Roots[bar / 2] + 12;
                bool major = bar / 2 == 1 || bar / 2 == 3 || bar / 2 == 5 || bar / 2 == 7;
                for (int i = 0; i < 8; i++)
                {
                    int up = line[i] == 3 && major ? 4 : line[i];
                    Pluck(wet, bar * Bar + i * Beat / 2, root + up, i % 4 == 0 ? 0.34 : 0.22, i % 2 == 0 ? -0.3 : 0.3);
                }
                for (int i = 0; i < 16; i++) Tick(dry, bar * Bar + i * Step, i % 4 == 2 ? 0.050 : 0.020, 0.35);
                Drum(wet, bar * Bar, 0.42, 58, 0.22, 0);
                if (bar % 2 == 1) { Drum(wet, bar * Bar + Beat * 3, 0.24, 74, 0.16, -0.3); Drum(wet, bar * Bar + Beat * 3.5, 0.30, 66, 0.18, 0.3); }
                if (bar % 4 == 3) Swell(wet, (bar - 1) * Bar, 2 * Bar, 0.20);
            }
            for (int c = 0; c < 8; c++) Tremolo(wet, c * 2 * Bar, 2 * Bar, Chords[c][3] + 12, 0.050, 0.4);
            return Join(dry, Room(wet, 0.78, 0.30));
        }

        static Track Combat()
        {
            Track dry = new Track(), wet = new Track();
            const string big = "X..x..X...x.X.x.", bigFill = "X..x..X.X.xXXxXX", snare = "....S..s....S.ss";
            for (int bar = 0; bar < Bars; bar++)
            {
                double at = bar * Bar;
                string drums = bar % 4 == 3 ? bigFill : big;
                int root = Roots[bar / 2];
                for (int i = 0; i < 16; i++)
                {
                    double t = at + i * Step;
                    if (drums[i] != '.') { double loud = drums[i] == 'X' ? 0.95 : 0.5; Drum(wet, t, loud, 52, 0.30, -0.1); Drum(dry, t, loud * 0.5, 84, 0.12, 0.15); }
                    if (snare[i] != '.') Snare(wet, t, snare[i] == 'S' ? 0.42 : 0.16);
                    Tick(dry, t, i % 4 == 0 ? 0.09 : i % 2 == 0 ? 0.055 : 0.032, -0.3);
                    if (i % 2 == 0 || i == 7 || i == 15) Growl(dry, t, Step * 1.6, root + (i == 14 ? 12 : 0), i % 8 == 0 ? 0.34 : 0.25);
                }
                if (bar % 2 == 0)
                {
                    foreach (int note in Chords[bar / 2]) { Brass(wet, at, 1.1, note, 0.15); Brass(wet, at + Beat * 2.5, 0.35, note, 0.11); }
                    if (bar % 8 == 0) Crash(wet, at, 0.30);
                }
                else Brass(wet, at + Beat * 2, 1.0, Roots[bar / 2] + 24, 0.20);
            }
            return Join(dry, Room(wet, 0.74, 0.26));
        }

        // Instruments

        static void Pad(Track to, double at, double seconds, double note, double loud, double pan)
        {
            double f = Hz(note), low1 = 0, low2 = 0, start = dice.NextDouble();
            int from = (int)((at + Bars * Bar) * Rate), count = (int)((seconds + 1.6) * Rate);
            for (int i = 0; i < count; i++)
            {
                double t = i / (double)Rate, env = Min(1, t / 1.3) * Min(1, Max(0, (seconds + 1.6 - t) / 1.8));
                double raw = Saw(f * 0.9965 * t + start) + Saw(f * 1.0035 * t + start * 3) + Saw(f * 2.002 * t) * 0.35;
                double open = 0.055 + 0.030 * Sin(2 * PI * t * 0.11 + note);
                low1 += (raw - low1) * open; low2 += (low1 - low2) * open;
                to.Add(from + i, low2 * env * env * loud, pan);
            }
        }

        static void Drone(Track to, double at, double seconds, double note, double loud)
        {
            double f = Hz(note);
            int from = (int)((at + Bars * Bar) * Rate), count = (int)((seconds + 0.5) * Rate);
            for (int i = 0; i < count; i++)
            {
                double t = i / (double)Rate, env = Min(1, t / 0.5) * Min(1, (seconds + 0.5 - t) / 0.5);
                to.Add(from + i, (Sin(2 * PI * f * t) + 0.45 * Sin(4 * PI * f * t) + 0.16 * Sin(6 * PI * f * t)) * env * loud * (0.88 + 0.12 * Sin(2 * PI * t * 0.4)), 0);
            }
        }

        static void Pluck(Track to, double at, double note, double loud, double pan)
        {
            double f = Hz(note), low1 = 0, low2 = 0;
            int from = (int)(at * Rate) + Length;
            for (int i = 0; i < Rate * 0.42; i++)
            {
                double t = i / (double)Rate, env = Min(1, t * 180) * Exp(-t * 11), open = 0.04 + 0.30 * Exp(-t * 16);
                double raw = Saw(f * t) + Saw(f * 1.006 * t + 0.3) + Saw(f * 0.5 * t) * 0.7;
                low1 += (raw - low1) * open; low2 += (low1 - low2) * open;
                to.Add(from + i, low2 * env * loud, pan);
            }
        }

        static void Tremolo(Track to, double at, double seconds, double note, double loud, double pan)
        {
            double f = Hz(note), low = 0;
            int from = (int)((at + Bars * Bar) * Rate), count = (int)(seconds * Rate);
            for (int i = 0; i < count; i++)
            {
                double t = i / (double)Rate, env = Min(1, t / 1.0) * Min(1, (seconds - t) / 0.3) * (0.55 + 0.45 * Sin(2 * PI * t / Step));
                low += (Saw(f * t) + Saw(f * 1.008 * t) - low) * 0.22;
                to.Add(from + i, low * env * loud, pan);
            }
        }

        static void Growl(Track to, double at, double seconds, double note, double loud)
        {
            double f = Hz(note), low1 = 0, low2 = 0;
            int from = (int)(at * Rate) + Length, count = (int)((seconds + 0.03) * Rate);
            for (int i = 0; i < count; i++)
            {
                double t = i / (double)Rate, env = Min(1, t * 250) * Min(1, (seconds + 0.03 - t) / 0.03) * (0.55 + 0.45 * Exp(-t * 9)), open = 0.05 + 0.14 * Exp(-t * 14);
                double raw = Tanh((Saw(f * t) + Saw(f * 1.01 * t) + Sin(2 * PI * f * t)) * 1.5);
                low1 += (raw - low1) * open; low2 += (low1 - low2) * open;
                to.Add(from + i, low2 * env * loud, 0);
            }
        }

        static void Brass(Track to, double at, double seconds, double note, double loud)
        {
            double f = Hz(note), low1 = 0, low2 = 0, pan = (dice.NextDouble() - 0.5) * 0.9;
            int from = (int)(at * Rate) + Length, count = (int)((seconds + 0.25) * Rate);
            for (int i = 0; i < count; i++)
            {
                double t = i / (double)Rate, env = Min(1, t * 28) * Min(1, (seconds + 0.25 - t) / 0.25) * (0.5 + 0.5 * Exp(-t * 3)), open = 0.03 + 0.20 * Min(1, t * 14) * Exp(-t * 2.2);
                double raw = Saw(f * t) + Saw(f * 1.004 * t + 0.2) + Saw(f * 0.997 * t + 0.6);
                low1 += (raw - low1) * open; low2 += (low1 - low2) * open;
                to.Add(from + i, Tanh(low2 * 1.4) * env * loud, pan);
            }
        }

        static void Drum(Track to, double at, double loud, double hz, double fall, double pan)
        {
            int from = (int)(at * Rate) + Length;
            double low = 0;
            for (int i = 0; i < Rate * fall * 5; i++)
            {
                double t = i / (double)Rate, noise = dice.NextDouble() * 2 - 1;
                low += (noise - low) * 0.18;
                double skin = Sin(2 * PI * (hz * t + hz * 0.055 * (1 - Exp(-t * 26)))) * Exp(-t / fall);
                to.Add(from + i, Tanh(skin * 1.6 + low * Exp(-t * 55) * 1.6) * loud * 0.6, pan);
            }
        }

        static void Snare(Track to, double at, double loud)
        {
            int from = (int)(at * Rate) + Length;
            double before = 0;
            for (int i = 0; i < Rate * 0.28; i++)
            {
                double t = i / (double)Rate, noise = dice.NextDouble() * 2 - 1, high = noise - before * 0.6;
                before = noise;
                to.Add(from + i, (high * 0.45 * Exp(-t * 17) + Sin(2 * PI * 188 * t) * Exp(-t * 26) * 0.7) * loud, 0.1);
            }
        }

        static void Tick(Track to, double at, double loud, double pan)
        {
            int from = (int)(at * Rate) + Length;
            double before = 0;
            for (int i = 0; i < Rate * 0.06; i++)
            {
                double noise = dice.NextDouble() * 2 - 1;
                to.Add(from + i, (noise - before) * Exp(-i / (Rate * 0.011)) * loud, pan);
                before = noise;
            }
        }

        static void Swell(Track to, double at, double seconds, double loud)
        {
            int from = (int)(at * Rate) + Length, count = (int)(seconds * Rate);
            double low = 0;
            for (int i = 0; i < count; i++)
            {
                double part = i / (double)count;
                low += (dice.NextDouble() * 2 - 1 - low) * (0.02 + 0.25 * part * part);
                to.Add(from + i, low * part * part * part * Min(1, (count - i) / 900.0) * loud, Sin(part * 9) * 0.5);
            }
        }

        static void Crash(Track to, double at, double loud)
        {
            int from = (int)(at * Rate) + Length;
            double before = 0;
            for (int i = 0; i < Rate * 2.2; i++)
            {
                double noise = dice.NextDouble() * 2 - 1;
                to.Add(from + i, (noise - before * 0.8) * Exp(-i / (Rate * 0.55)) * loud * 0.5, 0.25);
                before = noise;
            }
        }

        // Mixing

        /// <summary>A large dark hall, from eight ringing delays. Runs twice round the loop so the tail of the end is already there at the start.</summary>
        static Track Room(Track dry, double ring, double share)
        {
            var hall = new Track();
            int[] delays = { 1187, 1423, 1601, 1787, 1249, 1373, 1657, 1861 };
            for (int side = 0; side < 2; side++)
            {
                float[] source = side == 0 ? dry.L : dry.R, target = side == 0 ? hall.L : hall.R;
                var wet = new double[Length];
                for (int d = 0; d < 4; d++)
                {
                    int size = delays[side * 4 + d] * Rate / 44100 * 2;
                    var line = new double[size];
                    double dark = 0;
                    for (int i = 0; i < Length * 2; i++)
                    {
                        double old = line[i % size];
                        dark += (old - dark) * 0.35;
                        line[i % size] = source[i % Length] + dark * ring;
                        if (i >= Length) wet[i - Length] += old * 0.25;
                    }
                }
                foreach (int gap in new[] { 347 + side * 23, 113 + side * 11 }) // blurs single echoes
                {
                    var line = new double[gap];
                    for (int i = 0; i < Length * 2; i++)
                    {
                        double input = wet[i % Length], old = line[i % gap], output = old - input * 0.6;
                        line[i % gap] = input + output * 0.6;
                        if (i >= Length) target[i - Length] = (float)output;
                    }
                    for (int i = 0; i < Length; i++) wet[i] = target[i];
                }
                for (int i = 0; i < Length; i++) target[i] = (float)(source[i] + wet[i] * share);
            }
            return hall;
        }

        static Track Join(Track a, Track b)
        {
            for (int i = 0; i < Length; i++) { a.L[i] += b.L[i]; a.R[i] += b.R[i]; }
            return a;
        }

        /// <summary>Removes rumble, rounds the loudest peaks and sets the level.</summary>
        static void Finish(string name, Track track, double peak)
        {
            foreach (float[] side in new[] { track.L, track.R })
            {
                double slow = 0, body = 0;
                for (int i = 0; i < Length * 2; i++)
                {
                    slow += (side[i % Length] - slow) * 0.004;
                    if (i >= Length) side[i - Length] -= (float)slow;
                }
                // A phone speaker plays little below 300 Hz, so everything above gets more weight
                for (int i = 0; i < Length; i++)
                {
                    float now = side[i];
                    body += (now - body) * 0.075;
                    side[i] = (float)(now + (now - body) * 2.2);
                }
            }
            double sum = 0;
            for (int i = 0; i < Length; i++) sum += track.L[i] * track.L[i] + track.R[i] * track.R[i];
            double gain = 0.24 / Sqrt(sum / Length / 2), top = 0;
            for (int i = 0; i < Length; i++)
            {
                track.L[i] = (float)Tanh(track.L[i] * gain);
                track.R[i] = (float)Tanh(track.R[i] * gain);
                top = Max(top, Max(Abs(track.L[i]), Abs(track.R[i])));
            }
            for (int i = 0; i < Length; i++) { track.L[i] *= (float)(peak / top); track.R[i] *= (float)(peak / top); }
            WaveFile.Save(name, track.L, track.R, Rate, true, Version);
        }
    }
}
