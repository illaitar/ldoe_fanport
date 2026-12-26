// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.CoopPartySystemMessageValue
using LdoeClient.Models.Chat.MessageValue.TagValues;

namespace LdoeClient.Models.Chat.MessageValue
{
    public class CoopPartySystemMessageValue : BaseMemberMessageValue
    {
        // PORTED_RVA: 0x89e1ff0
        public string AffectedUserName { get; }

        // PORTED_RVA: 0x89dd8a8
        public CoopPartySystemMessageValue(TagValue tag, string messageId, string message, string affectedUserName, long ts)
            : base(messageId, tag, message, ts, "member_coop_party_system", "coop_party_system")
        {
            AffectedUserName = affectedUserName;
        }
    }
}
