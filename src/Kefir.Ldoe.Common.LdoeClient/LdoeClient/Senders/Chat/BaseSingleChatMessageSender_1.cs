// PORTED_CLASS: LdoeClient.Senders.Chat.BaseSingleChatMessageSender`1
using System.Collections.Generic;
using LdoeClient.Models.Chat;
using LdoeClient.Network;

namespace LdoeClient.Senders.Chat
{
    public abstract class BaseSingleChatMessageSender<T> : BaseChatMessageSender<T> where T : IChatModel
    {
        private readonly T _chatModel;
        private readonly Queue<string> _messages = new Queue<string>();

        // PORTED_RVA: 0x7f885cc
        protected BaseSingleChatMessageSender(IUdpWrapper wrapper, IChatsModel chatsModel, T chatModel)
            : base(wrapper, chatsModel)
        {
            _chatModel = chatModel;
        }

        // PORTED_RVA: 0x7f88694
        public override void SendMessage(IChatModel chatModel, string message)
        {
            _messages.Enqueue(message);
        }

        // PORTED_RVA: 0x7f886ec
        public void MonoUpdate()
        {
            CheckAndSendMessageToChat(_chatModel, _messages);
        }
    }
}
