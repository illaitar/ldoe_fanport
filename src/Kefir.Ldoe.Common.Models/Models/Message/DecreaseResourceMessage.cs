// PORTED_CLASS: Models.Message.DecreaseResourceMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class DecreaseResourceMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _resourceId = new StringProperty("resource");
        private readonly IntProperty _amount = new IntProperty("amount", 0);

        // PORTED_RVA: 0x8b1b124
        public DecreaseResourceMessage(string resourcePair, int amount)
            : base("decrease_resource")
        {
            AddProperties();
            _resourceId.Value = resourcePair;
            _amount.Value = amount;
        }

        // PORTED_RVA: 0x8b1b298
        private void AddProperties()
        {
            _data.AddProperty(_resourceId);
            _data.AddProperty(_amount);
        }
    }
}
