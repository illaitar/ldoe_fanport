// PORTED_CLASS: LdoeClient.Senders.Inventory.UserInventorySwapMessageSender
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Inventory
{
    public class UserInventorySwapMessageSender : BaseInventorySwapMessageSender
    {
        // PORTED_RVA: 0x892cbe0
        public UserInventorySwapMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892cc10
        protected override IMessage GetMessage(string entityFrom, string inventoryFrom, string slotFrom, string entityTo, string inventoryTo, string slotTo)
        {
            return new UserInventorySwapMessage(inventoryFrom, slotFrom, inventoryTo, slotTo);
        }
    }
}
