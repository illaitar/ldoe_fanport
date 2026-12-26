// PORTED_CLASS: Client.Manager.Network.UdpProxy.RotatingUdpNetwork.States.ResolveDnsBehaviour
using System;
using System.Collections.Generic;
using System.Net;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Http.Dns;
using Framework.Legacy.Http.Selector;
using LdoeClient.Network;
using Models.BehaviourStateMachine.States;

namespace Client.Manager.Network.UdpProxy.RotatingUdpNetwork.States
{
    public class ResolveDnsBehaviour : IStateBehaviour<RotatingNetworkContext>
    {
        private readonly IDns _dns;
        private readonly ISelector<IPAddress> _addressSelector;
        private IAwaiter<IEither<string, IReadOnlyCollection<IPAddress>>> _dnsResolveAwaiter;

        // PORTED_RVA: 0x4d99930
        // PORTED_RVA: 0x4d99938
        public StateStatus Status { get; private set; } = StateStatus.None;

        // PORTED_RVA: 0x4d96cf8
        public ResolveDnsBehaviour(IDns dns, ISelector<IPAddress> addressSelector)
        {
            _dns = dns;
            _addressSelector = addressSelector;
        }

        // PORTED_RVA: 0x4d99940
        public void Start(RotatingNetworkContext context, INow now)
        {
            Status = StateStatus.InProgress;
            _dnsResolveAwaiter = _dns.GetHostAddresses(context.Hostname);
        }

        // PORTED_RVA: 0x4d99a04
        public void Update(RotatingNetworkContext context, INow now)
        {
            if (_dnsResolveAwaiter == null || !_dnsResolveAwaiter.IsCompleted || Status != StateStatus.InProgress)
            {
                return;
            }

            try
            {
                IEither<string, IReadOnlyCollection<IPAddress>> result = _dnsResolveAwaiter.GetResult();
                if (!result.IsLeft)
                {
                    IPAddress selected = _addressSelector.Select(result.AsRight);
                    if (selected != null)
                    {
                        context.IPAddress = selected;
                        Status = StateStatus.Succeeded;
                        return;
                    }

                    context.ConnectFailReason = (PeerConnectFail.DnsResolveFail, "dns_no_matching_address");
                    Status = StateStatus.FailedRecoverable;
                    return;
                }

                context.ConnectFailReason = (PeerConnectFail.DnsResolveFail, "dns_fail:" + result.AsLeft);
                Status = StateStatus.FailedRecoverable;
            }
            catch (Exception ex)
            {
                context.ConnectFailReason = (PeerConnectFail.DnsResolveFail, "dns_exception:" + ex.GetType().Name);
                Status = StateStatus.FailedRecoverable;
            }
        }

        // PORTED_RVA: 0x4d99ec4
        public RotatingNetworkContext Complete(RotatingNetworkContext context, INow now)
        {
            _dnsResolveAwaiter = null;
            Status = StateStatus.None;
            return context;
        }

        // PORTED_RVA: 0x4d99eec
        public bool IsCompleted(RotatingNetworkContext context, INow now)
        {
            return Status == StateStatus.Succeeded || Status == StateStatus.FailedRecoverable;
        }
    }
}
