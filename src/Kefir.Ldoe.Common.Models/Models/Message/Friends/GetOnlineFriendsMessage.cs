// PORTED_CLASS: Models.Message.Friends.GetOnlineFriendsMessage

namespace Models.Message.Friends
{
    public class GetOnlineFriendsMessage : Framework.Legacy.Core.Message.Message
    {
        // PORTED_RVA: 0x8b27a78
        public GetOnlineFriendsMessage()
            : base("get_online_friends")
        {
        }
    }
}
