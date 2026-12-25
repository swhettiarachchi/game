using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Home
{
    /// <summary>Opens the phone's own photo picker. The game never asks for access to all photos. The copy is made without location data.</summary>
    public sealed class PhotoPicker : MonoBehaviour
    {
        Action<List<string>> answer;

        public static bool Available => Application.platform == RuntimePlatform.Android;

        public void Open(string folder, int most, Action<List<string>> picked)
        {
            answer = picked;
#if UNITY_ANDROID && !UNITY_EDITOR
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            using var picker = new AndroidJavaClass("com.silentradar.photos.PhotoPickerActivity");
            picker.CallStatic("open", activity, folder, most, gameObject.name);
#else
            OnPicked("");
#endif
        }

        /// <summary>Called by PhotoPickerActivity with one file name per line.</summary>
        public void OnPicked(string names)
        {
            answer?.Invoke(names.Split('\n').Where(n => n.Length > 0).ToList());
            answer = null;
        }
    }
}
