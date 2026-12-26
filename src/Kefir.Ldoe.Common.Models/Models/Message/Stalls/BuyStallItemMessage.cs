// PORTED_CLASS: Models.Message.Stalls.BuyStallItemMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Stalls
{
    public class BuyStallItemMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _stall = new StringProperty("stall");
        private readonly StringProperty _slot = new StringProperty("slot");

        // PORTED_RVA: 0x8b250f4
        public BuyStallItemMessage(string stall, string slot) : base("buy_stall_item")
        {
            AddProperties();
            _stall.Value = stall;
            _slot.Value = slot;
        }

        // PORTED_RVA: 0x8b2523c
        private void AddProperties()
        {
            _data.AddProperty(_stall);
            _data.AddProperty(_slot);
        }
    }
}
