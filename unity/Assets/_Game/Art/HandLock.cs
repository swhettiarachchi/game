using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Game.Art
{
    /// <summary>
    /// Keeps both hands right. Left hand: on the rifle, except in moves where it has other work (states with the tag "free hand").
    /// Right hand: in aiming moves (tag "aim") it brings the sight in front of the right eye; in all others it follows the recording.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public sealed class HandLock : MonoBehaviour
    {
        [SerializeField] TwoBoneIKConstraint arm, aimArm;
        [SerializeField, Tooltip("Animator layer that closes the left fingers")] int fingers = 2;
        [SerializeField, Tooltip("Right eye, in the space of the head bone")] Vector3 eye;
        [SerializeField, Tooltip("Right hand, in the space of the rifle")] Vector3 wrist;
        [SerializeField] Quaternion wristTurn = Quaternion.identity;
        [SerializeField, Tooltip("Middle of the sight, in the space of the rifle")] Vector3 sight;

        const float EyeToSight = 0.14f;
        static readonly int Free = Animator.StringToHash("free hand"), Aim = Animator.StringToHash("aim");
        Animator animator;
        Transform head, place;
        float hold = 1f, raise;

        void Awake()
        {
            animator = GetComponent<Animator>();
            head = animator.GetBoneTransform(HumanBodyBones.Head);
            place = aimArm.data.target;
        }

        /// <summary>Where the right hand has to be, so that the soldier looks through the sight along "way".</summary>
        public (Vector3 at, Quaternion turn) AimHand(Transform headBone, Vector3 way)
        {
            Quaternion rifle = Quaternion.LookRotation(way, Vector3.up);
            Vector3 origin = headBone.TransformPoint(eye) + way * EyeToSight - rifle * sight;
            return (origin + rifle * wrist, rifle * wristTurn);
        }

        void Update()
        {
            AnimatorStateInfo now = animator.GetCurrentAnimatorStateInfo(0);
            bool moving = animator.IsInTransition(0);
            int tag = moving ? animator.GetNextAnimatorStateInfo(0).tagHash : now.tagHash;
            float before = hold, step = Time.deltaTime * 6f;
            hold = Mathf.MoveTowards(hold, tag == Free && (moving || now.normalizedTime < 0.93f) ? 0f : 1f, step);
            if (hold != before) { arm.weight = hold; animator.SetLayerWeight(fingers, hold); }
            before = raise;
            raise = Mathf.MoveTowards(raise, tag == Aim ? 1f : 0f, step);
            if (raise != before) aimArm.weight = raise;
            if (raise <= 0f) return;
            var (at, turn) = AimHand(head, transform.forward);
            place.SetPositionAndRotation(at, turn);
        }
    }
}
