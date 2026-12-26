// PORTED_CLASS: Models.Message.InventoryTakeAllMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class InventoryTakeAllMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _entityFrom = new IntProperty("entity_from", 0);
        private readonly StringProperty _inventoryFrom = new StringProperty("inventory_from");

        // PORTED_RVA: 0x8b1dc5c
        public InventoryTakeAllMessage(int entityFrom, string inventoryFrom)
            : base("inventory_take_all")
        {
            AddProperties();
            _entityFrom.Value = entityFrom;
            _inventoryFrom.Value = inventoryFrom;
        }

        // PORTED_RVA: 0x8b1ddd0
        private void AddProperties()
        {
            _data.AddProperty(_entityFrom);
            _data.AddProperty(_inventoryFrom);
        }
    }
}
