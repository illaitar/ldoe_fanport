// PORTED_CLASS: LdoeClient.Senders.Inbox.UserTakeInboxItemSender
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Inbox
{
    public class UserTakeInboxItemSender : BaseTakeInboxItemSender
    {
        // PORTED_RVA: 0x892d614
        public UserTakeInboxItemSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892d644
        protected override IMessage GetMessage(string item, int amount, string slot)
        {
            return new TakeInboxItemMessage(item, amount, slot);
        }
    }
}
