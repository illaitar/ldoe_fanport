// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.CatStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class CatStackController : global::Assets.Core.Game.Dialogs.Inventory.StackControllers.StackControllerBase<global::Assets.Core.Models.InventoryModels.InventoryStack.CatInventoryStackBase>
    {
        // PORTED_RVA: 0x50995c8
        public CatStackController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer container, global::Assets.Core.Models.InventoryModels.InventoryStack.CatInventoryStackBase stack)
            : base(manager, inventoryViewModel, container, stack)
        {
        }

        // PORTED_RVA: 0x5099640
        public override void Activate()
        {
            base.Activate();
            if (Container.CountLabel != null)
            {
                Container.CountLabel.enabled = false;
            }
            UpdateView();
        }

        // PORTED_RVA: 0x50996f4
        private void UpdateView()
        {
            Container.NameLabel.text = Stack.Name;
            Container.CatsRank.SetText(global::Utils.TextHelper.ArabicToRoman(Manager.References.CatsDescription.CalculateRankFromExperience(Stack.Experience)));
        }
    }
}
