namespace Game.Player
{
    /// <summary>What the player wants from the weapon this frame.</summary>
    public interface IWeaponInput
    {
        /// <summary>True while a fire button is held.</summary>
        bool Fire { get; }
        /// <summary>True only on the frame the aim button goes down.</summary>
        bool AimPressed { get; }
        /// <summary>True only on the frame the reload button goes down.</summary>
        bool ReloadPressed { get; }
        /// <summary>Number of the weapon card that was tapped this frame, or -1.</summary>
        int SwapTo => -1;
        /// <summary>True only on the frame the grenade button goes down.</summary>
        bool ThrowPressed => false;
    }
}
