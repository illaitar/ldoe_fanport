// PORTED_CLASS: LdoeClient.Senders.Inbox.BattleTakeInboxItemSender
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Inbox
{
    public class BattleTakeInboxItemSender : BaseTakeInboxItemSender
    {
        // PORTED_RVA: 0x892d000
        public BattleTakeInboxItemSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892d030
        protected override IMessage GetMessage(string item, int amount, string slot)
        {
            return new TakeInboxItemInBattleMessage(item, amount, slot);
        }
    }
}
