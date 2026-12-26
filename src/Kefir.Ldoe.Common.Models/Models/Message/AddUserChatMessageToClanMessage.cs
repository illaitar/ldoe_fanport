// PORTED_CLASS: Models.Message.AddUserChatMessageToClanMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class AddUserChatMessageToClanMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _message = new StringProperty("message");

        // PORTED_RVA: 0x8b179a0
        public AddUserChatMessageToClanMessage(string message)
            : base("add_user_chat_message_to_clan")
        {
            AddProperties();
            _message.Value = message;
        }

        // PORTED_RVA: 0x8b17a88
        private void AddProperties()
        {
            _data.AddProperty(_message);
        }
    }
}
