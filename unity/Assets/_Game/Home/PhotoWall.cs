using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Game.Home
{
    /// <summary>The newest photos of the log hang on the wall of the team room. Empty places stay hidden.</summary>
    public sealed class PhotoWall : MonoBehaviour
    {
        [SerializeField] MeshRenderer[] prints;
        readonly List<Texture2D> shown = new List<Texture2D>();
        MaterialPropertyBlock block;

        public int Hanging => prints.Count(p => p.gameObject.activeSelf);

        public void Show(PlayerLog log)
        {
            Clear();
            block ??= new MaterialPropertyBlock();
            List<string> photos = log.List().SelectMany(u => u.photos).Where(p => File.Exists(log.PathOf(p))).Take(prints.Length).ToList();
            for (int i = 0; i < prints.Length; i++)
            {
                bool used = i < photos.Count;
                prints[i].gameObject.SetActive(used);
                if (!used) continue;
                Texture2D picture = Read(log.PathOf(photos[i]));
                shown.Add(picture);
                block.SetTexture("_BaseMap", picture);
                prints[i].SetPropertyBlock(block);
                float wide = picture.width / (float)picture.height;
                prints[i].transform.localScale = wide > 1f ? new Vector3(0.62f, 0.62f / wide, 1f) : new Vector3(0.62f * wide, 0.62f, 1f);
            }
        }

        public static Texture2D Read(string path)
        {
            var picture = new Texture2D(2, 2, TextureFormat.RGB24, true);
            picture.LoadImage(File.ReadAllBytes(path), true);
            return picture;
        }

        void Clear() { foreach (Texture2D t in shown) Destroy(t); shown.Clear(); }
        void OnDestroy() => Clear();
    }
}
