// PORTED_CLASS: LdoeClient.Senders.BuilderShop.BuilderShopSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Furniture;

namespace LdoeClient.Senders.BuilderShop
{
    public class BuilderShopSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8931cf0
        public BuilderShopSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8931d20
        public void SendRefresh(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new RefreshBuilderShopMessage(), callbacks);
        }

        // PORTED_RVA: 0x8931e00
        public void SendBuy(string slot, long ts, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new BuyBuilderShopSlotMessage(slot, ts), callbacks);
        }
    }
}
