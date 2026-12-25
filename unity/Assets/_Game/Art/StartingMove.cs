using UnityEngine;

namespace Game.Art
{
    /// <summary>Starts a soldier in one move, at its own moment, so a squad never breathes in step.</summary>
    [RequireComponent(typeof(Animator))]
    public sealed class StartingMove : MonoBehaviour
    {
        [SerializeField] string move = "idle aiming";
        [SerializeField, Range(0f, 1f)] float moment;

        void Start() => GetComponent<Animator>().Play(move, 0, moment);
    }
}
