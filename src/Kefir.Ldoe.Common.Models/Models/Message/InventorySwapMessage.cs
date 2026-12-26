// PORTED_CLASS: Models.Message.InventorySwapMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class InventorySwapMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _entityFrom = new IntProperty("entity_from", 0);
        private readonly IntProperty _entityTo = new IntProperty("entity_to", 0);
        private readonly StringProperty _inventoryFrom = new StringProperty("inventory_from");
        private readonly StringProperty _inventoryTo = new StringProperty("inventory_to");
        private readonly StringProperty _slotFrom = new StringProperty("slot_from");
        private readonly StringProperty _slotTo = new StringProperty("slot_to");

        // PORTED_RVA: 0x8b1d7cc
        public InventorySwapMessage(int entityFrom, string inventoryFrom, string slotFrom, int entityTo, string inventoryTo, string slotTo)
            : base("inventory_swap")
        {
            AddProperties();
            _entityFrom.Value = entityFrom;
            _entityTo.Value = entityTo;
            _inventoryFrom.Value = inventoryFrom;
            _inventoryTo.Value = inventoryTo;
            _slotFrom.Value = slotFrom;
            _slotTo.Value = slotTo;
        }

        // PORTED_RVA: 0x8b1dab0
        private void AddProperties()
        {
            _data.AddProperty(_entityFrom);
            _data.AddProperty(_entityTo);
            _data.AddProperty(_inventoryFrom);
            _data.AddProperty(_inventoryTo);
            _data.AddProperty(_slotFrom);
            _data.AddProperty(_slotTo);
        }
    }
}
