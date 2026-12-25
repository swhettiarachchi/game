using UnityEngine;

namespace Game.Player
{
    /// <summary>Holds the weapon in one place for portrait and another for landscape.</summary>
    public sealed class WeaponPose : MonoBehaviour
    {
        [SerializeField] Vector3 portraitPosition;
        [SerializeField] Vector3 portraitAngles;
        [SerializeField] Vector3 landscapePosition;
        [SerializeField] Vector3 landscapeAngles;

        Vector2Int applied;

        void LateUpdate()
        {
            if (applied == ScreenInfo.Size) return;
            applied = ScreenInfo.Size;
            Apply(ScreenInfo.IsLandscape);
        }

        public void Apply(bool landscape) => transform.SetLocalPositionAndRotation(
            landscape ? landscapePosition : portraitPosition,
            Quaternion.Euler(landscape ? landscapeAngles : portraitAngles));
    }
}
