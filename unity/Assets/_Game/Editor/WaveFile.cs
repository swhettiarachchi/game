using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Saves samples as a WAV file and sets how the phone keeps it in memory.</summary>
    public static class WaveFile
    {
        public const string Folder = "Assets/_Game/Audio";

        public static bool IsVersion(string name, string version)
        {
            var importer = AssetImporter.GetAtPath($"{Folder}/{name}.wav");
            return importer != null && importer.userData == version;
        }

        /// <param name="right">Null for a mono sound.</param>
        /// <param name="large">Music and long loops: small in memory. Short sounds: no delay when they start.</param>
        public static void Save(string name, float[] left, float[] right, int rate, bool large, string version = "")
        {
            int channels = right == null ? 1 : 2, size = left.Length * channels * 2;
            using var memory = new MemoryStream(size + 44);
            using (var file = new BinaryWriter(memory))
            {
                file.Write("RIFF".ToCharArray()); file.Write(36 + size); file.Write("WAVEfmt ".ToCharArray());
                file.Write(16); file.Write((short)1); file.Write((short)channels); file.Write(rate); file.Write(rate * channels * 2); file.Write((short)(channels * 2)); file.Write((short)16);
                file.Write("data".ToCharArray()); file.Write(size);
                for (int i = 0; i < left.Length; i++)
                {
                    file.Write((short)(Mathf.Clamp(left[i], -1f, 1f) * 32000f));
                    if (right != null) file.Write((short)(Mathf.Clamp(right[i], -1f, 1f) * 32000f));
                }
            }
            byte[] bytes = memory.ToArray();
            string path = $"{Folder}/{name}.wav";
            if (File.Exists(path) && File.ReadAllBytes(path).SequenceEqual(bytes) && IsVersion(name, version)) return;
            Retry.Write(() => File.WriteAllBytes(path, bytes));
            AssetDatabase.ImportAsset(path);
            var importer = (AudioImporter)AssetImporter.GetAtPath(path);
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.loadType = large ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = large ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
            settings.quality = 0.55f;
            importer.defaultSampleSettings = settings;
            importer.userData = version;
            importer.SaveAndReimport();
        }
    }
}
