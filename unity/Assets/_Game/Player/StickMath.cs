using UnityEngine;

namespace Game.Player
{
    /// <summary>Floating stick calculations, kept free of Unity components so they can be tested.</summary>
    public static class StickMath
    {
        /// <summary>Turns a thumb offset into movement of length 0 to 1, with the dead zone removed smoothly.</summary>
        public static Vector2 Evaluate(Vector2 offset, float radius, float deadZone)
        {
            float amount = offset.magnitude / radius;
            if (amount <= deadZone) return Vector2.zero;
            float scaled = Mathf.Clamp01((amount - deadZone) / (1f - deadZone));
            return offset.normalized * scaled;
        }

        /// <summary>Moves the stick base after a thumb that has gone past the edge, so turning back responds at once.</summary>
        public static Vector2 FollowOrigin(Vector2 origin, Vector2 thumb, float radius)
        {
            Vector2 offset = thumb - origin;
            float distance = offset.magnitude;
            return distance <= radius ? origin : thumb - offset / distance * radius;
        }

        /// <summary>Sprint needs the stick fully pushed and pointing within 35 degrees of straight up.</summary>
        public static bool IsSprint(Vector2 move) => move.magnitude > 0.95f && move.normalized.y > 0.819f;
    }
}
