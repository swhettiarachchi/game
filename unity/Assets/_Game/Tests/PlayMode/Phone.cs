using Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Game.Tests
{
    /// <summary>A pretend phone: any screen size, a camera hole at its top edge, and fingers. Turning it moves the hole too.</summary>
    public sealed class Phone
    {
        const int Hole = 100; // pixels lost at the edge with the camera hole

        readonly Canvas canvas;
        readonly Camera eye;
        readonly Touchscreen glass;
        RenderTexture picture;

        public Vector2Int Size { get; private set; }
        public RenderTexture Picture => picture;

        public Phone(Vector2Int size, float dpi)
        {
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            glass = InputSystem.AddDevice<Touchscreen>();
            eye = Camera.main;
            var controls = Object.FindFirstObjectByType<TouchControls>();
            canvas = controls != null ? controls.GetComponent<Canvas>() : Object.FindFirstObjectByType<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera; // so the interface has the size of the pretend screen
            canvas.worldCamera = eye;
            canvas.planeDistance = 0.055f;
            Turn(size, dpi);
        }

        public void Turn(Vector2Int size, float dpi)
        {
            Size = size;
            Rect safe = size.x > size.y ? new Rect(Hole, 0f, size.x - Hole, size.y) : new Rect(0f, 0f, size.x, size.y - Hole);
            ScreenInfo.Simulate(size, safe, dpi);
            var next = new RenderTexture(size.x, size.y, 24) { antiAliasing = 4 };
            eye.targetTexture = next;
            if (picture != null) Object.Destroy(picture);
            picture = next;
        }

        public void Touch(int id, UnityEngine.InputSystem.TouchPhase phase, Vector2 position) =>
            InputSystem.QueueStateEvent(glass, new TouchState { touchId = id, phase = phase, position = position });

        public void PutAway()
        {
            InputSystem.RemoveDevice(glass);
            ScreenInfo.StopSimulating();
            FightState.Active = false;
            Time.timeScale = 1f;
            if (eye != null) eye.targetTexture = null;
            if (picture != null) Object.Destroy(picture);
        }
    }
}
