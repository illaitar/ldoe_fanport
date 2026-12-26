// PORTED_CLASS: Assets.Core.Models.Location.DamageLocationCharacterRule
namespace Assets.Core.Models.Location
{
    public readonly struct DamageLocationCharacterRule
    {
        // PORTED_RVA: 0x5cfbbc4
        public string CharacterId { get; }

        // PORTED_RVA: 0x5cfbbcc
        public int MinCount { get; }

        // PORTED_RVA: 0x5cfbbd4
        public int MaxCount { get; }

        // PORTED_RVA: 0x5cfbbdc
        public int MinDamage { get; }

        // PORTED_RVA: 0x5cfbbe4
        public int MaxDamage { get; }

        // PORTED_RVA: 0x5cfb7fc
        public DamageLocationCharacterRule(string characterId, int minCount, int maxCount, int minDamage, int maxDamage)
        {
            CharacterId = characterId;
            MinCount = minCount;
            MaxCount = maxCount;
            MinDamage = minDamage;
            MaxDamage = maxDamage;
        }
    }
}
