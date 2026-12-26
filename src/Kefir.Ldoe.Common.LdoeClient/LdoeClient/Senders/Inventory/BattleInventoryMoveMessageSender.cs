// PORTED_CLASS: LdoeClient.Senders.Inventory.BattleInventoryMoveMessageSender
using System;
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Inventory
{
    public class BattleInventoryMoveMessageSender : BaseInventoryMoveMessageSender
    {
        // PORTED_RVA: 0x892c37c
        public BattleInventoryMoveMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892c3ac
        protected override IMessage GetMessage(string entityFrom, string inventoryFrom, string slotFrom, string entityTo, string inventoryTo, string slotTo, int amount)
        {
            return new InventoryMoveMessage(Convert.ToInt32(entityFrom), inventoryFrom, slotFrom, Convert.ToInt32(entityTo), inventoryTo, slotTo, amount);
        }
    }
}
