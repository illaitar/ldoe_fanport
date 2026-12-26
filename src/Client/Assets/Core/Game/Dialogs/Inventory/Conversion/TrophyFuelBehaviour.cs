// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.TrophyFuelBehaviour
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion
{
    public class TrophyFuelBehaviour : ConversionFuelBehaviour
    {
        private TrophyContainer _container;
        private bool _useTimer;

        // PORTED_RVA: 0x51364d0
        public TrophyFuelBehaviour(
            GameManager manager,
            InventoryViewModel inventoryViewModel,
            TrophyContainer container,
            ConversionPanelContainer currentPanel,
            IWorkbench workbench,
            IInventory materialInventory,
            IInventoryCell resultCell,
            IInventoryCell fuelCell,
            string locationId,
            string buildingId,
            bool useTimer)
            : base(manager, inventoryViewModel, container, currentPanel, workbench, materialInventory, resultCell, fuelCell, locationId, buildingId)
        {
            _container = container;
            _useTimer = useTimer;
            _container.ProgressTextPannel.SetSafeActive(false);
        }

        // PORTED_RVA: 0x5136530
        protected override void OnUpdate()
        {
            if (!_useTimer)
            {
                return;
            }

            base.OnUpdate();
            double now = Manager.Player.TimeNow;
            double fuelMaxTs = _fuelWorkbench.GetFuelMaxTs();
            _container.TotalProgress.text = _fuelWorkbench.Working
                ? TextHelper.ParsTime(fuelMaxTs - now)
                : string.Empty;
            _container.ProgressTextPannel.SetSafeActive(_fuelWorkbench.Working);
        }
    }
}
