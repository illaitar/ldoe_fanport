// PORTED_CLASS: Models.Message.Friends.AddFriendRequestMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Friends
{
    public class AddFriendRequestMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _name = new StringProperty("name");
        private readonly LongProperty _index = new LongProperty("index", 0);

        // PORTED_RVA: 0x8b274e0
        public AddFriendRequestMessage(string name, long index)
            : base("add_friend_request")
        {
            AddProperties();
            _name.Value = name;
            _index.Value = index;
        }

        // PORTED_RVA: 0x8b27654
        private void AddProperties()
        {
            _data.AddProperty(_name);
            _data.AddProperty(_index);
        }
    }
}
