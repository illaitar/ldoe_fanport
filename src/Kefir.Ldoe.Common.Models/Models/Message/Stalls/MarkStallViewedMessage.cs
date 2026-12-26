// PORTED_CLASS: Models.Message.Stalls.MarkStallViewedMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Stalls
{
    public class MarkStallViewedMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _stall = new StringProperty("stall");

        // PORTED_RVA: 0x8b25978
        public MarkStallViewedMessage(string stall) : base("mark_stall_viewed")
        {
            AddProperties();
            _stall.Value = stall;
        }

        // PORTED_RVA: 0x8b25a60
        private void AddProperties()
        {
            _data.AddProperty(_stall);
        }
    }
}
