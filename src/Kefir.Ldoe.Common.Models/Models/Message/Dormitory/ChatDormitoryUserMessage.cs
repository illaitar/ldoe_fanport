// PORTED_CLASS: Models.Message.Dormitory.ChatDormitoryUserMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Dormitory
{
    public class ChatDormitoryUserMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _text = new StringProperty("text");

        // PORTED_RVA: 0x8b27f74
        public ChatDormitoryUserMessage(string text)
            : base("chat_dormitory_user")
        {
            AddProperties();
            _text.Value = text;
        }

        // PORTED_RVA: 0x8b2805c
        private void AddProperties()
        {
            _data.AddProperty(_text);
        }
    }
}
