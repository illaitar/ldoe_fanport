// PORTED_CLASS: LdoeClient.Senders.BuilderShop.FindBuilderShopBattleSender
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Furniture;

namespace LdoeClient.Senders.BuilderShop
{
    public class FindBuilderShopBattleSender : SingleMessageSender
    {
        private readonly IClusterSelector _clusterSelector;

        // PORTED_RVA: 0x8931ef8
        public FindBuilderShopBattleSender(IUdpWrapper wrapper, IClusterSelector clusterSelector)
            : base(wrapper)
        {
            _clusterSelector = clusterSelector;
        }

        // PORTED_RVA: 0x8931f3c
        public void Send(ICallbacks callbacks)
        {
            _clusterSelector.GetCluster(cluster =>
            {
                if (string.IsNullOrEmpty(cluster))
                {
                    callbacks.Fail(new StringValue("battle_server_not_found"));
                    return;
                }

                if (!CanSend)
                {
                    callbacks.Fail(new StringValue("still_requesting"));
                    return;
                }

                _isRequesting = true;
                _wrapper.SendMessage(new FindBuilderShopBattleMessage(cluster), new ProxyCallbacks(OnComplete, OnFail, callbacks));
            });
        }
    }
}
