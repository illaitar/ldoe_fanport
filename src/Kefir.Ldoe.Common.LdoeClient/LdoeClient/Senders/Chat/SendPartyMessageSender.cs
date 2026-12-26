// PORTED_CLASS: LdoeClient.Senders.Chat.SendPartyMessageSender
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Chat;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Chat
{
    public class SendPartyMessageSender : BaseSingleChatMessageSender<PartyChatModel>
    {
        // PORTED_RVA: 0x8931050
        public SendPartyMessageSender(IUdpWrapper wrapper, IChatsModel chatsModel)
            : base(wrapper, chatsModel, chatsModel.GetPartyChat())
        {
        }

        // PORTED_RVA: 0x893112c
        protected override IMessage GetMessage(PartyChatModel chatModel, string message)
        {
            return new UdpAddUserChatMessageToPartyMessage(message);
        }

        // PORTED_RVA: 0x8931188
        protected override void ChatMessageAck(PartyChatModel chatModel, string message, IValue value)
        {
            chatModel.SetEndCooldownTs(value.AsLong());
        }
    }
}
