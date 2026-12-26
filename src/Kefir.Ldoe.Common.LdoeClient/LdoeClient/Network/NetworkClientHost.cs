// PORTED_CLASS: LdoeClient.Network.NetworkClientHost
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using Framework.Legacy.Udp.Host;
using Framework.Legacy.Utility.Logger;

namespace LdoeClient.Network
{
    public class NetworkClientHost : INetworkClientHost
    {
        private readonly IHost<IConnectionPeer> _connectionHost;
        private readonly ILogger _logger;
        private readonly Func<string, bool, INetworkClientPeer> _peerCreateFactory;
        private readonly Dictionary<string, INetworkClientPeer> _peers;

        // PORTED_RVA: 0x893c3c4
        // PORTED_RVA: 0x893c460
        public event StoppedHandler Stopped;

        // PORTED_RVA: 0x893c4fc
        // PORTED_RVA: 0x893c598
        public event ErrorReceivedHandler ErrorReceived;

        // PORTED_RVA: 0x893c634
        public NetworkClientHost(IHost<IConnectionPeer> networkHost, ILogger logger, Func<string, bool, INetworkClientPeer> peerCreateFactory)
        {
            _peers = new Dictionary<string, INetworkClientPeer>();
            _connectionHost = networkHost;
            _logger = logger;
            _peerCreateFactory = peerCreateFactory;
        }

        // PORTED_RVA: 0x893c700
        public INetworkClientPeer Create(string id, bool connectOnStart)
        {
            if (_peers.TryGetValue(id, out INetworkClientPeer peer))
            {
                return peer;
            }

            peer = _peerCreateFactory(id, connectOnStart);
            _peers.Add(id, peer);
            return peer;
        }

        // PORTED_RVA: 0x893c7cc
        public bool Start(AddressFamily addressFamily)
        {
            bool started = _connectionHost.Start(addressFamily);
            if (started)
            {
                _connectionHost.Stopped += OnHostStopped;
                _connectionHost.ErrorReceived += OnHostErrorReceived;
                foreach (INetworkClientPeer peer in _peers.Values)
                {
                    peer.Start();
                }
            }

            return started;
        }

        // PORTED_RVA: 0x893cb74
        public void Stop()
        {
            foreach (INetworkClientPeer peer in _peers.Values)
            {
                peer.Close("disconnected");
                peer.Stop();
            }

            _connectionHost.Stop();
        }

        // PORTED_RVA: 0x893ce44
        private void OnHostStopped(IHost<IConnectionPeer> host)
        {
            _connectionHost.Stopped -= OnHostStopped;
            _connectionHost.ErrorReceived -= OnHostErrorReceived;
            Stopped?.Invoke();
        }

        // PORTED_RVA: 0x893d018
        private void OnHostErrorReceived(IHost<IConnectionPeer> host)
        {
            ErrorReceived?.Invoke();
        }

        // PORTED_RVA: 0x893d034
        public void Update()
        {
            _connectionHost.Update();
            foreach (INetworkClientPeer peer in _peers.Values)
            {
                peer.Update();
            }
        }
    }
}
