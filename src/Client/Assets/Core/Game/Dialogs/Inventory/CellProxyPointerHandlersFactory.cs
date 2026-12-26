// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CellProxyPointerHandlersFactory
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public static class CellProxyPointerHandlersFactory
    {
        // PORTED_RVA: 0x5057404
        public static ICellProxyPointerEventsHandlerVariant GetPointerEventsHandler(GameManager manager, IInventoryCell inventoryCell, InventoryCellController cellController, InventoryCellContainer container, InventoryViewModel inventoryViewModel)
        {
            if (Platform.CurrentLdoePlatform == LdoePlatform.Pc)
            {
                return new CellProxyPointerEventsHandlerPc(manager, inventoryCell, cellController, container, inventoryViewModel);
            }

            return new CellProxyPointerEventsHandlerMobile(manager, inventoryCell, cellController, container, inventoryViewModel);
        }
    }
}
