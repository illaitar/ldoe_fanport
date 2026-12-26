// PORTED_CLASS: Models.Message.Friends.ApproveFriendRequestMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Friends
{
    public class ApproveFriendRequestMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _index = new StringProperty("index");

        // PORTED_RVA: 0x8b27718
        public ApproveFriendRequestMessage(string index)
            : base("approve_friend_request")
        {
            AddProperties();
            _index.Value = index;
        }

        // PORTED_RVA: 0x8b27800
        private void AddProperties()
        {
            _data.AddProperty(_index);
        }
    }
}
