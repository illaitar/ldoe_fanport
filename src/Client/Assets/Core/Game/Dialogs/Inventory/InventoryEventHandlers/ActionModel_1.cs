// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.ActionModel`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers
{
    public class ActionModel<T>
    {
        // PORTED_RVA: 0x8488b74
        public event global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.ActionHandler<T> Action;

        // PORTED_RVA: 0x8488cd4
        public void CallAction(T item)
        {
            Action?.Invoke(item);
        }

        // PORTED_RVA: 0x8488cf0
        public ActionModel()
        {
        }
    }
}
