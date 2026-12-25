using System.IO;
using UnityEditor.Android;

namespace Game.EditorTools
{
    /// <summary>Adds our photo picker screen to the Android manifest of every build. It asks for no permission.
    /// Also keeps My Log out of Android's automatic copy to the Google account: the game says it stays on the phone.</summary>
    public sealed class PhotoPickerManifest : IPostGenerateGradleAndroidProject
    {
        const string Screen = "<activity android:name=\"com.silentradar.photos.PhotoPickerActivity\" android:exported=\"false\" android:theme=\"@android:style/Theme.Translucent.NoTitleBar\" android:configChanges=\"orientation|screenSize|smallestScreenSize|screenLayout|keyboardHidden|uiMode\" />";

        public int callbackOrder => 10;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string file = Path.Combine(path, "src/main/AndroidManifest.xml"), text = File.ReadAllText(file);
            // The project is kept between builds, so each entry is checked on its own
            if (!text.Contains("PhotoPickerActivity"))
            {
                int end = text.LastIndexOf("</application>", System.StringComparison.Ordinal);
                if (end < 0) throw new System.InvalidOperationException("The Android manifest has no application part");
                text = text.Insert(end, Screen + "\n");
            }
            if (!text.Contains("android:allowBackup")) text = text.Replace("<application", "<application android:allowBackup=\"false\"");
            if (!text.Contains("android:allowBackup=\"false\"")) throw new System.InvalidOperationException("Automatic backup is not switched off");
            File.WriteAllText(file, text);
        }
    }
}
