// PORTED_CLASS: Client.Manager.Network.UdpProxy.RotatingUdpNetwork.RotatingNetworkContext
using System.Net;
using LdoeClient.Network;

namespace Client.Manager.Network.UdpProxy.RotatingUdpNetwork
{
    public class RotatingNetworkContext
    {
        // PORTED_RVA: 0x4d98950
        // PORTED_RVA: 0x4d98958
        public string PeerId { get; set; }

        // PORTED_RVA: 0x4d98960
        // PORTED_RVA: 0x4d98968
        public string Hostname { get; set; }

        // PORTED_RVA: 0x4d98970
        // PORTED_RVA: 0x4d98978
        public int Port { get; set; }

        // PORTED_RVA: 0x4d98980
        // PORTED_RVA: 0x4d98988
        public string Destination { get; set; }

        // PORTED_RVA: 0x4d98990
        // PORTED_RVA: 0x4d98998
        public string Peer { get; set; }

        // PORTED_RVA: 0x4d989a0
        // PORTED_RVA: 0x4d989a8
        public string Token { get; set; }

        // PORTED_RVA: 0x4d989b0
        // PORTED_RVA: 0x4d989b8
        public int DefaultPing { get; set; }

        // PORTED_RVA: 0x4d989c0
        // PORTED_RVA: 0x4d989c8
        public IPAddress IPAddress { get; set; }

        // PORTED_RVA: 0x4d989d0
        // PORTED_RVA: 0x4d989e4
        public (PeerConnectFail, string)? ConnectFailReason { get; set; }

        // PORTED_RVA: 0x4d989fc
        // PORTED_RVA: 0x4d98a04
        public UdpHostProxyModel HostProxies { get; set; }

        // PORTED_RVA: 0x4d98a0c
        public override string ToString()
        {
            return $"Hostname={Hostname}, Port={Port}, Destination={Destination}, Peer={Peer}, Token={Token}, DefaultPing={DefaultPing}, PeerId={PeerId}, IpAddress={IPAddress}, ConnectFailReason={ConnectFailReason}, HostProxies Count={HostProxies?.Count}";
        }

        // PORTED_RVA: 0x4d978d8
        public bool HasConnectionDestination()
        {
            return !string.IsNullOrEmpty(Hostname);
        }

        // PORTED_RVA: 0x4d95ae8
        public RotatingNetworkContext()
        {
        }
    }
}
