// PORTED_CLASS: LdoeClient.Senders.Inventory.UserInventoryUseMessageSender
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Inventory
{
    public class UserInventoryUseMessageSender : BaseInventoryUseMessageSender
    {
        // PORTED_RVA: 0x892cd30
        public UserInventoryUseMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892cd60
        protected override IMessage GetMessage(string entity, string inventory, string slot)
        {
            return new UserInventoryUseMessage(inventory, slot);
        }
    }
}
