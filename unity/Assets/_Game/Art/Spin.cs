using UnityEngine;

namespace Game.Art
{
    /// <summary>Turns a part round one axis at a steady speed.</summary>
    public sealed class Spin : MonoBehaviour
    {
        [SerializeField] Vector3 axis = Vector3.up;
        [SerializeField] float degreesPerSecond = 360f;

        public void Set(Vector3 newAxis, float speed) { axis = newAxis; degreesPerSecond = speed; }

        void Update() => transform.Rotate(axis, degreesPerSecond * Time.deltaTime, Space.Self);
    }
}
