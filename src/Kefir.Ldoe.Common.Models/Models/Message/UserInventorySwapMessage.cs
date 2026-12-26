// PORTED_CLASS: Models.Message.UserInventorySwapMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class UserInventorySwapMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _inventoryFrom = new StringProperty("inventory_from");
        private readonly StringProperty _inventoryTo = new StringProperty("inventory_to");
        private readonly StringProperty _slotFrom = new StringProperty("slot_from");
        private readonly StringProperty _slotTo = new StringProperty("slot_to");

        // PORTED_RVA: 0x8b247c8
        public UserInventorySwapMessage(string inventoryFrom, string slotFrom, string inventoryTo, string slotTo) : base("user_inventory_swap")
        {
            AddProperties();
            _inventoryFrom.Value = inventoryFrom;
            _inventoryTo.Value = inventoryTo;
            _slotFrom.Value = slotFrom;
            _slotTo.Value = slotTo;
        }

        // PORTED_RVA: 0x8b249c8
        private void AddProperties()
        {
            _data.AddProperty(_inventoryFrom);
            _data.AddProperty(_inventoryTo);
            _data.AddProperty(_slotFrom);
            _data.AddProperty(_slotTo);
        }
    }
}
