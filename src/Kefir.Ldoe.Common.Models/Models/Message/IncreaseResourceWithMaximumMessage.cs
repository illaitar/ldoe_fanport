// PORTED_CLASS: Models.Message.IncreaseResourceWithMaximumMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class IncreaseResourceWithMaximumMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _resourceId = new StringProperty("resource");
        private readonly IntProperty _amount = new IntProperty("amount", 0);

        // PORTED_RVA: 0x8b1ce3c
        public IncreaseResourceWithMaximumMessage(string resourceId, int amount)
            : base("increase_resource_with_maximum")
        {
            AddProperties();
            _resourceId.Value = resourceId;
            _amount.Value = amount;
        }

        // PORTED_RVA: 0x8b1cfb0
        private void AddProperties()
        {
            _data.AddProperty(_resourceId);
            _data.AddProperty(_amount);
        }
    }
}
