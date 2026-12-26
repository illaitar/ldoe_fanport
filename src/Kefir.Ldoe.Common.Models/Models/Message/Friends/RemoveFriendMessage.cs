// PORTED_CLASS: Models.Message.Friends.RemoveFriendMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Friends
{
    public class RemoveFriendMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _index = new StringProperty("index");

        // PORTED_RVA: 0x8b27ac4
        public RemoveFriendMessage(string index)
            : base("remove_friend")
        {
            AddProperties();
            _index.Value = index;
        }

        // PORTED_RVA: 0x8b27bac
        private void AddProperties()
        {
            _data.AddProperty(_index);
        }
    }
}
