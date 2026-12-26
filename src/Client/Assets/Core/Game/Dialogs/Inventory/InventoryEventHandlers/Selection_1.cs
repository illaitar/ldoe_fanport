// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers
{
    public class Selection<T>
    {
        private T _item;

        // PORTED_RVA: 0x7a80b60
        public event global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.SelectedHandler<T> Selected;

        public T Item
        {
            // PORTED_RVA: 0x7a80cc0
            get => _item;
            // PORTED_RVA: 0x7a80cc8
            set
            {
                T oldItem = _item;
                _item = value;
                Selected?.Invoke(this, oldItem, _item);
            }
        }

        // PORTED_RVA: 0x7a80d00
        private void CallSelected(T oldItem)
        {
            Selected?.Invoke(this, oldItem, _item);
        }

        // PORTED_RVA: 0x7a80d2c
        public Selection()
        {
        }
    }
}
