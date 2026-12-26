// PORTED_CLASS: Models.Message.TakeFreeInventoryItemMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class TakeFreeInventoryItemMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _freeItem = new StringProperty("free_item");
        private readonly StringProperty _slot = new StringProperty("slot");
        private readonly IntProperty _amount = new IntProperty("amount", 0);

        // PORTED_RVA: 0x8b231e0
        public TakeFreeInventoryItemMessage(string freeItem, string slot, int amount) : base("take_free_inventory_item")
        {
            AddProperties();
            _freeItem.Value = freeItem;
            _slot.Value = slot;
            _amount.Value = amount;
        }

        // PORTED_RVA: 0x8b233b4
        private void AddProperties()
        {
            _data.AddProperty(_freeItem);
            _data.AddProperty(_slot);
            _data.AddProperty(_amount);
        }
    }
}
