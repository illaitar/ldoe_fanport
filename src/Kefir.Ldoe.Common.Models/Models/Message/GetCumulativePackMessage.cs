// PORTED_CLASS: Models.Message.GetCumulativePackMessage

namespace Models.Message
{
    public class GetCumulativePackMessage : Framework.Legacy.Core.Message.Message
    {
        // PORTED_RVA: 0x8b1b754
        public GetCumulativePackMessage()
            : base("get_cumulative_pack")
        {
        }
    }
}
