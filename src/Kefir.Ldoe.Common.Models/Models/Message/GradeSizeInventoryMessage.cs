// PORTED_CLASS: Models.Message.GradeSizeInventoryMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class GradeSizeInventoryMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _target = new IntProperty("target", 0);
        private readonly StringProperty _inventory = new StringProperty("inventory");

        // PORTED_RVA: 0x8b1ca00
        public GradeSizeInventoryMessage(int target, string inventory)
            : base("grade_size_inventory")
        {
            AddProperties();
            _target.Value = target;
            _inventory.Value = inventory;
        }

        // PORTED_RVA: 0x8b1cb74
        private void AddProperties()
        {
            _data.AddProperty(_target);
            _data.AddProperty(_inventory);
        }
    }
}
