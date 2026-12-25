using Game.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    /// <summary>The small AUTO button: switches auto shoot off, or back to the last choice.</summary>
    public sealed class AutoShootButton : MonoBehaviour
    {
        [SerializeField] Button button;

        void Awake() => button.onClick.AddListener(ShootingChoice.Switch);
    }
}
