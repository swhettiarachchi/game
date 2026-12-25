using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static System.Math;

namespace Game.EditorTools
{
    /// <summary>Makes every fight sound from noise and sine waves. Our own work, so no licence is needed.</summary>
    public static class SoundMaker
    {
        const int Rate = 44100;
        const string Folder = "Assets/_Game/Audio";

        public static AudioClip Get(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>($"{Folder}/{name}.wav") ?? throw new ArgumentException($"No sound {name}");

        public static void WriteAll()
        {
            Directory.CreateDirectory(Folder);
            Write("rifle shot", 0.95f, 0.95, (t, n) => // crack, body, low thump, mechanism, tail in the mountains
                n.High(0.75) * Fall(t, 0.006) * 1.1 + n.Low(0.30) * Fall(t, 0.045) * 1.5 + Sin(2 * PI * (48 * t + 5.5 * (1 - Exp(-t * 32)))) * Fall(t, 0.075) * 0.95
                + n.High(0.4) * Fall(t - 0.052, 0.006) * 0.16 + n.Deep(0.045) * Fall(t, 0.26) * 1.4);
            Write("enemy shot", 0.9f, 0.85, (t, n) =>
                n.High(0.5) * Fall(t, 0.008) * 0.8 + n.Low(0.16) * Fall(t, 0.07) * 1.7 + Sin(2 * PI * (40 * t + 3 * (1 - Exp(-t * 24)))) * Fall(t, 0.09) * 0.8 + n.Deep(0.035) * Fall(t, 0.30) * 1.9);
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
            readonly System.Random random = new System.Random(412);
            double now, before, low, deep, deeper;

            public void Next() { before = now; now = random.NextDouble() * 2 - 1; }
            public double Low(double share) => low += (now - low) * share;
            public double Deep(double share) { deep += (now - deep) * share; return deeper += (deep - deeper) * share * 2; }
            public double High(double share) => (now - before) * share + now * (1 - share) * 0.5;
        }

        static void Write(string name, float seconds, double peak, Func<double, Hiss, double> wave)
        {
            var hiss = new Hiss();
            var samples = new double[(int)(seconds * Rate)];
            for (int i = 0; i < samples.Length; i++)
            {
                hiss.Next();
                samples[i] = Tanh(wave(i / (double)Rate, hiss) * 1.4) * Min(1, (samples.Length - i) / 900.0);
            }
            double loudest = samples.Max(s => Abs(s));
            using var memory = new MemoryStream();
            using (var file = new BinaryWriter(memory))
            {
                file.Write("RIFF".ToCharArray()); file.Write(36 + samples.Length * 2); file.Write("WAVEfmt ".ToCharArray());
                file.Write(16); file.Write((short)1); file.Write((short)1); file.Write(Rate); file.Write(Rate * 2); file.Write((short)2); file.Write((short)16);
                file.Write("data".ToCharArray()); file.Write(samples.Length * 2);
                foreach (double s in samples) file.Write((short)(s / loudest * peak * 32000));
            }
            byte[] bytes = memory.ToArray();
            string path = $"{Folder}/{name}.wav";
            if (File.Exists(path) && File.ReadAllBytes(path).SequenceEqual(bytes)) return;
            Retry.Write(() => File.WriteAllBytes(path, bytes));
            AssetDatabase.ImportAsset(path);
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.DecompressOnLoad; // no delay at the first shot
            settings.compressionFormat = AudioCompressionFormat.ADPCM;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }
    }
}
