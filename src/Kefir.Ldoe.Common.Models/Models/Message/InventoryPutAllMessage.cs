// PORTED_CLASS: Models.Message.InventoryPutAllMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class InventoryPutAllMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _entityTo = new IntProperty("entity_to", 0);
        private readonly StringProperty _inventoryTo = new StringProperty("inventory_to");

        // PORTED_RVA: 0x8b1d594
        public InventoryPutAllMessage(int entityTo, string inventoryTo)
            : base("inventory_put_all")
        {
            AddProperties();
            _entityTo.Value = entityTo;
            _inventoryTo.Value = inventoryTo;
        }

        // PORTED_RVA: 0x8b1d708
        private void AddProperties()
        {
            _data.AddProperty(_entityTo);
            _data.AddProperty(_inventoryTo);
        }
    }
}
