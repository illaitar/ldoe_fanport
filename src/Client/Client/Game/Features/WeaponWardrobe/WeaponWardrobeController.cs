// PORTED_CLASS: Client.Game.Features.WeaponWardrobe.WeaponWardrobeController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Features.WeaponWardrobe
{
    public class WeaponWardrobeController : global::Assets.Core.Game.Battle.Builder.FurnitureStructureController
    {
        private global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeStructureContainer _container;
        private global::Assets.Core.Models.Builder.Building.ContainerFurnitureBuilding _building;

        public override string ControllerTag
        {
            // PORTED_RVA: 0x511d358
            get => GetSpecialTag();
        }

        // PORTED_RVA: 0x511d410
        protected override void OnInit()
        {
            base.OnInit();
            _container = (global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeStructureContainer)Container;
        }

        // PORTED_RVA: 0x511d35c
        private string GetSpecialTag()
        {
            if (BattleController.IsHome)
            {
                return Building.IsBroken ? "repair_furniture" : "weapon_storage";
            }

            return _building.IsBroken ? "weapon_storage" : "siege";
        }

        // PORTED_RVA: 0x511d4cc
        protected override void OnAttach()
        {
            base.OnAttach();
            _building = (global::Assets.Core.Models.Builder.Building.ContainerFurnitureBuilding)FurnitureBuilding;
            global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory = _building.Inventories.InventoryParts[0];
            inventory.StackAdded += InventoriesOnStackAdded;
            inventory.StackRemoved += InventoriesOnStackRemoved;
            UpdatePlacers();
        }

        // PORTED_RVA: 0x511db5c
        private void InventoriesOnStackRemoved(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell arg1, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack arg2)
        {
            UpdatePlacers();
        }

        // PORTED_RVA: 0x511db60
        private void InventoriesOnStackAdded(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell arg1, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack arg2)
        {
            UpdatePlacers();
        }

        // PORTED_RVA: 0x511d7b4
        private void UpdatePlacers()
        {
            global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory = _building.Inventories.InventoryParts[0];
            int tabCount = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.WardrobeTabCount;
            int tabSize = global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeInventoryUtility.GetInventorySizeForWardrobe(inventory);
            for (int i = 0; i < tabCount; i++)
            {
                global::Assets.Core.Game.Battle.Builder.WeaponStandPlacerController placer = _container.Placers[i];
                global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack weaponStack = null;
                for (int j = 0; j < tabSize; j++)
                {
                    global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = inventory.Cells[j + i * tabSize];
                    if (cell?.Stack is global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack found)
                    {
                        weaponStack = found;
                        break;
                    }
                }

                if (placer.CurrentWeaponStack?.Id != weaponStack?.Id)
                {
                    if (placer.Inited)
                    {
                        placer.Dispose();
                    }

                    if (weaponStack != null)
                    {
                        placer.Init(Manager, weaponStack);
                    }
                }
            }
        }

        // PORTED_RVA: 0x511db64
        public override void Dispose()
        {
            base.Dispose();
            StopAllCoroutines();
            if (FurnitureBuilding == null)
            {
                return;
            }

            global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory = _building.Inventories.InventoryParts[0];
            inventory.StackAdded -= InventoriesOnStackAdded;
            inventory.StackRemoved -= InventoriesOnStackRemoved;
        }

        // PORTED_RVA: 0x511ddd8
        public WeaponWardrobeController()
        {
        }
    }
}
