// PORTED_CLASS: Assets.Core.Models.Location.SeedHash
namespace Assets.Core.Models.Location
{
    public static class SeedHash
    {
        private const uint _offsetBasis = 2166136261U;
        private const uint _prime = 16777619U;
        private const uint _mixPrimeFirst = 2246822507U;
        private const uint _mixPrimeSecond = 3266489909U;

        // PORTED_RVA: 0x5d1368c
        public static int Of(string value, int salt)
        {
            return Salted(Fold(_offsetBasis, value), salt);
        }

        // PORTED_RVA: 0x5d13790
        public static int Of(string value, string tail, int salt)
        {
            return Salted(Fold(Fold(_offsetBasis, value), tail), salt);
        }

        // PORTED_RVA: 0x5d137fc
        public static int OfPlace(string channel, int locationSeed, int x, int z)
        {
            return Salted(Fold(_offsetBasis, channel), locationSeed ^ (x << 16) ^ z);
        }

        // PORTED_RVA: 0x5d1385c
        public static int OfPlace(string channel, string channelTail, int locationSeed, int x, int z)
        {
            return Salted(Fold(Fold(_offsetBasis, channel), channelTail), locationSeed ^ (x << 16) ^ z);
        }

        // PORTED_RVA: 0x5d13868
        public static float Unit(string value, int salt)
        {
            return Of(value, salt) / 2147483648f;
        }

        // PORTED_RVA: 0x5d138c4
        public static float Unit(string value, string tail, int salt)
        {
            return Of(value, tail, salt) / 2147483648f;
        }

        // PORTED_RVA: 0x5d136e4
        private static uint Fold(uint hash, string value)
        {
            if (value != null)
            {
                for (int i = 0; i < value.Length; i++)
                {
                    hash = (hash ^ value[i]) * _prime;
                }
            }
            return hash;
        }

        // PORTED_RVA: 0x5d13754
        private static int Salted(uint hash, int salt)
        {
            return (int)(Avalanche((hash ^ (uint)salt) * _prime) & 0x7FFFFFFFU);
        }

        // PORTED_RVA: 0x5d138d8
        private static uint Avalanche(uint hash)
        {
            hash ^= hash >> 16;
            hash *= _mixPrimeFirst;
            hash ^= hash >> 13;
            hash *= _mixPrimeSecond;
            hash ^= hash >> 16;
            return hash;
        }
    }
}
