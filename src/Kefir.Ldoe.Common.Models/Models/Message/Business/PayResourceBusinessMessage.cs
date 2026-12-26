// PORTED_CLASS: Models.Message.Business.PayResourceBusinessMessage

namespace Models.Message.Business
{
    public class PayResourceBusinessMessage : Framework.Legacy.Core.Message.Message
    {
        // PORTED_RVA: 0x8b28c08
        public PayResourceBusinessMessage()
            : base("pay_resource_business")
        {
        }
    }
}
