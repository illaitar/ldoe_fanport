// PORTED_CLASS: LdoeClient.Senders.Inventory.UserInventoryMoveMessageSender
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Inventory
{
    public class UserInventoryMoveMessageSender : BaseInventoryMoveMessageSender
    {
        // PORTED_RVA: 0x892cb24
        public UserInventoryMoveMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892cb54
        protected override IMessage GetMessage(string entityFrom, string inventoryFrom, string slotFrom, string entityTo, string inventoryTo, string slotTo, int amount)
        {
            return new UserInventoryMoveMessage(inventoryFrom, slotFrom, inventoryTo, slotTo, amount);
        }
    }
}
