// PORTED_CLASS: Models.Message.UserInventoryMoveMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class UserInventoryMoveMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _inventoryFrom = new StringProperty("inventory_from");
        private readonly StringProperty _inventoryTo = new StringProperty("inventory_to");
        private readonly StringProperty _slotFrom = new StringProperty("slot_from");
        private readonly StringProperty _slotTo = new StringProperty("slot_to");
        private readonly IntProperty _amount = new IntProperty("amount", 0);

        // PORTED_RVA: 0x8b243c8
        public UserInventoryMoveMessage(string inventoryFrom, string slotFrom, string inventoryTo, string slotTo, int amount) : base("user_inventory_move")
        {
            AddProperties();
            _inventoryFrom.Value = inventoryFrom;
            _inventoryTo.Value = inventoryTo;
            _slotFrom.Value = slotFrom;
            _slotTo.Value = slotTo;
            _amount.Value = amount;
        }

        // PORTED_RVA: 0x8b24654
        private void AddProperties()
        {
            _data.AddProperty(_inventoryFrom);
            _data.AddProperty(_inventoryTo);
            _data.AddProperty(_slotFrom);
            _data.AddProperty(_slotTo);
            _data.AddProperty(_amount);
        }
    }
}
