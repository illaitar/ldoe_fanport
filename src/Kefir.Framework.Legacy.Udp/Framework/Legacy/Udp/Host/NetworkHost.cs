// PORTED_CLASS: Framework.Legacy.Udp.Host.NetworkHost
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Udp.Collection;
using Framework.Legacy.Udp.NetworkPeer;
using Framework.Legacy.Udp.ProtocolPeer;

namespace Framework.Legacy.Udp.Host
{
    public class NetworkHost : Host<INetworkPeer>
    {
        private readonly IHost<IProtocolPeer> _host;
        private readonly INow _now;
        private readonly int _timeout;
        private readonly ISet<IUpdateNetworkPeer> _peers = new HashSet<IUpdateNetworkPeer>();
        private readonly ISetCollection<IUpdateNetworkPeer> _collection;

        // PORTED_RVA: 0x8911bf4
        public NetworkHost(IHost<IProtocolPeer> host, INow now, int timeout)
        {
            _host = host;
            _now = now;
            _timeout = timeout;
            _collection = new SetCollection<IUpdateNetworkPeer>(_peers);
        }

        // PORTED_RVA: 0x8911d30
        public override INetworkPeer Create(IPAddress address, int port, int startRtt)
        {
            return new NetworkPeer.NetworkPeer(_host.Create(address, port, startRtt), _now, _timeout, _collection);
        }

        // PORTED_RVA: 0x8911e4c
        public override bool Start(AddressFamily addressFamily)
        {
            if (!_host.Start(addressFamily))
            {
                return false;
            }

            _host.Stopped += OnHostStopped;
            _host.ErrorReceived += OnHostErrorReceived;
            return true;
        }

        // PORTED_RVA: 0x8912064
        public override void Stop()
        {
            _host.Stop();
        }

        // PORTED_RVA: 0x8912108
        public override void Update()
        {
            _host.Update();
            foreach (IUpdateNetworkPeer peer in _peers)
            {
                peer.Update();
            }
        }

        // PORTED_RVA: 0x891248c
        private void OnHostStopped(IHost<IProtocolPeer> host)
        {
            _host.Stopped -= OnHostStopped;
            _host.ErrorReceived -= OnHostErrorReceived;
            CallStopped();
        }

        // PORTED_RVA: 0x8912654
        private void OnHostErrorReceived(IHost<IProtocolPeer> host)
        {
            CallErrorReceived();
        }
    }
}
