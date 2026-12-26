// PORTED_CLASS: LdoeClient.Senders.Chat.BaseChatMessageSender`1
using System.Collections.Generic;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Models.Chat;
using LdoeClient.Network;
using LdoeClient.Senders.Base;

namespace LdoeClient.Senders.Chat
{
    public abstract class BaseChatMessageSender<T> : BaseMessageSender, IChatMessageSender where T : IChatModel
    {
        private readonly IChatsModel _chatsModel;

        // PORTED_RVA: 0x7bffca8
        protected BaseChatMessageSender(IUdpWrapper wrapper, IChatsModel chatsModel)
            : base(wrapper)
        {
            _chatsModel = chatsModel;
        }

        // PORTED_RVA: 0x7bffcd8
        protected void CheckAndSendMessageToChat(T chatModel, Queue<string> messages)
        {
            if (messages.Count > 0 && !chatModel.IsCooldown)
            {
                Send(chatModel, messages.Dequeue());
            }
        }

        // PORTED_RVA: 0x7bffdf8
        private void Send(T chatModel, string message)
        {
            _wrapper.SendMessage(GetMessage(chatModel, message), new ChatMessageCallbacks<T>(chatModel, message, ChatMessageAck, ChatMessageFail));
        }

        // PORTED_RVA: 0x7bfffb0
        protected virtual void ChatMessageAck(T chatModel, string message, IValue value)
        {
        }

        // PORTED_RVA: 0x7bfffb4
        private void ChatMessageFail(T chatModel, IValue value)
        {
            string errorMessageTerm;
            switch (value.AsString())
            {
                case "cooldown":
                    errorMessageTerm = "shop_limit_category_time_expired_label";
                    break;
                case "not_online":
                case "not_friends":
                    errorMessageTerm = "sync_add_friend_offline";
                    break;
                case "connection_required":
                case "no_connection":
                    errorMessageTerm = "ui_connection_lost_dialog_caption";
                    break;
                case "not_in_clan":
                    errorMessageTerm = "sync_error_not_in_clan";
                    break;
                case "chat_mute":
                    errorMessageTerm = "sync_conection_error";
                    break;
                case "not_found":
                case "user_not_found":
                    errorMessageTerm = "sync_error_not_found";
                    break;
                default:
                    errorMessageTerm = "sync_chat_msg_error";
                    break;
            }
            _chatsModel.AddErrorMessage(chatModel, errorMessageTerm);
        }

        public abstract void SendMessage(IChatModel chatModel, string message);

        protected abstract IMessage GetMessage(T chatModel, string message);
    }
}
