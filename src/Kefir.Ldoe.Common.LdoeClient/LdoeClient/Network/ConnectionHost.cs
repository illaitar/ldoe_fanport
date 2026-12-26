// PORTED_CLASS: LdoeClient.Network.ConnectionHost
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Udp.Collection;
using Framework.Legacy.Udp.Host;
using Framework.Legacy.Udp.NetworkPeer;

namespace LdoeClient.Network
{
    public class ConnectionHost : Host<IConnectionPeer>
    {
        private readonly IHost<INetworkPeer> _host;
        private readonly INow _now;
        private readonly ISet<IConnectionPeer> _peers;
        private readonly ISetCollection<IConnectionPeer> _collection;
        private readonly int _connectTryCount;
        private readonly int _connectRetryDelay;
        private readonly int _authTryCount;
        private readonly int _authRetryDelay;

        // PORTED_RVA: 0x8937a58
        public ConnectionHost(IHost<INetworkPeer> host, INow now, int connectTryCount, int connectRetryDelay, int authTryCount, int authRetryDelay)
        {
            _peers = new HashSet<IConnectionPeer>();
            _host = host;
            _now = now;
            _collection = new SetCollection<IConnectionPeer>(_peers);
            _connectTryCount = connectTryCount;
            _connectRetryDelay = connectRetryDelay;
            _authTryCount = authTryCount;
            _authRetryDelay = authRetryDelay;
        }

        // PORTED_RVA: 0x8937ba8
        public override IConnectionPeer Create(IPAddress host, int port, int startRtt)
        {
            return new ConnectionPeer(_host.Create(host, port, startRtt), _now, _connectTryCount, _connectRetryDelay, _authTryCount, _authRetryDelay, _collection);
        }

        // PORTED_RVA: 0x8937d70
        public override bool Start(AddressFamily addressFamily)
        {
            bool started = _host.Start(addressFamily);
            if (started)
            {
                _host.Stopped += OnHostStopped;
                _host.ErrorReceived += OnHostErrorReceived;
            }

            return started;
        }

        // PORTED_RVA: 0x8937f88
        public override void Stop()
        {
            _host.Stop();
        }

        // PORTED_RVA: 0x893802c
        public override void Update()
        {
            _host.Update();
            foreach (IConnectionPeer peer in _peers)
            {
                peer.Update();
            }
        }

        // PORTED_RVA: 0x89383b4
        private void OnHostStopped(IHost<INetworkPeer> host)
        {
            _host.Stopped -= OnHostStopped;
            _host.ErrorReceived -= OnHostErrorReceived;
            CallStopped();
        }

        // PORTED_RVA: 0x893857c
        private void OnHostErrorReceived(IHost<INetworkPeer> host)
        {
            CallErrorReceived();
        }
    }
}
