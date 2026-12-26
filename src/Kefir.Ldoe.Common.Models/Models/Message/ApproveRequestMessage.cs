// PORTED_CLASS: Models.Message.ApproveRequestMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class ApproveRequestMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _target = new StringProperty("target");

        // PORTED_RVA: 0x8b18334
        public ApproveRequestMessage(string target)
            : base("approve_request")
        {
            AddProperties();
            _target.Value = target;
        }

        // PORTED_RVA: 0x8b1841c
        private void AddProperties()
        {
            _data.AddProperty(_target);
        }
    }
}
