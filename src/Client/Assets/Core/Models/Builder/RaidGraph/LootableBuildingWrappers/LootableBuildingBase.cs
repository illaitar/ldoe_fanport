// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.LootableBuildingBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers
{
    public abstract class LootableBuildingBase : global::Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.ILootableBuilding
    {
        private readonly global::Assets.Core.Models.Builder.Building.IFurnitureBuilding _furnitureBuilding;

        public abstract global::Assets.Core.Models.InventoryModels.IInventories LootableInventories { get; }

        public global::Assets.Core.Models.Builder.Building.IFurnitureBuilding FurnitureBuilding
        {
            // PORTED_RVA: 0x5ed6464
            get => _furnitureBuilding;
        }

        public virtual bool CanLoot
        {
            // PORTED_RVA: 0x5ed646c
            get => true;
        }

        // PORTED_RVA: 0x5ed634c
        protected LootableBuildingBase(global::Assets.Core.Models.Builder.Building.IFurnitureBuilding furnitureBuilding)
        {
            _furnitureBuilding = furnitureBuilding;
        }
    }
}
