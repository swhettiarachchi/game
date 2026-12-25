using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>Draws the small map from the solid shapes of the scene, so it is always right. High things are light, low cover is grey, free ground is dark.</summary>
    public static class MapPicture
    {
        public static Texture2D Draw(string name, Rect area)
        {
            const float PixelsPerMetre = 5f;
            Physics.SyncTransforms();
            int width = Mathf.RoundToInt(area.width * PixelsPerMetre), height = Mathf.RoundToInt(area.height * PixelsPerMetre);
            var half = new Vector3(0.5f / PixelsPerMetre, 0.05f, 0.5f / PixelsPerMetre);
            var picture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    var at = new Vector3(area.xMin + (x + 0.5f) / PixelsPerMetre, 0f, area.yMin + (y + 0.5f) / PixelsPerMetre);
                    bool high = Solid(1.7f), low = high || Solid(0.75f);
                    picture.SetPixel(x, y, high ? new Color(0.84f, 0.88f, 0.94f, 0.95f) : low ? new Color(0.58f, 0.63f, 0.71f, 0.85f) : new Color(0.20f, 0.24f, 0.31f, 0.55f));
                    bool Solid(float up) => Physics.CheckBox(at + Vector3.up * up, half, Quaternion.identity, Game.Player.GameLayers.WorldMask, QueryTriggerInteraction.Ignore);
                }
            string path = $"Assets/_Game/UI/Map {name}.png";
            File.WriteAllBytes(path, picture.EncodeToPNG());
            Object.DestroyImmediate(picture);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
