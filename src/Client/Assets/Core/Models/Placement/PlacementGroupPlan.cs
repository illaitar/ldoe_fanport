// PORTED_CLASS: Assets.Core.Models.Placement.PlacementGroupPlan
namespace Assets.Core.Models.Placement
{
    public readonly struct PlacementGroupPlan
    {
        public int GuaranteedCount { get; }
        public int RolledCount { get; }
        public int PoolsFrom { get; }
        public int PoolsCount { get; }
        public int PlacesFrom { get; }
        public int PlacesCount { get; }
        public int Seed { get; }

        // PORTED_RVA: 0x5caa4fc
        public PlacementGroupPlan(int guaranteedCount, int rolledCount, int poolsFrom, int poolsCount, int placesFrom, int placesCount, int seed)
        {
            GuaranteedCount = guaranteedCount;
            RolledCount = rolledCount;
            PoolsFrom = poolsFrom;
            PoolsCount = poolsCount;
            PlacesFrom = placesFrom;
            PlacesCount = placesCount;
            Seed = seed;
        }
    }
}
