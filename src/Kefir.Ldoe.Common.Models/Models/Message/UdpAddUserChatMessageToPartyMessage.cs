// PORTED_CLASS: Models.Message.UdpAddUserChatMessageToPartyMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Models.Message
{
    public class UdpAddUserChatMessageToPartyMessage : global::Framework.Legacy.Core.Message.Message, IMessage, IProperty, IIdentified, ITyped
    {
        private readonly StringProperty _message = new StringProperty("message");

        // PORTED_RVA: 0x8b1f43c
        public UdpAddUserChatMessageToPartyMessage(string message) : base("udp_add_user_chat_message_to_party")
        {
            AddProperties();
            _message.Value = message;
        }

        // PORTED_RVA: 0x8b1f524
        private void AddProperties()
        {
            _data.AddProperty(_message);
        }
    }
}
