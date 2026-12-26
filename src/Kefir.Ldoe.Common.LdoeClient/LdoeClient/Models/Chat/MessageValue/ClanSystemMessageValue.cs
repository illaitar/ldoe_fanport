// PORTED_CLASS: LdoeClient.Models.Chat.MessageValue.ClanSystemMessageValue
namespace LdoeClient.Models.Chat.MessageValue
{
    public class ClanSystemMessageValue : BaseSystemMessageValue
    {
        private readonly string _memberName;

        // PORTED_RVA: 0x89e1fe8
        public string MemberName => _memberName;

        // PORTED_RVA: 0x89d56e4
        public ClanSystemMessageValue(string memberName, string messageTerm, long ts)
            : base(messageTerm, ts, "clan_warning", "warning")
        {
            _memberName = memberName;
        }
    }
}
