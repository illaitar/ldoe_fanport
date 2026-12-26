// PORTED_CLASS: Models.Message.RequestUserClanMessage

namespace Models.Message
{
    public class RequestUserClanMessage : ClanRequestByNameMessage
    {
        // PORTED_RVA: 0x8b20c98
        public RequestUserClanMessage(string name)
            : base("request_user_clan", name)
        {
        }
    }
}
