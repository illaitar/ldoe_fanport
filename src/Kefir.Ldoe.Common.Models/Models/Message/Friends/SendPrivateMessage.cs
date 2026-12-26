// PORTED_CLASS: Models.Message.Friends.SendPrivateMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Friends
{
    public class SendPrivateMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _index = new StringProperty("index");
        private readonly StringProperty _text = new StringProperty("text");

        // PORTED_RVA: 0x8b27c24
        public SendPrivateMessage(string index, string text)
            : base("send_private")
        {
            AddProperties();
            _index.Value = index;
            _text.Value = text;
        }

        // PORTED_RVA: 0x8b27d6c
        private void AddProperties()
        {
            _data.AddProperty(_index);
            _data.AddProperty(_text);
        }
    }
}
