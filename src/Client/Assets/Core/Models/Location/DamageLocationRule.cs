// PORTED_CLASS: Assets.Core.Models.Location.DamageLocationRule
using System;

namespace Assets.Core.Models.Location
{
    public sealed class DamageLocationRule
    {
        // PORTED_RVA: 0x5cfbbac
        public int Weight { get; }

        // PORTED_RVA: 0x5cfbbb4
        public DamageLocationCharacterRule[] Characters { get; }

        // PORTED_RVA: 0x5cfbbbc
        public DamageLocationResourceRule[] Resources { get; }

        // PORTED_RVA: 0x5cfb868
        public DamageLocationRule(int weight, DamageLocationCharacterRule[] characters, DamageLocationResourceRule[] resources)
        {
            Weight = weight;
            Characters = characters ?? Array.Empty<DamageLocationCharacterRule>();
            Resources = resources ?? Array.Empty<DamageLocationResourceRule>();
        }
    }
}
