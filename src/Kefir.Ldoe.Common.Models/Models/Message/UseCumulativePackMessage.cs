// PORTED_CLASS: Models.Message.UseCumulativePackMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class UseCumulativePackMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _item = new StringProperty("item");

        // PORTED_RVA: 0x8b23d70
        public UseCumulativePackMessage(string item) : base("use_cumulative_pack")
        {
            AddProperties();
            _item.Value = item;
        }

        // PORTED_RVA: 0x8b23e58
        private void AddProperties()
        {
            _data.AddProperty(_item);
        }
    }
}
