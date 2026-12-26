// PORTED_CLASS: LdoeClient.Network.ConnectionPeer
#pragma warning disable 0649
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Udp.Collection;
using Framework.Legacy.Udp.NetworkPeer;
using Framework.Legacy.Udp.Wrapper;

namespace LdoeClient.Network
{
    public class ConnectionPeer : IConnectionPeer
    {
        private ConnectionPeerAuthorizeTimeoutHandler AuthorizeTimeout;
        private ConnectionPeerUnreliableRequestReceivedHandler UnreliableRequestReceived;
        private readonly INow _now;
        private readonly INetworkPeer _networkPeer;
        private readonly ISetCollection<IConnectionPeer> _collection;
        private readonly int _connectTryCount;
        private readonly int _authTryCount;
        private readonly int _connectRetryDelay;
        private readonly int _authRetryDelay;
        private string _destination;
        private string _peer;
        private string _token;
        private double _lastAuthTryTs;
        private double _lastConnectTryTs;
        private int _currentTryCount;
        private bool _isConnected;
        private bool _needClose;

        // PORTED_RVA: 0x89385c4
        // PORTED_RVA: 0x8938660
        public event ConnectionPeerConnectTimeoutHandler ConnectTimeout;

        // PORTED_RVA: 0x89386fc
        // PORTED_RVA: 0x8938798
        public event ConnectionPeerConnectingHandler Connecting;

        // PORTED_RVA: 0x8938834
        // PORTED_RVA: 0x89388d0
        public event ConnectionPeerConnectedHandler Connected;

        // PORTED_RVA: 0x893896c
        // PORTED_RVA: 0x8938a08
        public event ConnectionPeerDisconnectedHandler Disconnected;

        // PORTED_RVA: 0x8938aa4
        // PORTED_RVA: 0x8938b40
        public event ConnectionPeerClosedHandler Closed;

        // PORTED_RVA: 0x8938bdc
        // PORTED_RVA: 0x8938c78
        public event ConnectionPeerQualityUpdatedHandler QualityUpdated;

        // PORTED_RVA: 0x8938d14
        // PORTED_RVA: 0x8938db0
        public event ConnectionPeerStatisticUpdatedHandler StatisticUpdated;

        // PORTED_RVA: 0x8938e4c
        // PORTED_RVA: 0x8938ee8
        public event ConnectionPeerAuthorizingHandler Authorizing;

        // PORTED_RVA: 0x8938f84
        // PORTED_RVA: 0x8939020
        public event ConnectionPeerAuthorizedHandler Authorized;

        // PORTED_RVA: 0x89390bc
        // PORTED_RVA: 0x8939158
        public event ConnectionPeerRequestReceivedHandler RequestReceived;

        // PORTED_RVA: 0x89391f4
        // PORTED_RVA: 0x8939290
        public event ConnectionPeerErrorReceivedHandler ErrorReceived;

        private bool IsConnectTimeout
        {
            // PORTED_RVA: 0x8939d3c
            get => _lastConnectTryTs > 0.0 && _now.Get - _lastConnectTryTs > _connectRetryDelay;
        }

        // PORTED_RVA: 0x8937ce4
        public ConnectionPeer(INetworkPeer peer, INow now, int connectTryCount, int connectRetryDelay, int authTryCount, int authRetryDelay, ISetCollection<IConnectionPeer> collection)
        {
            _networkPeer = peer;
            _now = now;
            _collection = collection;
            _connectTryCount = connectTryCount;
            _authTryCount = authTryCount;
            _connectRetryDelay = connectRetryDelay;
            _authRetryDelay = authRetryDelay;
        }

        // PORTED_RVA: 0x893932c
        public void Connect(string destination, string peer, string token)
        {
            _needClose = false;
            _currentTryCount = 0;
            _destination = destination;
            _peer = peer;
            _token = token;
            _networkPeer.Connected += OnPeerConnect;
            _networkPeer.Authorized += OnPeerAuthorize;
            _networkPeer.Disconnected += OnPeerDisconnect;
            _networkPeer.ErrorReceived += OnPeerErrorReceive;
            _networkPeer.QualityUpdated += OnPeerQualityUpdate;
            _networkPeer.RequestReceived += OnPeerRequestReceive;
            _networkPeer.UnreliableRequestReceived += OnPeerUnreliableRequestReceive;
            _networkPeer.StatisticUpdated += OnPeerStatisticUpdate;
            InternalConnect();
        }

        // PORTED_RVA: 0x8939a68
        public void Close()
        {
            if (!_needClose)
            {
                _needClose = true;
                if (_isConnected)
                {
                    _networkPeer.Disconnect();
                }
            }
        }

        // PORTED_RVA: 0x8939b30
        public void CloseNow()
        {
            if (!_needClose)
            {
                _needClose = true;
                if (_isConnected)
                {
                    _networkPeer.DisconnectNow();
                }
            }
        }

        // PORTED_RVA: 0x8939bf8
        public void Update()
        {
            if (_needClose)
            {
                return;
            }

            if (_currentTryCount == _authTryCount)
            {
                Close();
                return;
            }

            if (IsConnectTimeout)
            {
                CallConnectTimeout();
                _lastConnectTryTs = 0.0;
                Close();
                return;
            }

            if (_now.Get - _lastAuthTryTs > _authRetryDelay)
            {
                CallAuthorizeTimeout();
                InternalAuthorize();
            }
        }

        // PORTED_RVA: 0x8939f90
        private void OnPeerConnect(INetworkPeer peer)
        {
            _isConnected = true;
            CallConnected();
            _currentTryCount = 0;
            _collection.Add(this);
            if (_needClose)
            {
                _networkPeer.Disconnect();
                return;
            }

            CallAuthorizing();
            InternalAuthorize();
        }

        // PORTED_RVA: 0x893a148
        private void OnPeerAuthorize(INetworkPeer peer)
        {
            _collection.Remove(this);
            _currentTryCount = 0;
            CallAuthorized();
        }

        // PORTED_RVA: 0x893a23c
        public void Request(IValue value, ICallbacks callbacks)
        {
            _networkPeer.Request(value, callbacks);
        }

        // PORTED_RVA: 0x893a2f8
        public void UnreliableRequest(IValue value)
        {
            _networkPeer.UnreliableRequest(value);
        }

        // PORTED_RVA: 0x893a3a4
        private void OnPeerStatisticUpdate(INetworkPeer peer, PeerNetworkStatistic networkStatistic)
        {
            CallStatisticUpdated(networkStatistic);
        }

        // PORTED_RVA: 0x893a430
        private void OnPeerRequestReceive(INetworkPeer peer, IValue value, ICallbacks callbacks)
        {
            CallRequestReceived(value, callbacks);
        }

        // PORTED_RVA: 0x893a480
        private void OnPeerUnreliableRequestReceive(INetworkPeer peer, IValue value)
        {
            CallUnreliableRequestReceived(value);
        }

        // PORTED_RVA: 0x893a4c8
        private void OnPeerQualityUpdate(INetworkPeer peer, int roundTripTime, float packetLoss, int mtu)
        {
            CallQualityUpdated(roundTripTime, packetLoss, mtu);
        }

        // PORTED_RVA: 0x893a518
        private void OnPeerErrorReceive(INetworkPeer peer, IValue reason)
        {
            CallErrorReceived(reason);
        }

        // PORTED_RVA: 0x893a560
        private void OnPeerDisconnect(INetworkPeer peer)
        {
            _isConnected = false;
            _collection.Remove(this);
            CallDisconnected();
            if (!_needClose && _currentTryCount != _connectTryCount)
            {
                InternalConnect();
                return;
            }

            _networkPeer.Connected -= OnPeerConnect;
            _networkPeer.Authorized -= OnPeerAuthorize;
            _networkPeer.Disconnected -= OnPeerDisconnect;
            _networkPeer.ErrorReceived -= OnPeerErrorReceive;
            _networkPeer.QualityUpdated -= OnPeerQualityUpdate;
            _networkPeer.RequestReceived -= OnPeerRequestReceive;
            _networkPeer.UnreliableRequestReceived -= OnPeerUnreliableRequestReceive;
            _networkPeer.StatisticUpdated -= OnPeerStatisticUpdate;
            CallClosed();
        }

        // PORTED_RVA: 0x8939924
        private void InternalConnect()
        {
            _lastConnectTryTs = _now.Get;
            _currentTryCount++;
            CallConnecting();
            _networkPeer.Connect();
        }

        // PORTED_RVA: 0x8939e4c
        private void InternalAuthorize()
        {
            _lastAuthTryTs = _now.Get;
            _currentTryCount++;
            _networkPeer.Authorize(_destination, _peer, _token);
        }

        // PORTED_RVA: 0x893ac4c
        private void CallConnecting()
        {
            Connecting?.Invoke(this);
        }

        // PORTED_RVA: 0x893a108
        private void CallConnected()
        {
            Connected?.Invoke(this);
        }

        // PORTED_RVA: 0x893a128
        private void CallAuthorizing()
        {
            Authorizing?.Invoke(this);
        }

        // PORTED_RVA: 0x893a21c
        private void CallAuthorized()
        {
            Authorized?.Invoke(this);
        }

        // PORTED_RVA: 0x893ac0c
        private void CallDisconnected()
        {
            Disconnected?.Invoke(this);
        }

        // PORTED_RVA: 0x893ac2c
        private void CallClosed()
        {
            Closed?.Invoke(this);
        }

        // PORTED_RVA: 0x893a454
        private void CallRequestReceived(IValue value, ICallbacks callbacks)
        {
            RequestReceived?.Invoke(this, value, callbacks);
        }

        // PORTED_RVA: 0x893a4a0
        private void CallUnreliableRequestReceived(IValue value)
        {
            UnreliableRequestReceived?.Invoke(this, value);
        }

        // PORTED_RVA: 0x893a538
        private void CallErrorReceived(IValue reason)
        {
            ErrorReceived?.Invoke(this, reason);
        }

        // PORTED_RVA: 0x893a4ec
        private void CallQualityUpdated(int roundTripTime, float packetLoss, int mtu)
        {
            QualityUpdated?.Invoke(this, roundTripTime, packetLoss, mtu);
        }

        // PORTED_RVA: 0x893a3e8
        private void CallStatisticUpdated(PeerNetworkStatistic networkStatistic)
        {
            StatisticUpdated?.Invoke(this, networkStatistic);
        }

        // PORTED_RVA: 0x8939e0c
        private void CallConnectTimeout()
        {
            ConnectTimeout?.Invoke(this);
        }

        // PORTED_RVA: 0x8939e2c
        private void CallAuthorizeTimeout()
        {
            AuthorizeTimeout?.Invoke(this);
        }
    }
}
