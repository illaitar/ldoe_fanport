// PORTED_CLASS: Client.Manager.Network.UdpProxy.RotatingUdpNetwork.States.SetNextProxyBehaviour
using System.Net;
using Framework.Legacy.Core.Now;
using LdoeClient.Network;
using Models.BehaviourStateMachine.States;

namespace Client.Manager.Network.UdpProxy.RotatingUdpNetwork.States
{
    public class SetNextProxyBehaviour : IStateBehaviour<RotatingNetworkContext>
    {
        // PORTED_RVA: 0x4d99f00
        // PORTED_RVA: 0x4d99f08
        public StateStatus Status { get; private set; } = StateStatus.None;

        // PORTED_RVA: 0x4d99f10
        public void Start(RotatingNetworkContext context, INow now)
        {
            Status = StateStatus.InProgress;
            if (context.HostProxies == null)
            {
                context.ConnectFailReason = (PeerConnectFail.NoHostProxies, "no_host_proxies");
                Status = StateStatus.FailedTerminal;
                return;
            }

            if (context.HostProxies.TryGetNext(out IPAddress address, out UdpProxyFailReason failReason))
            {
                context.IPAddress = address;
                Status = StateStatus.Succeeded;
                return;
            }

            context.ConnectFailReason = (PeerConnectFail.ProxiesExhausted, failReason.ToString());
            Status = StateStatus.FailedTerminal;
        }

        // PORTED_RVA: 0x4d9a09c
        public void Update(RotatingNetworkContext context, INow now)
        {
        }

        // PORTED_RVA: 0x4d9a0a0
        public RotatingNetworkContext Complete(RotatingNetworkContext context, INow now)
        {
            Status = StateStatus.None;
            return context;
        }

        // PORTED_RVA: 0x4d9a0b4
        public bool IsCompleted(RotatingNetworkContext context, INow now)
        {
            return Status == StateStatus.Succeeded || Status == StateStatus.FailedTerminal;
        }

        // PORTED_RVA: 0x4d96db4
        public SetNextProxyBehaviour()
        {
        }
    }
}
