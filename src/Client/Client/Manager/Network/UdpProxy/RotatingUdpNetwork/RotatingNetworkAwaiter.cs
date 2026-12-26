// PORTED_CLASS: Client.Manager.Network.UdpProxy.RotatingUdpNetwork.RotatingNetworkAwaiter
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Custom.Async;
using Framework.Legacy.Core.Either;
using LdoeClient.Network;

namespace Client.Manager.Network.UdpProxy.RotatingUdpNetwork
{
    public class RotatingNetworkAwaiter
    {
        // PORTED_RVA: 0x4d943c0
        // PORTED_RVA: 0x4d943c8
        public Awaiter<IEither<(PeerConnectFail, string), Unit>> Awaiter { get; set; } = new Awaiter<IEither<(PeerConnectFail, string), Unit>>();

        // PORTED_RVA: 0x4d943d0
        public RotatingNetworkAwaiter()
        {
        }
    }
}
