// PORTED_CLASS: LdoeClient.Senders.Chat.SendClanMessageSender
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Chat;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Chat
{
    public class SendClanMessageSender : BaseSingleChatMessageSender<ClanChatModel>
    {
        // PORTED_RVA: 0x8930d14
        public SendClanMessageSender(IUdpWrapper wrapper, IChatsModel chatsModel)
            : base(wrapper, chatsModel, chatsModel.GetClanChat())
        {
        }

        // PORTED_RVA: 0x8930df0
        protected override IMessage GetMessage(ClanChatModel chatModel, string message)
        {
            return new AddUserChatMessageToClanMessage(message);
        }

        // PORTED_RVA: 0x8930e4c
        protected override void ChatMessageAck(ClanChatModel chatModel, string message, IValue value)
        {
            chatModel.SetEndCooldownTs(value.AsLong());
        }
    }
}
