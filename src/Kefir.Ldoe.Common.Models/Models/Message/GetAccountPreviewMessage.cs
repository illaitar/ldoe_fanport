// PORTED_CLASS: Models.Message.GetAccountPreviewMessage

namespace Models.Message
{
    public class GetAccountPreviewMessage : Framework.Legacy.Core.Message.Message
    {
        // PORTED_RVA: 0x8b1b708
        public GetAccountPreviewMessage()
            : base("get_account_preview")
        {
        }
    }
}
