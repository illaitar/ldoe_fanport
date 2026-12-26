// PORTED_CLASS: LdoeClient.Senders.Chat.DormitoryChatMessageSender
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Chat;
using LdoeClient.Network;
using Models.Message.Dormitory;

namespace LdoeClient.Senders.Chat
{
    public class DormitoryChatMessageSender : BaseSingleChatMessageSender<DormitoryChatModel>
    {
        // PORTED_RVA: 0x8930944
        public DormitoryChatMessageSender(IUdpWrapper wrapper, IChatsModel chatsModel)
            : base(wrapper, chatsModel, chatsModel.GetDormitoryChat())
        {
        }

        // PORTED_RVA: 0x8930a20
        protected override IMessage GetMessage(DormitoryChatModel chatModel, string message)
        {
            return new ChatDormitoryUserMessage(message);
        }

        // PORTED_RVA: 0x8930a7c
        protected override void ChatMessageAck(DormitoryChatModel chatModel, string message, IValue value)
        {
            chatModel.SetEndCooldownTs(value.AsLong());
        }
    }
}
