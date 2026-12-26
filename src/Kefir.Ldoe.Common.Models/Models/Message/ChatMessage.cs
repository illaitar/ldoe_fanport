// PORTED_CLASS: Models.Message.ChatMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class ChatMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _text = new StringProperty("text");

        // PORTED_RVA: 0x8b19fb8
        public ChatMessage(string text)
            : base("chat")
        {
            AddProperties();
            _text.Value = text;
        }

        // PORTED_RVA: 0x8b1a0a0
        private void AddProperties()
        {
            _data.AddProperty(_text);
        }
    }
}
