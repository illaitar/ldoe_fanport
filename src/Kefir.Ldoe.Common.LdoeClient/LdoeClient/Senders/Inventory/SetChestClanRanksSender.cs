// PORTED_CLASS: LdoeClient.Senders.Inventory.SetChestClanRanksSender
using System;
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders.Inventory
{
    public class SetChestClanRanksSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892c9bc
        public SetChestClanRanksSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892c9ec
        public void Send(string target, string inventory, string[] ranks, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new SetChestClanRanksMessage(Convert.ToInt32(target), inventory, ranks), callbacks);
        }
    }
}
