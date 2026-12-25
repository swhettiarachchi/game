using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.EditorTools
{
    /// <summary>How two gloved hands hold the rifle: one saved finger pose, and the place of each hand on the gun.</summary>
    public static class Grip
    {
        /// <summary>Finger muscles as Unity names them: -1 closed, 1 stretched.</summary>
        public static IEnumerable<(string muscle, string curve, float value)> Fingers()
        {
            foreach (string muscle in HumanTrait.MuscleName)
            {
                string[] w = muscle.Split(' ');
                if (w.Length < 3 || (w[0] != "Left" && w[0] != "Right") || !new[] { "Thumb", "Index", "Middle", "Ring", "Little" }.Contains(w[1])) continue;
                bool left = w[0] == "Left", spread = w[2] == "Spread";
                float value = (w[1], spread) switch
                {
                    ("Thumb", true) => left ? 0.2f : -0.3f,
                    ("Thumb", _) => left ? 0.25f : -0.15f,
                    (_, true) => -0.35f,
                    ("Index", _) when !left => w[2] == "1" ? 0.30f : w[2] == "2" ? 0.10f : 0.25f, // straight, beside the trigger
                    _ => left ? (w[2] == "1" ? 0.05f : -0.40f) : (w[2] == "1" ? -0.50f : -0.70f)
                };
                yield return (muscle, spread ? $"{w[0]}Hand.{w[1]}.Spread" : $"{w[0]}Hand.{w[1]}.{w[2]} Stretched", value);
            }
        }

        public static void Close(Animator animator)
        {
            var handler = new HumanPoseHandler(animator.avatar, animator.transform);
            var pose = new HumanPose();
            Vector3 hips = animator.GetBoneTransform(HumanBodyBones.Hips).position; Quaternion turn = animator.GetBoneTransform(HumanBodyBones.Hips).rotation;
            handler.GetHumanPose(ref pose);
            foreach (var (muscle, _, value) in Fingers()) pose.muscles[Array.IndexOf(HumanTrait.MuscleName, muscle)] = value;
            handler.SetHumanPose(ref pose);
            animator.GetBoneTransform(HumanBodyBones.Hips).SetPositionAndRotation(hips, turn);
            handler.Dispose();
        }

        /// <summary>A hand's own directions: along the fingers, out of the palm, and from little finger to index.</summary>
        public static (Vector3 at, Vector3 along, Vector3 palm) Of(Animator a, bool left)
        {
            Vector3 P(string n) => a.GetBoneTransform(Enum.Parse<HumanBodyBones>((left ? "Left" : "Right") + n)).position;
            Vector3 wrist = P("Hand"), index = P("IndexProximal"), little = P("LittleProximal"), middle = P("MiddleProximal");
            Vector3 along = ((index + little) * 0.5f - wrist).normalized, palm = Vector3.Cross(index - wrist, little - wrist).normalized;
            if (!left) palm = -palm;
            return (Vector3.Lerp(wrist, middle, 0.72f), along, palm);
        }

        /// <summary>Puts the rifle into the closed right hand: the grip runs through the fist, the barrel looks the way the soldier aims.</summary>
        public static void Take(Animator a, Transform rifle, Vector3 aim)
        {
            var (at, _, palm) = Of(a, false);
            Quaternion turn = Quaternion.LookRotation(aim, Vector3.up);
            rifle.SetPositionAndRotation(at + palm * 0.030f - turn * RifleModel.Grip, turn);
        }

        /// <summary>Where the left wrist has to be: palm up under the front, fingers across it.</summary>
        public static (Vector3 at, Quaternion turn) LeftHand(Animator a, Transform rifle)
        {
            Transform hand = a.GetBoneTransform(HumanBodyBones.LeftHand);
            var (centre, along, palm) = Of(a, true);
            Vector3 fingers = (rifle.forward * 0.62f + rifle.right * 0.72f + rifle.up * 0.22f).normalized, up = Vector3.ProjectOnPlane(rifle.up + rifle.right * 0.30f, fingers).normalized;
            Quaternion move = Quaternion.LookRotation(fingers, up) * Quaternion.Inverse(Quaternion.LookRotation(along, Vector3.ProjectOnPlane(palm, along)));
            Quaternion turn = move * hand.rotation;
            Vector3 middle = rifle.TransformPoint(RifleModel.Front) - up * 0.030f;
            return (middle - move * (centre - hand.position), turn);
        }

        /// <summary>Turns shoulder and elbow so the hand arrives. The elbow stays on its side. Only for pictures and baked hands; in play Animation Rigging does it.</summary>
        public static void Reach(Transform shoulder, Transform elbow, Transform hand, Vector3 target, Quaternion turn)
        {
            float a = Vector3.Distance(shoulder.position, elbow.position), b = Vector3.Distance(elbow.position, hand.position);
            Vector3 way = target - shoulder.position; float far = Mathf.Min(way.magnitude, (a + b) * 0.995f);
            Vector3 side = Vector3.ProjectOnPlane(elbow.position - shoulder.position, way).normalized;
            float along = (a * a - b * b + far * far) / (2f * far), off = Mathf.Sqrt(Mathf.Max(0f, a * a - along * along));
            Vector3 bend = shoulder.position + way.normalized * along + side * off;
            shoulder.rotation = Quaternion.FromToRotation(elbow.position - shoulder.position, bend - shoulder.position) * shoulder.rotation;
            elbow.rotation = Quaternion.FromToRotation(hand.position - elbow.position, target - elbow.position) * elbow.rotation;
            hand.rotation = turn;
        }
    }
}
