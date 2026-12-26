// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.CoopPartyMessageValue
using LdoeClient.Models.Chat.MessageValue.TagValues;

namespace LdoeClient.Models.Chat.MessageValue
{
    public class CoopPartyMessageValue : BaseMemberMessageValue
    {
        // PORTED_RVA: 0x89dd804
        public CoopPartyMessageValue(TagValue tag, string messageId, string message, long ts)
            : base(messageId, tag, message, ts, "member_coop_party", "coop_party")
        {
        }
    }
}
