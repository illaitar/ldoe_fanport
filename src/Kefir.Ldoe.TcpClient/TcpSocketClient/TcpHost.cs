// PORTED_CLASS: TcpSocketClient.TcpHost
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Framework.Legacy.Udp.Host;
using Framework.Legacy.Udp.TransportPeer;

namespace TcpSocketClient
{
    public class TcpHost : Host<ITransportPeer>
    {
        private List<TcpSocketPeer> _peers = new List<TcpSocketPeer>();

        // PORTED_RVA: 0x8c4dff0
        public TcpHost()
        {
        }

        // PORTED_RVA: 0x8c4db88
        public override ITransportPeer Create(IPAddress address, int port, int startRtt)
        {
            var peer = new TcpSocketPeer(address.ToString(), port.ToString());
            _peers.Add(peer);
            return peer;
        }

        // PORTED_RVA: 0x8c4dd54
        public override bool Start(AddressFamily addressFamily)
        {
            return true;
        }

        // PORTED_RVA: 0x8c4dd5c
        public override void Stop()
        {
            foreach (var peer in _peers)
            {
                peer.Disconnect();
            }

            CallStopped();
        }

        // PORTED_RVA: 0x8c4deec
        // PORTED_RVA: 0x8c4e0fc
        public override void Update()
        {
            _peers.ForEach(n => n.Update());
        }
    }
}
