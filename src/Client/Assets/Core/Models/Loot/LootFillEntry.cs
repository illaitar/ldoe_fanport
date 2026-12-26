// PORTED_CLASS: Assets.Core.Models.Loot.LootFillEntry
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.Loot
{
    public struct LootFillEntry
    {
        public ILootFillTarget Target;
        public IInventories Inventories;
        public LootPoolDescription Pool;
        public string ChannelTail;
        public int PlaceSeed;
        public double Quantile;

        // PORTED_RVA: 0x5cd66d4
        public LootFillEntry(ILootFillTarget target, IInventories inventories, LootPoolDescription pool, string channelTail, int placeSeed)
        {
            Target = target;
            Inventories = inventories;
            Pool = pool;
            ChannelTail = channelTail;
            PlaceSeed = placeSeed;
            Quantile = double.NaN;
        }
    }
}
