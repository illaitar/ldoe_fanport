// PORTED_CLASS: Assets.Core.Models.Pools.PoolWeight
namespace Assets.Core.Models.Pools
{
    public readonly struct PoolWeight
    {
        // PORTED_RVA: 0x5c94354
        public string Id { get; }

        // PORTED_RVA: 0x5c9435c
        public float Weight { get; }

        // PORTED_RVA: 0x5c94364
        public PoolWeight(string id, float weight)
        {
            Id = id;
            Weight = weight;
        }
    }
}
