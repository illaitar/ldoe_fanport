// PORTED_CLASS: Models.Message.Furniture.BuyBuilderShopSlotMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Furniture
{
    public class BuyBuilderShopSlotMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _slot = new StringProperty("slot");
        private readonly LongProperty _ts = new LongProperty("ts", 0);

        // PORTED_RVA: 0x8b270fc
        public BuyBuilderShopSlotMessage(string slot, long ts)
            : base("buy_builder_shop_slot")
        {
            AddProperties();
            _slot.Value = slot;
            _ts.Value = ts;
        }

        // PORTED_RVA: 0x8b27270
        private void AddProperties()
        {
            _data.AddProperty(_slot);
            _data.AddProperty(_ts);
        }
    }
}
