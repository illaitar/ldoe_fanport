// PORTED_CLASS: Models.Message.Business.PayItemBusinessMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Business
{
    public class PayItemBusinessMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _item = new StringProperty("item");

        // PORTED_RVA: 0x8b28aa8
        public PayItemBusinessMessage(string item)
            : base("pay_item_business")
        {
            AddProperties();
            _item.Value = item;
        }

        // PORTED_RVA: 0x8b28b90
        private void AddProperties()
        {
            _data.AddProperty(_item);
        }
    }
}
