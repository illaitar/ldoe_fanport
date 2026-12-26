// PORTED_CLASS: LdoeClient.Senders.Inventory.UserInventoryUnsetMessageSender
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Inventory
{
    public class UserInventoryUnsetMessageSender : BaseInventoryUnsetMessageSender
    {
        // PORTED_RVA: 0x892cc94
        public UserInventoryUnsetMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892ccc4
        protected override IMessage GetMessage(string entity, string inventory, string slot)
        {
            return new UserInventoryUnsetMessage(inventory, slot);
        }
    }
}
