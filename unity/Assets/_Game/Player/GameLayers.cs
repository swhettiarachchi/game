namespace Game.Player
{
    /// <summary>Physics layers. The names are written by ProjectSetup.</summary>
    public static class GameLayers
    {
        public const int World = 0, Player = 2, Soldier = 8;
        /// <summary>Furniture and lamps inside the building. Only drawn nearby.</summary>
        public const int Indoor = 9;
        public const int WorldMask = 1 << World, SoldierMask = 1 << Soldier, PlayerMask = 1 << Player;
    }
}
