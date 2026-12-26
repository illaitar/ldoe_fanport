// PORTED_CLASS: LdoeClient.Senders.Chat.IChatMessageSender
using LdoeClient.Models.Chat;

namespace LdoeClient.Senders.Chat
{
    public interface IChatMessageSender
    {
        void SendMessage(IChatModel chatModel, string message);
    }
}
