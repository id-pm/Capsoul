using System;

namespace Capsoul.Models
{
    public struct KeyInfo : IEquatable<KeyInfo>
    {
        public IntPtr Hkl;
        public uint Vk;
        public bool Shift;

        public KeyInfo(IntPtr hkl, uint vk, bool shift)
        {
            Hkl = hkl;
            Vk = vk;
            Shift = shift;
        }

        public bool Equals(KeyInfo other) => Hkl == other.Hkl && Vk == other.Vk && Shift == other.Shift;
        public override bool Equals(object obj) => obj is KeyInfo other && Equals(other);
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + Hkl.GetHashCode();
                hash = hash * 23 + Vk.GetHashCode();
                hash = hash * 23 + Shift.GetHashCode();
                return hash;
            }
        }

    }
}
