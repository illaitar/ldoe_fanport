// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.PetLocationItemChestController
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class PetLocationItemChestController : global::Assets.Core.Game.Battle.Location.Generation.PetLocationChestController
    {
        public string ItemStackId;

        // PORTED_RVA: 0x4ad6e18
        public override void Init(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer container, global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Manager.IViewContext viewContext)
        {
            base.Init(container, locationObject, context, viewContext);
            LootModel.Inventories.InventoryChanged += OnInventoryChanged;
            UpdateItem();
        }

        // PORTED_RVA: 0x4ad6f6c
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return base.CheckUse(model) && !LootModel.Inventories.IsEmpty();
        }

        // PORTED_RVA: 0x4ad7038
        private void OnInventoryChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            UpdateItem();
        }

        // PORTED_RVA: 0x4ad6f3c
        private void UpdateItem()
        {
            Container.ClosedGo.SetSafeActive(CheckItem());
        }

        // PORTED_RVA: 0x4ad703c
        private bool CheckItem()
        {
            foreach (IInventory inventoryPart in LootModel.Inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventoryPart.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.Id == ItemStackId)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4ad7544
        public override void UpdateViewStateByLockCount(bool isInstant)
        {
        }

        // PORTED_RVA: 0x4ad7548
        public override void Dispose()
        {
            base.Dispose();
            LootModel.Inventories.InventoryChanged -= OnInventoryChanged;
        }

        // PORTED_RVA: 0x4ad7644
        public PetLocationItemChestController()
        {
        }
    }
}
