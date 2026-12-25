using UnityEngine;

namespace Game.Art
{
    /// <summary>Slow drift of an aircraft that holds its place in the wind.</summary>
    public sealed class Hover : MonoBehaviour
    {
        [SerializeField] float metres = 1.2f;
        Vector3 home;
        Quaternion level;

        void Awake() { home = transform.position; level = transform.rotation; }

        void Update()
        {
            float t = Time.time;
            transform.position = home + new Vector3(Mathf.Sin(t * 0.31f), Mathf.Sin(t * 0.47f) * 0.6f, Mathf.Cos(t * 0.23f)) * metres;
            transform.rotation = level * Quaternion.Euler(Mathf.Sin(t * 0.41f) * 1.5f, 0f, Mathf.Sin(t * 0.36f) * 2f);
        }
    }
}
