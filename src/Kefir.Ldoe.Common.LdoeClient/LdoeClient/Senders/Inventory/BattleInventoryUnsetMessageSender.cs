// PORTED_CLASS: LdoeClient.Senders.Inventory.BattleInventoryUnsetMessageSender
using System;
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using Models.Message;

namespace LdoeClient.Senders.Inventory
{
    public class BattleInventoryUnsetMessageSender : BaseInventoryUnsetMessageSender
    {
        // PORTED_RVA: 0x892c5b4
        public BattleInventoryUnsetMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892c5e4
        protected override IMessage GetMessage(string entity, string inventory, string slot)
        {
            return new InventoryUnsetMessage(Convert.ToInt32(entity), inventory, slot);
        }
    }
}
