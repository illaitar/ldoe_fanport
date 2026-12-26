// PORTED_CLASS: Models.Message.Stalls.ChangeStallLikeMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Stalls
{
    public class ChangeStallLikeMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _stall = new StringProperty("stall");

        // PORTED_RVA: 0x8b252f4
        public ChangeStallLikeMessage(string stall) : base("change_stall_like")
        {
            AddProperties();
            _stall.Value = stall;
        }

        // PORTED_RVA: 0x8b253dc
        private void AddProperties()
        {
            _data.AddProperty(_stall);
        }
    }
}
