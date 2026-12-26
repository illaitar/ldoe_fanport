using Client.Manager.Network.Cheats;
using Client.Manager.Network.UdpProxy;
using Framework.Http.HttpTransport;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Http.Dns;
using Framework.Legacy.Udp.Host;
using Framework.Legacy.Udp.TransportPeer;

namespace Assets.Core.Manager
{
    public class NetworkContext
    {
        public IDns Dns { get; set; }
        public IHost<ITransportPeer> Host { get; set; }
        public INow RealNow { get; set; }
        public IUdpNetworkProxyModel ProxyModel { get; set; }
        public IHttpTransport HttpTransport { get; set; }
        public NetworkCheatConditions CheatConditions { get; set; } = new NetworkCheatConditions();

        public NetworkContext()
        {
        }
    }
}
