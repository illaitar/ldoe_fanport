// PORTED_CLASS: LdoeClient.Senders.Chat.QuickRatingsChatMessageSender
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Chat;
using LdoeClient.Network;
using Models.Message.QuickRating;

namespace LdoeClient.Senders.Chat
{
    public class QuickRatingsChatMessageSender : BaseSingleChatMessageSender<QuickRatingChatModel>
    {
        // PORTED_RVA: 0x8930b2c
        public QuickRatingsChatMessageSender(IUdpWrapper wrapper, IChatsModel chatsModel)
            : base(wrapper, chatsModel, chatsModel.GetQuickRatingChat())
        {
        }

        // PORTED_RVA: 0x8930c08
        protected override IMessage GetMessage(QuickRatingChatModel chatModel, string message)
        {
            return new QuickRatingGroupChatUserMessage(message);
        }

        // PORTED_RVA: 0x8930c64
        protected override void ChatMessageAck(QuickRatingChatModel chatModel, string message, IValue value)
        {
            chatModel.SetEndCooldownTs(value.AsLong());
        }
    }
}
