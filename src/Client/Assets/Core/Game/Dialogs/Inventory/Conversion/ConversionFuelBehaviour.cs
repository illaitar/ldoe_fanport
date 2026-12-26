// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.ConversionFuelBehaviour
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion
{
    public class ConversionFuelBehaviour : ConversionBehaviourBase
    {
        protected readonly FuelWorkbench _fuelWorkbench;

        // PORTED_RVA: 0x5135cfc
        public ConversionFuelBehaviour(
            GameManager manager,
            InventoryViewModel inventoryViewModel,
            ConversionContainer container,
            ConversionPanelContainer currentPanel,
            IWorkbench workbench,
            IInventory materialInventory,
            IInventoryCell resultCell,
            IInventoryCell fuelCell,
            string locationId,
            string buildingId)
            : base(manager, inventoryViewModel, container, currentPanel, workbench, materialInventory, resultCell, locationId, buildingId)
        {
            _fuelWorkbench = (FuelWorkbench)workbench;
        }

        // PORTED_RVA: 0x5135e1c
        protected override void OnUpdate()
        {
            if (CurrentPanel.ProgressBarGo != null)
            {
                CurrentPanel.ProgressBarGo.SetSafeActive(_fuelWorkbench.Progress > 0.0);
            }

            CurrentPanel.FuelBar.fillAmount = _fuelWorkbench.FuelMax > 0.0
                ? (float)(_fuelWorkbench.Fuel / _fuelWorkbench.FuelMax)
                : 0f;
        }
    }
}
