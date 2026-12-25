using System;

namespace Game.Weapons
{
    /// <summary>Rounds in the gun and in the pockets. A reload with a round in the chamber gives one more.</summary>
    public sealed class Ammo
    {
        readonly int magazine;

        public int InGun { get; private set; }
        public int Spare { get; private set; }
        public int Magazine => magazine;

        public Ammo(int magazine, int spare)
        {
            if (magazine < 1 || spare < 0) throw new ArgumentOutOfRangeException(nameof(magazine));
            this.magazine = magazine;
            InGun = magazine;
            Spare = spare;
        }

        int Full => magazine + (InGun > 0 ? 1 : 0);
        public bool CanReload => Spare > 0 && InGun < Full;

        public bool TryFire()
        {
            if (InGun == 0) return false;
            InGun--;
            return true;
        }

        public void Collect(int rounds) => Spare += rounds;

        public void Reload()
        {
            int moved = Math.Min(Full - InGun, Spare);
            InGun += moved;
            Spare -= moved;
        }
    }
}
