using UnityEngine;

namespace Game.Art
{
    /// <summary>One binary file that holds every generated mesh, so the scene file stays small.</summary>
    [PreferBinarySerialization]
    public sealed class MeshLibrary : ScriptableObject
    {
    }
}
