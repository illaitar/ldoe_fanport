// PORTED_CLASS: LdoeClient.Senders.Pvp.PvpBattleSender
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Pvp;

namespace LdoeClient.Senders.Pvp
{
    public class PvpBattleSender : SingleMessageSender
    {
        private readonly IClusterSelector _clusterSelector;

        // PORTED_RVA: 0x8928f94
        public PvpBattleSender(IUdpWrapper wrapper, IClusterSelector clusterSelector)
            : base(wrapper)
        {
            _clusterSelector = clusterSelector;
        }

        // PORTED_RVA: 0x8928fd8
        public void SendFind(ICallbacks callbacks)
        {
            _clusterSelector.GetCluster(cluster => CreateFindMessage(cluster, callbacks));
        }

        // PORTED_RVA: 0x8929120
        public void SendJoin(ICallbacks callbacks)
        {
            ICallbacks proxyCallbacks = new ProxyCallbacks(OnComplete, OnFail, callbacks);
            if (!CanSend)
            {
                proxyCallbacks.Fail(new StringValue("already_requesting"));
                return;
            }
            _isRequesting = true;
            _wrapper.SendMessage(new ReturnToSavedPvpBattleMessage(), proxyCallbacks);
        }

        // PORTED_RVA: 0x8929378
        public void SendAbandon(ICallbacks callbacks)
        {
            ICallbacks proxyCallbacks = new ProxyCallbacks(OnComplete, OnFail, callbacks);
            if (!CanSend)
            {
                proxyCallbacks.Fail(new StringValue("already_requesting"));
                return;
            }
            _isRequesting = true;
            _wrapper.SendMessage(new ForgetSavedPvpBattleMessage(), proxyCallbacks);
        }

        // PORTED_RVA: 0x89295d0
        private void CreateFindMessage(string clusterId, ICallbacks callbacks)
        {
            ICallbacks proxyCallbacks = new ProxyCallbacks(OnComplete, OnFail, callbacks);
            if (clusterId == null)
            {
                proxyCallbacks.Fail(new StringValue("battle_server_not_found"));
                return;
            }
            if (!CanSend)
            {
                proxyCallbacks.Fail(new StringValue("already_requesting"));
                return;
            }
            _isRequesting = true;
            _wrapper.SendMessage(new FindPvpBattleMessage(clusterId), proxyCallbacks);
        }
    }
}
