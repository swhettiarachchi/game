using System.IO;
using UnityEditor.Android;

namespace Game.EditorTools
{
    /// <summary>Adds our photo picker screen to the Android manifest of every build. It asks for no permission.</summary>
    public sealed class PhotoPickerManifest : IPostGenerateGradleAndroidProject
    {
        const string Screen = "<activity android:name=\"com.silentradar.photos.PhotoPickerActivity\" android:exported=\"false\" android:theme=\"@android:style/Theme.Translucent.NoTitleBar\" android:configChanges=\"orientation|screenSize|smallestScreenSize|screenLayout|keyboardHidden|uiMode\" />";

        public int callbackOrder => 10;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string file = Path.Combine(path, "src/main/AndroidManifest.xml"), text = File.ReadAllText(file);
            if (text.Contains("PhotoPickerActivity")) return;
            int end = text.LastIndexOf("</application>", System.StringComparison.Ordinal);
            if (end < 0) throw new System.InvalidOperationException("The Android manifest has no application part");
            File.WriteAllText(file, text.Insert(end, Screen + "\n"));
        }
    }
}
