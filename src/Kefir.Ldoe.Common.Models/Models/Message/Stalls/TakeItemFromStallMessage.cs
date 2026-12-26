// PORTED_CLASS: Models.Message.Stalls.TakeItemFromStallMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Stalls
{
    public class TakeItemFromStallMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _fromSlot = new StringProperty("from_slot");
        private readonly StringProperty _toSlot = new StringProperty("to_slot");

        // PORTED_RVA: 0x8b25fa8
        public TakeItemFromStallMessage(string fromSlot, string toSlot) : base("take_item_from_stall")
        {
            AddProperties();
            _fromSlot.Value = fromSlot;
            _toSlot.Value = toSlot;
        }

        // PORTED_RVA: 0x8b260f0
        private void AddProperties()
        {
            _data.AddProperty(_fromSlot);
            _data.AddProperty(_toSlot);
        }
    }
}
