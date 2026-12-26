// PORTED_CLASS: Models.Message.InventoryMoveMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class InventoryMoveMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _entityFrom = new IntProperty("entity_from", 0);
        private readonly IntProperty _entityTo = new IntProperty("entity_to", 0);
        private readonly StringProperty _inventoryFrom = new StringProperty("inventory_from");
        private readonly StringProperty _inventoryTo = new StringProperty("inventory_to");
        private readonly StringProperty _slotFrom = new StringProperty("slot_from");
        private readonly StringProperty _slotTo = new StringProperty("slot_to");
        private readonly IntProperty _amount = new IntProperty("amount", 0);

        // PORTED_RVA: 0x8b1d074
        public InventoryMoveMessage(int entityFrom, string inventoryFrom, string slotFrom, int entityTo, string inventoryTo, string slotTo, int amount)
            : base("inventory_move")
        {
            AddProperties();
            _entityFrom.Value = entityFrom;
            _entityTo.Value = entityTo;
            _inventoryFrom.Value = inventoryFrom;
            _inventoryTo.Value = inventoryTo;
            _slotFrom.Value = slotFrom;
            _slotTo.Value = slotTo;
            _amount.Value = amount;
        }

        // PORTED_RVA: 0x8b1d3b0
        private void AddProperties()
        {
            _data.AddProperty(_entityFrom);
            _data.AddProperty(_entityTo);
            _data.AddProperty(_inventoryFrom);
            _data.AddProperty(_inventoryTo);
            _data.AddProperty(_slotFrom);
            _data.AddProperty(_slotTo);
            _data.AddProperty(_amount);
        }
    }
}
