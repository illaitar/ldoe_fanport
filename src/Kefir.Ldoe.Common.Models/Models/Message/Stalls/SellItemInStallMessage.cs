// PORTED_CLASS: Models.Message.Stalls.SellItemInStallMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Stalls
{
    public class SellItemInStallMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _inventorySlot = new StringProperty("inventory_slot");
        private readonly IntProperty _targetIndex = new IntProperty("target_slot", 0);
        private readonly IntProperty _amount = new IntProperty("amount", 0);
        private readonly IntProperty _price = new IntProperty("price", 0);

        // PORTED_RVA: 0x8b25ad8
        public SellItemInStallMessage(string inventorySlot, int targetIndex, int amount, int price) : base("sell_item_in_stall")
        {
            AddProperties();
            _inventorySlot.Value = inventorySlot;
            _targetIndex.Value = targetIndex;
            _amount.Value = amount;
            _price.Value = price;
        }

        // PORTED_RVA: 0x8b25d0c
        private void AddProperties()
        {
            _data.AddProperty(_inventorySlot);
            _data.AddProperty(_targetIndex);
            _data.AddProperty(_amount);
            _data.AddProperty(_price);
        }
    }
}
