using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Game.Home
{
    public enum UpdateType { Morning, Food, Training, Study, Kindness, Win, HardDay }
    public enum Feeling { Great, Good, Okay, Tired, Low }

    [Serializable] public sealed class LogUpdate
    {
        public string id;
        public long time;
        public UpdateType type;
        public Feeling feeling;
        public string words = "";
        public List<string> photos = new List<string>();
        public DateTime When => new DateTime(time);
    }

    /// <summary>The player's private diary. One file and one photo folder on the phone, nothing else ever leaves it.</summary>
    public sealed class PlayerLog
    {
        public const int MostPhotos = 4, MostWords = 600, RepeatDays = 14;

        [Serializable] sealed class Said { public string key; public long time; }
        [Serializable] sealed class Done { public string day; public int step; }
        [Serializable] sealed class Book
        {
            public int version = 1;
            public List<LogUpdate> updates = new List<LogUpdate>();
            public List<Said> said = new List<Said>();
            public List<Done> done = new List<Done>();
        }

        readonly string folder;
        Book book = new Book();

        public PlayerLog(string folder)
        {
            this.folder = folder;
            Directory.CreateDirectory(Photos);
            Load();
        }

        public string Photos => Path.Combine(folder, "photos");
        string File1 => Path.Combine(folder, "log.json");
        string Older => Path.Combine(folder, "log.old.json");

        public event Action Changed;
        public int Count => book.updates.Count;

        /// <summary>Newest first. Null shows every type.</summary>
        public List<LogUpdate> List(UpdateType? only = null) => book.updates.Where(u => only == null || u.type == only).OrderByDescending(u => u.time).ToList();

        public LogUpdate Add(UpdateType type, Feeling feeling, string words, IEnumerable<string> photos, DateTime now)
        {
            var update = new LogUpdate { id = Guid.NewGuid().ToString("N"), time = now.Ticks };
            Fill(update, type, feeling, words, photos);
            book.updates.Add(update);
            Save();
            return update;
        }

        public void Edit(string id, UpdateType type, Feeling feeling, string words, IEnumerable<string> photos)
        {
            LogUpdate update = book.updates.First(u => u.id == id);
            List<string> before = update.photos;
            Fill(update, type, feeling, words, photos);
            Save();
            foreach (string gone in before.Except(update.photos)) Remove(gone);
        }

        public void Delete(string id)
        {
            LogUpdate update = book.updates.First(u => u.id == id);
            book.updates.Remove(update);
            Save();
            Forget();
            foreach (string photo in update.photos) Remove(photo);
        }

        /// <summary>Everything: updates, photos, finished steps and the older copy.</summary>
        public void DeleteAll()
        {
            book = new Book();
            foreach (string photo in Directory.GetFiles(Photos)) File.Delete(photo);
            Save();
            Forget();
        }

        /// <summary>Removes photos that were picked but never saved with an update.</summary>
        public void Tidy()
        {
            var used = new HashSet<string>(book.updates.SelectMany(u => u.photos).SelectMany(p => new[] { p, Small(p) }));
            foreach (string file in Directory.GetFiles(Photos)) if (!used.Contains(Path.GetFileName(file))) File.Delete(file);
        }

        public static string Small(string photo) => Path.GetFileNameWithoutExtension(photo) + "_s.jpg";
        public string PathOf(string photo) => Path.Combine(Photos, photo);

        public bool WasSaid(string key, DateTime now) => book.said.Any(s => s.key == key && (now - new DateTime(s.time)).TotalDays < RepeatDays);
        public string LastSaid => book.said.Count == 0 ? "" : book.said[book.said.Count - 1].key;
        public void Say(string key, DateTime now)
        {
            book.said.RemoveAll(s => s.key == key || (now - new DateTime(s.time)).TotalDays >= RepeatDays);
            book.said.Add(new Said { key = key, time = now.Ticks });
            Save();
        }

        static string Day(DateTime now) => now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        public bool IsDone(int step, DateTime now) => book.done.Any(d => d.step == step && d.day == Day(now));
        public void Finish(int step, DateTime now)
        {
            if (IsDone(step, now)) return;
            book.done.Add(new Done { day = Day(now), step = step });
            Save();
        }

        static void Fill(LogUpdate update, UpdateType type, Feeling feeling, string words, IEnumerable<string> photos)
        {
            update.type = type;
            update.feeling = feeling;
            words = (words ?? "").Trim();
            update.words = words.Length > MostWords ? words.Substring(0, MostWords) : words;
            update.photos = photos == null ? new List<string>() : photos.Take(MostPhotos).ToList();
        }

        void Load()
        {
            foreach (string file in new[] { File1, Older })
            {
                if (!File.Exists(file)) continue;
                try
                {
                    var read = JsonUtility.FromJson<Book>(File.ReadAllText(file));
                    if (read?.updates == null) throw new InvalidDataException("empty book");
                    book = read;
                    return;
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[Log] {Path.GetFileName(file)} could not be read: {e.GetType().Name}");
                    File.Copy(file, file + ".broken", true); // never throw the player's words away
                }
            }
        }

        void Save()
        {
            string next = File1 + ".new";
            File.WriteAllText(next, JsonUtility.ToJson(book));
            if (File.Exists(File1)) { File.Copy(File1, Older, true); File.Delete(File1); }
            File.Move(next, File1);
            Changed?.Invoke();
        }

        /// <summary>After a delete the older copies must not keep the words.</summary>
        void Forget()
        {
            foreach (string file in new[] { Older, File1 + ".broken", Older + ".broken" }) if (File.Exists(file)) File.Delete(file);
        }

        void Remove(string photo)
        {
            foreach (string name in new[] { photo, Small(photo) }) if (File.Exists(PathOf(name))) File.Delete(PathOf(name));
        }
    }
}
