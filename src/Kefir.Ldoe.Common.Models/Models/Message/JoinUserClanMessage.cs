// PORTED_CLASS: Models.Message.JoinUserClanMessage

namespace Models.Message
{
    public class JoinUserClanMessage : ClanRequestByNameMessage
    {
        // PORTED_RVA: 0x8b1e9f0
        public JoinUserClanMessage(string name)
            : base("join_user_clan", name)
        {
        }
    }
}
