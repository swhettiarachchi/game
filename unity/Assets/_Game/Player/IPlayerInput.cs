using UnityEngine;

namespace Game.Player
{
    /// <summary>What the player wants this frame. Movement code never reads touches or keys itself.</summary>
    public interface IPlayerInput
    {
        /// <summary>X is right, Y is forward. Length 0 to 1.</summary>
        Vector2 Move { get; }
        /// <summary>Turn this frame in degrees. X is right, Y is up.</summary>
        Vector2 LookDegrees { get; }
        bool Sprint { get; }
        /// <summary>True only on the frame the crouch button goes down.</summary>
        bool CrouchPressed { get; }
        /// <summary>True only on the frame the jump button goes down.</summary>
        bool JumpPressed => false;
    }
}
