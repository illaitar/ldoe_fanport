// PORTED_CLASS: Client.Game.Features.WeaponWardrobe.WeaponWardrobeReplacerBuildingUpgraderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Features.WeaponWardrobe
{
    public sealed class WeaponWardrobeReplacerBuildingUpgraderDescription : global::Client.Models.Builder.Building.UpgradeResolvers.ChestReplacerBuildingUpgraderDescription
    {
        // PORTED_RVA: 0x511dde0
        public WeaponWardrobeReplacerBuildingUpgraderDescription(string id, global::System.Collections.Generic.IDictionary<string, object> node)
            : base(id, node)
        {
        }

        // PORTED_RVA: 0x511dde8
        protected override void ReplaceInventory(global::Assets.Core.Models.Builder.Building.IBuilding oldBuilding, global::Assets.Core.Models.Builder.Building.IFurnitureBuilding newBuilding)
        {
            global::Assets.Core.Models.InventoryModels.IInventories oldInventories = oldBuilding.GetProperty<global::Assets.Core.Models.InventoryModels.IInventories>("inventories");
            global::Assets.Core.Models.InventoryModels.IInventories newInventories = newBuilding.GetProperty<global::Assets.Core.Models.InventoryModels.IInventories>("inventories");
            global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.CopyStacksByTabs(newInventories, oldInventories);
        }
    }
}
