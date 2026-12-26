// PORTED_CLASS: Models.Message.InventoryUnsetMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class InventoryUnsetMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _entity = new IntProperty("entity", 0);
        private readonly StringProperty _inventory = new StringProperty("inventory");
        private readonly StringProperty _slot = new StringProperty("slot");

        // PORTED_RVA: 0x8b1de94
        public InventoryUnsetMessage(int entity, string inventory, string slot)
            : base("inventory_unset")
        {
            AddProperties();
            _entity.Value = entity;
            _inventory.Value = inventory;
            _slot.Value = slot;
        }

        // PORTED_RVA: 0x8b1e068
        private void AddProperties()
        {
            _data.AddProperty(_entity);
            _data.AddProperty(_inventory);
            _data.AddProperty(_slot);
        }
    }
}
