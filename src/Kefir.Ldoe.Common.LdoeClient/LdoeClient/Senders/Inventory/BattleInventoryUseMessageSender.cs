// PORTED_CLASS: LdoeClient.Senders.Inventory.BattleInventoryUseMessageSender
using System;
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Inventory
{
    public class BattleInventoryUseMessageSender : BaseInventoryUseMessageSender
    {
        // PORTED_RVA: 0x892c690
        public BattleInventoryUseMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892c6c0
        protected override IMessage GetMessage(string entity, string inventory, string slot)
        {
            return new InventoryUseMessage(Convert.ToInt32(entity), inventory, slot);
        }
    }
}
