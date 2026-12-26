// PORTED_CLASS: LdoeClient.Models.Chat.SendChatModel
using Framework.Legacy.Core.Now;

namespace LdoeClient.Models.Chat
{
    public abstract class SendChatModel : ChatModel
    {
        // PORTED_RVA: 0x89dee58
        protected SendChatModel(string group, string id, int maxMessageCount, INow now, bool isCanSend)
            : base(group, id, maxMessageCount, now, isCanSend)
        {
        }

        // PORTED_RVA: 0x89e02d4
        public override bool CheckSendMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return false;
            }
            return !message.Equals(" ");
        }
    }
}
