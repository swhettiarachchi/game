using UnityEngine;

namespace Game.Weapons
{
    public enum SurfaceKind { Concrete, Metal, Wood, Snow, Rock }

    /// <summary>What a collider is made of, for impacts. Written by the map builder.</summary>
    public sealed class Surface : MonoBehaviour
    {
        [SerializeField] SurfaceKind kind;
        public SurfaceKind Kind => kind;

        public static SurfaceKind Of(Collider solid) => solid.TryGetComponent(out Surface surface) ? surface.kind : SurfaceKind.Concrete;
    }
}
