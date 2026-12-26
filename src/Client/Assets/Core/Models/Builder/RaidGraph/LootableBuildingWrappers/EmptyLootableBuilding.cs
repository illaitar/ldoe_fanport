// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.EmptyLootableBuilding
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers
{
    public class EmptyLootableBuilding : global::Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.LootableBuildingBase
    {
        private global::Assets.Core.Models.InventoryModels.Inventories _emptyInventories;

        public override global::Assets.Core.Models.InventoryModels.IInventories LootableInventories
        {
            // PORTED_RVA: 0x5ed6454
            get => _emptyInventories;
        }

        public override bool CanLoot
        {
            // PORTED_RVA: 0x5ed645c
            get => false;
        }

        // PORTED_RVA: 0x5ed637c
        public EmptyLootableBuilding(global::Assets.Core.Models.Builder.Building.IBuilding building)
            : base(null)
        {
            _emptyInventories = new global::Assets.Core.Models.InventoryModels.Inventories(building, false, new global::System.Collections.Generic.Dictionary<string, object>());
        }
    }
}
