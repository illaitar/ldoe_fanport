// PORTED_CLASS: Assets.Core.Models.Location.DamageLocationResourceRule
namespace Assets.Core.Models.Location
{
    public readonly struct DamageLocationResourceRule
    {
        // PORTED_RVA: 0x5cfbbec
        public string ResourceId { get; }

        // PORTED_RVA: 0x5cfbbf4
        public int MinCount { get; }

        // PORTED_RVA: 0x5cfbbfc
        public int MaxCount { get; }

        // PORTED_RVA: 0x5cfb83c
        public DamageLocationResourceRule(string resourceId, int minCount, int maxCount)
        {
            ResourceId = resourceId;
            MinCount = minCount;
            MaxCount = maxCount;
        }
    }
}
