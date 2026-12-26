// PORTED_CLASS: LdoeClient.Senders.Chat.SendLocalMessageSender
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Chat;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Chat
{
    public class SendLocalMessageSender : BaseSingleChatMessageSender<LocalChatModel>
    {
        // PORTED_RVA: 0x8930efc
        public SendLocalMessageSender(IUdpWrapper wrapper, IChatsModel chatsModel)
            : base(wrapper, chatsModel, chatsModel.GetLocalChat())
        {
        }

        // PORTED_RVA: 0x8930fd8
        protected override IMessage GetMessage(LocalChatModel chatModel, string message)
        {
            return new ChatMessage(message);
        }

        // PORTED_RVA: 0x8931034
        protected override void ChatMessageAck(LocalChatModel chatModel, string message, IValue value)
        {
            chatModel.AddMessage(message);
        }
    }
}
