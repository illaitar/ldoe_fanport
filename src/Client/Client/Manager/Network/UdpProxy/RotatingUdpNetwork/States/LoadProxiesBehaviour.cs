// PORTED_CLASS: Client.Manager.Network.UdpProxy.RotatingUdpNetwork.States.LoadProxiesBehaviour
using System;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Now;
using LdoeClient.Network;
using Models.BehaviourStateMachine.States;

namespace Client.Manager.Network.UdpProxy.RotatingUdpNetwork.States
{
    public class LoadProxiesBehaviour : IStateBehaviour<RotatingNetworkContext>
    {
        private readonly IUdpNetworkProxyModel _proxyModel;
        private IAwaiter<IEither<UdpProxyFailReason, UdpHostProxyModel>> _awaiter;

        // PORTED_RVA: 0x4d99384
        // PORTED_RVA: 0x4d9938c
        public StateStatus Status { get; private set; } = StateStatus.None;

        // PORTED_RVA: 0x4d96d7c
        public LoadProxiesBehaviour(IUdpNetworkProxyModel proxyModel)
        {
            _proxyModel = proxyModel;
        }

        // PORTED_RVA: 0x4d99394
        public void Start(RotatingNetworkContext context, INow now)
        {
            Status = StateStatus.InProgress;
            _awaiter = _proxyModel.TryLoadProxies(context.Hostname);
        }

        // PORTED_RVA: 0x4d99458
        public void Update(RotatingNetworkContext context, INow now)
        {
            if (_awaiter == null || !_awaiter.IsCompleted || Status != StateStatus.InProgress)
            {
                return;
            }

            try
            {
                IEither<UdpProxyFailReason, UdpHostProxyModel> result = _awaiter.GetResult();
                if (!result.IsLeft)
                {
                    context.HostProxies = result.AsRight;
                    Status = StateStatus.Succeeded;
                    return;
                }

                context.ConnectFailReason = (ToPeerConnectFail(result.AsLeft), result.AsLeft.ToString());
                Status = StateStatus.FailedTerminal;
            }
            catch (Exception ex)
            {
                context.ConnectFailReason = (PeerConnectFail.FailedWithException, ex.ToString());
                Status = StateStatus.FailedTerminal;
            }
        }

        // PORTED_RVA: 0x4d998f4
        public RotatingNetworkContext Complete(RotatingNetworkContext context, INow now)
        {
            _awaiter = null;
            Status = StateStatus.None;
            return context;
        }

        // PORTED_RVA: 0x4d9991c
        public bool IsCompleted(RotatingNetworkContext context, INow now)
        {
            return Status == StateStatus.Succeeded || Status == StateStatus.FailedTerminal;
        }

        // PORTED_RVA: 0x4d998d4
        private PeerConnectFail ToPeerConnectFail(UdpProxyFailReason reason)
        {
            return reason switch
            {
                UdpProxyFailReason.NoHostProxies => PeerConnectFail.NoHostProxies,
                UdpProxyFailReason.HostProxiesAttemptsExhausted => PeerConnectFail.ProxiesExhausted,
                UdpProxyFailReason.NoProxyUrls => PeerConnectFail.ProxyConfigLoadFail,
                UdpProxyFailReason.ProxyUrlsAttemptsExhausted => PeerConnectFail.ProxyConfigLoadFail,
                _ => PeerConnectFail.None,
            };
        }
    }
}
