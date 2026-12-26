// PORTED_CLASS: LdoeClient.Senders.Inventory.BattleInventorySwapMessageSender
using System;
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Inventory
{
    public class BattleInventorySwapMessageSender : BaseInventorySwapMessageSender
    {
        // PORTED_RVA: 0x892c4a0
        public BattleInventorySwapMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892c4d0
        protected override IMessage GetMessage(string entityFrom, string inventoryFrom, string slotFrom, string entityTo, string inventoryTo, string slotTo)
        {
            return new InventorySwapMessage(Convert.ToInt32(entityFrom), inventoryFrom, slotFrom, Convert.ToInt32(entityTo), inventoryTo, slotTo);
        }
    }
}
