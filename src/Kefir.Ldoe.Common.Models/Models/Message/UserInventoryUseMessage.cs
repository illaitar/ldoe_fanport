// PORTED_CLASS: Models.Message.UserInventoryUseMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class UserInventoryUseMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _inventory = new StringProperty("inventory");
        private readonly StringProperty _slot = new StringProperty("slot");

        // PORTED_RVA: 0x8b24cf0
        public UserInventoryUseMessage(string inventory, string slot) : base("user_inventory_use")
        {
            AddProperties();
            _inventory.Value = inventory;
            _slot.Value = slot;
        }

        // PORTED_RVA: 0x8b24e38
        private void AddProperties()
        {
            _data.AddProperty(_inventory);
            _data.AddProperty(_slot);
        }
    }
}
