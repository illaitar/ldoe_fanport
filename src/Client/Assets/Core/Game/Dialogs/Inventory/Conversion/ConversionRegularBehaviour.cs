// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.ConversionRegularBehaviour
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion
{
    public class ConversionRegularBehaviour : ConversionBehaviourBase
    {
        // PORTED_RVA: 0x51364bc
        public ConversionRegularBehaviour(
            GameManager manager,
            InventoryViewModel inventoryViewModel,
            ConversionContainer container,
            ConversionPanelContainer currentPanel,
            IWorkbench workbench,
            IInventory materialInventory,
            IInventoryCell resultCell,
            string locationId,
            string buildingId)
            : base(manager, inventoryViewModel, container, currentPanel, workbench, materialInventory, resultCell, locationId, buildingId)
        {
        }

        // PORTED_RVA: 0x51364cc
        protected override void OnUpdate()
        {
        }
    }
}
