// PORTED_CLASS: Client.Manager.Network.UdpProxy.EmptyUdpNetworkProxyModel
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;

namespace Client.Manager.Network.UdpProxy
{
    public class EmptyUdpNetworkProxyModel : IUdpNetworkProxyModel
    {
        // PORTED_RVA: 0x4d909b4
        public IAwaiter<IEither<UdpProxyFailReason, UdpHostProxyModel>> TryLoadProxies(string host)
        {
            var awaiter = new Awaiter<IEither<UdpProxyFailReason, UdpHostProxyModel>>();
            awaiter.Complete(new Left<UdpProxyFailReason, UdpHostProxyModel>(UdpProxyFailReason.None));
            return awaiter;
        }

        // PORTED_RVA: 0x4d90a90
        public EmptyUdpNetworkProxyModel()
        {
        }
    }
}
