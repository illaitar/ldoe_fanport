// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.MemberClanMessageValue
using LdoeClient.Models.Chat.MessageValue.TagValues;

namespace LdoeClient.Models.Chat.MessageValue
{
    public class MemberClanMessageValue : BaseMemberMessageValue
    {
        // PORTED_RVA: 0x89dab7c
        public MemberClanMessageValue(ClanTagValue clanTagValue, string messageId, string message, long ts)
            : base(messageId, clanTagValue, message, ts, "member_clan", "clan")
        {
        }
    }
}
