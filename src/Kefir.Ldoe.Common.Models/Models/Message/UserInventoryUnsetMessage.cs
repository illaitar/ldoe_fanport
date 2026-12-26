// PORTED_CLASS: Models.Message.UserInventoryUnsetMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class UserInventoryUnsetMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _inventory = new StringProperty("inventory");
        private readonly StringProperty _slot = new StringProperty("slot");

        // PORTED_RVA: 0x8b24af0
        public UserInventoryUnsetMessage(string inventory, string slot) : base("user_inventory_unset")
        {
            AddProperties();
            _inventory.Value = inventory;
            _slot.Value = slot;
        }

        // PORTED_RVA: 0x8b24c38
        private void AddProperties()
        {
            _data.AddProperty(_inventory);
            _data.AddProperty(_slot);
        }
    }
}
