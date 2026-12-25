using Game.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>The small AUTO button: switches auto shoot off, or back to the last choice.</summary>
    public sealed class AutoShootButton : MonoBehaviour
    {
        static readonly Color On = new Color(1f, 0.72f, 0.36f), Off = new Color(1f, 1f, 1f, 0.45f);

        [SerializeField] Button button;
        [SerializeField] Graphic[] parts;

        int shown = -1;

        void Awake() => button.onClick.AddListener(ShootingChoice.Switch);

        void Update()
        {
            int now = ShootingChoice.Shoot == ShootingChoice.Auto.Off ? 0 : 1;
            if (now == shown) return;
            shown = now;
            foreach (Graphic part in parts) part.color = now == 1 ? On : Off;
        }
    }
}
