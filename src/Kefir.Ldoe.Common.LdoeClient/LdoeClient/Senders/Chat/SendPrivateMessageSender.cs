// PORTED_CLASS: LdoeClient.Senders.Chat.SendPrivateMessageSender
using System.Collections.Generic;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Chat;
using LdoeClient.Network;
using Models.Message.Friends;

namespace LdoeClient.Senders.Chat
{
    public class SendPrivateMessageSender : BaseChatMessageSender<PrivateChatModel>
    {
        private readonly IDictionary<IChatModel, Queue<string>> _chatsMessages = new Dictionary<IChatModel, Queue<string>>();

        // PORTED_RVA: 0x8931238
        public SendPrivateMessageSender(IUdpWrapper wrapper, IChatsModel chatsModel)
            : base(wrapper, chatsModel)
        {
        }

        // PORTED_RVA: 0x89312ec
        public override void SendMessage(IChatModel chatModel, string message)
        {
            if (!_chatsMessages.ContainsKey(chatModel))
            {
                _chatsMessages.Add(chatModel, new Queue<string>());
            }
            _chatsMessages[chatModel].Enqueue(message);
        }

        // PORTED_RVA: 0x89314e0
        public void MonoUpdate()
        {
            foreach (IChatModel chatModel in _chatsMessages.Keys)
            {
                CheckAndSendMessageToChat((PrivateChatModel)chatModel, _chatsMessages[chatModel]);
            }
        }

        // PORTED_RVA: 0x89318e4
        protected override IMessage GetMessage(PrivateChatModel chatModel, string message)
        {
            return new SendPrivateMessage(chatModel.Friend.Id, message);
        }

        // PORTED_RVA: 0x89319cc
        protected override void ChatMessageAck(PrivateChatModel chatModel, string message, IValue value)
        {
            chatModel.AddMessage(message);
        }
    }
}
