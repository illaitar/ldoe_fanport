// PORTED_CLASS: LdoeClient.Network.NetworkClientPeer
using System;
using System.Net;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Custom.Async;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Udp.Host;
using Framework.Legacy.Udp.Wrapper;
using Framework.Legacy.Utility.Logger;
using LdoeClient.Callbacks;

namespace LdoeClient.Network
{
    public class NetworkClientPeer : INetworkClientPeer
    {
        private enum CurrentAction
        {
            None = 0,
            Close = 1,
            CloseNow = 2,
            Connect = 3,
        }

        private struct ConnectionParams
        {
            public IPAddress IpAddress;
            public string Address;
            public int Port;
            public string Destination;
            public string Peer;
            public string Token;
            public int DefaultPing;
        }

        private readonly IValue _localFailValue;
        private readonly ReplicationSettings _settings;
        private readonly string _id;
        private readonly IHost<IConnectionPeer> _connectionHost;
        private readonly ILogger _logger;
        private readonly bool _connectOnStart;
        private bool _resumeOnStart;
        private bool _serverHoldsUid;
        private CurrentAction _currentAction;
        private NetworkClientConnectState _currentState;
        private ConnectionParams _connectionParams;
        private string _peerAddress;
        private int _peerPort;
        private IConnectionPeer _connectionPeer;
        private int _lastRtt;
        private string _closeReason;
        private Awaiter<IEither<ValueTuple<PeerConnectFail, string>, Unit>> _connectAuthorizeAwaiter;

        // PORTED_RVA: 0x893d2ac
        // PORTED_RVA: 0x893d348
        public event ConnectingHandler Connecting;

        // PORTED_RVA: 0x893d3e4
        // PORTED_RVA: 0x893d480
        public event ConnectedHandler Connected;

        // PORTED_RVA: 0x893d51c
        // PORTED_RVA: 0x893d5b8
        public event AuthorizedHandler Authorized;

        // PORTED_RVA: 0x893d654
        // PORTED_RVA: 0x893d6f0
        public event DisconnectedHandler TransientDisconnected;

        // PORTED_RVA: 0x893d78c
        // PORTED_RVA: 0x893d828
        public event ClosedHandler TerminalClosed;

        // PORTED_RVA: 0x893d8c4
        // PORTED_RVA: 0x893d960
        public event RequestReceivedHandler RequestReceived;

        // PORTED_RVA: 0x893d9fc
        // PORTED_RVA: 0x893da98
        public event QualityUpdatedHandler QualityUpdated;

        // PORTED_RVA: 0x893db34
        // PORTED_RVA: 0x893dbd0
        public event MessageSentHandler MessageSent;

        // PORTED_RVA: 0x893dc6c
        // PORTED_RVA: 0x893dd08
        public event StatisticUpdatedHandler StatisticUpdated;

        public string LastCloseReason
        {
            // PORTED_RVA: 0x893dda4
            get => _closeReason;
        }

        private bool IsConnectionPeerCreated
        {
            // PORTED_RVA: 0x893e760
            get => _connectionPeer != null;
        }

        public string Id
        {
            // PORTED_RVA: 0x8941950
            get => _id;
        }

        public string Address
        {
            // PORTED_RVA: 0x8941958
            get => _peerAddress;
        }

        public int Port
        {
            // PORTED_RVA: 0x8941960
            get => _peerPort;
        }

        public string Token
        {
            // PORTED_RVA: 0x8941968
            get => _connectionParams.Token;
        }

        public NetworkClientConnectState ConnectState
        {
            // PORTED_RVA: 0x8941970
            get => _currentState;
        }

        // PORTED_RVA: 0x893ddac
        public NetworkClientPeer(string id, IHost<IConnectionPeer> connectionHost, ILogger logger, bool connectOnStart)
        {
            _localFailValue = new StringValue("not_connected");
            _settings = new ReplicationSettings(null);
            _currentState = NetworkClientConnectState.Closed;
            _closeReason = string.Empty;
            _connectAuthorizeAwaiter = new Awaiter<IEither<ValueTuple<PeerConnectFail, string>, Unit>>();
            _id = id;
            _connectionHost = connectionHost;
            _logger = logger;
            _connectOnStart = connectOnStart;
        }

        // PORTED_RVA: 0x893df4c
        public IAwaiter<IEither<ValueTuple<PeerConnectFail, string>, Unit>> Connect(string hostname, IPAddress ipAddress, int port, string destination, string peer, string token, int defaultPing)
        {
            _logger.Info("Connect {0} CurrentState = {1}", _id, _currentState);
            if (_connectionParams.Port == port
                && Equals(ipAddress, _connectionParams.IpAddress)
                && hostname == _connectionParams.Address
                && destination == _connectionParams.Destination
                && peer == _connectionParams.Peer
                && token == _connectionParams.Token
                && _currentState != NetworkClientConnectState.Closed)
            {
                if (_currentState == NetworkClientConnectState.Connected)
                {
                    _logger.Info("Already authorized {0}", _id);
                    Authorized?.Invoke();
                }

                return _connectAuthorizeAwaiter;
            }

            _connectAuthorizeAwaiter.Complete(new Left<ValueTuple<PeerConnectFail, string>, Unit>(new ValueTuple<PeerConnectFail, string>(PeerConnectFail.Canceled, "canceled")));
            _connectAuthorizeAwaiter = new Awaiter<IEither<ValueTuple<PeerConnectFail, string>, Unit>>();
            _currentAction = CurrentAction.Connect;
            _connectionParams = new ConnectionParams
            {
                IpAddress = ipAddress,
                Address = hostname,
                Port = port,
                Destination = destination,
                Peer = peer,
                Token = token,
                DefaultPing = defaultPing,
            };
            return _connectAuthorizeAwaiter;
        }

        // PORTED_RVA: 0x893e448
        public void Reconnect()
        {
            _logger.Info("Reconnect {0} CurrentState = {1} IsConnectionPeerCreated = {2}", _id, _currentState, IsConnectionPeerCreated);
            if (_currentState == NetworkClientConnectState.Closed && IsConnectionPeerCreated)
            {
                _connectAuthorizeAwaiter.Complete(new Left<ValueTuple<PeerConnectFail, string>, Unit>(new ValueTuple<PeerConnectFail, string>(PeerConnectFail.Canceled, "canceled")));
                _connectAuthorizeAwaiter = new Awaiter<IEither<ValueTuple<PeerConnectFail, string>, Unit>>();
                _currentAction = CurrentAction.Connect;
            }
        }

        // PORTED_RVA: 0x893e770
        public void Start()
        {
            bool isAddressSet = _connectionParams.Address != null;
            _logger.Info("Start {0} ConnectOnStart = {1} CurrentState = {2} IsAddressSet = {3}", _id, _connectOnStart, _currentState, isAddressSet);
            if (isAddressSet && _connectOnStart && _resumeOnStart)
            {
                _resumeOnStart = false;
                _connectAuthorizeAwaiter.Complete(new Left<ValueTuple<PeerConnectFail, string>, Unit>(new ValueTuple<PeerConnectFail, string>(PeerConnectFail.Canceled, "canceled")));
                _connectAuthorizeAwaiter = new Awaiter<IEither<ValueTuple<PeerConnectFail, string>, Unit>>();
                _currentAction = CurrentAction.Connect;
            }
        }

        // PORTED_RVA: 0x893eae8
        public void Stop()
        {
            _logger.Info("Stop {0} CurrentState = {1}", _id, _currentState);
            _resumeOnStart = _currentState != NetworkClientConnectState.Closed || !_connectAuthorizeAwaiter.IsCompleted;
            _connectionPeer?.Close();
        }

        // PORTED_RVA: 0x893ed3c
        public void Update()
        {
            switch (_currentAction)
            {
                case CurrentAction.Close:
                    _currentAction = CurrentAction.None;
                    _connectionPeer?.Close();
                    break;
                case CurrentAction.CloseNow:
                    _currentAction = CurrentAction.None;
                    _connectionPeer?.CloseNow();
                    break;
                case CurrentAction.Connect:
                    if (_currentState == NetworkClientConnectState.Connected)
                    {
                        _connectionPeer.Close();
                    }
                    else if (_currentState == NetworkClientConnectState.Closed)
                    {
                        _currentAction = CurrentAction.None;
                        _currentState = NetworkClientConnectState.Connecting;
                        _closeReason = "disconnected";
                        _serverHoldsUid = false;
                        InitPeer();
                        _connectionPeer.Connect(_connectionParams.Destination, _connectionParams.Peer, _connectionParams.Token);
                    }
                    break;
            }
        }

        // PORTED_RVA: 0x893f970
        public void Close(string reason)
        {
            _logger.Info("Close {0} Reason = {1} CurrentState = {2}", _id, reason, _currentState);
            _closeReason = reason;
            _currentAction = CurrentAction.Close;
        }

        // PORTED_RVA: 0x893fb64
        public void CloseNow(string reason)
        {
            _logger.Info("CloseNow {0} Reason = {1} CurrentState = {2}", _id, reason, _currentState);
            _closeReason = reason;
            _currentAction = CurrentAction.CloseNow;
        }

        // PORTED_RVA: 0x893fd58
        public void SendMessage(IMessage message, ICallbacks callbacks)
        {
            if (_currentState == NetworkClientConnectState.Connected)
            {
                ProxyCallbacks proxy = new ProxyCallbacks(ackValue => { }, OnMessageFail, callbacks);
                _connectionPeer.Request(message.To(_settings), proxy);
                MessageSent?.Invoke(message);
            }
            else
            {
                callbacks.Fail(_localFailValue);
            }
        }

        // PORTED_RVA: 0x8940064
        public void SendUnreliableMessage(IMessage message)
        {
            if (_currentState == NetworkClientConnectState.Connected)
            {
                _connectionPeer.UnreliableRequest(message.To(_settings));
            }
        }

        // PORTED_RVA: 0x89401a8
        private void OnMessageFail(IValue value)
        {
            if (value.AsString(null) == "timeout")
            {
                _currentAction = CurrentAction.Close;
            }
        }

        // PORTED_RVA: 0x8940280
        private void OnConnectionPeerOnErrorReceive(IConnectionPeer peer, IValue reason)
        {
            _logger.Warning("ConnectionPeerOnErrorReceived {0} Reason = {1}", _id, reason);
            string reasonStr = reason.AsString();
            _closeReason = reasonStr;
            if (reasonStr == "already_connected")
            {
                _serverHoldsUid = true;
                return;
            }

            _connectAuthorizeAwaiter.Complete(new Left<ValueTuple<PeerConnectFail, string>, Unit>(new ValueTuple<PeerConnectFail, string>(PeerConnectFail.ErrorReceived, reasonStr)));
            _currentAction = CurrentAction.Close;
        }

        // PORTED_RVA: 0x8940558
        private void OnConnectionPeerOnDisconnect(IConnectionPeer peer)
        {
            _logger.Info("Disconnected {0} CurrentState = {1}", _id, _currentState);
            _currentState = NetworkClientConnectState.Connecting;
            TransientDisconnected?.Invoke();
        }

        // PORTED_RVA: 0x8940718
        private void OnConnectionPeerOnClose(IConnectionPeer peer)
        {
            _logger.Info("Closed {0} CurrentState = {1}", _id, _currentState);
            _currentState = NetworkClientConnectState.Closed;
            PeerConnectFail fail = _serverHoldsUid ? PeerConnectFail.AlreadyConnected : PeerConnectFail.Closed;
            _connectAuthorizeAwaiter.Complete(new Left<ValueTuple<PeerConnectFail, string>, Unit>(new ValueTuple<PeerConnectFail, string>(fail, _closeReason)));
            TerminalClosed?.Invoke(_closeReason);
        }

        // PORTED_RVA: 0x8940988
        private void OnConnectionPeerOnConnecting(IConnectionPeer peer)
        {
            _logger.Info("Connecting {0} CurrentState = {1}", _id, _currentState);
            _currentState = NetworkClientConnectState.Connecting;
            Connecting?.Invoke();
        }

        // PORTED_RVA: 0x8940b48
        private void OnConnectionPeerOnAuthorizing(IConnectionPeer peer)
        {
            _logger.Info("Authorizing {0} CurrentState = {1}", _id, _currentState);
            _currentState = NetworkClientConnectState.Connecting;
        }

        // PORTED_RVA: 0x8940cf0
        private void OnConnectionPeerConnect(IConnectionPeer peer)
        {
            Connected?.Invoke();
        }

        // PORTED_RVA: 0x8940d0c
        private void OnConnectionPeerOnAuthorize(IConnectionPeer peer)
        {
            _logger.Info("Authorized {0}", _id);
            _serverHoldsUid = false;
            _currentState = NetworkClientConnectState.Connected;
            _connectAuthorizeAwaiter.Complete(new Right<ValueTuple<PeerConnectFail, string>, Unit>(Unit.unit));
            Authorized?.Invoke();
        }

        // PORTED_RVA: 0x8940f10
        private void OnConnectionPeerOnStatisticUpdate(IConnectionPeer peer, PeerNetworkStatistic networkStatistic)
        {
            StatisticUpdated?.Invoke(networkStatistic);
        }

        // PORTED_RVA: 0x8940f50
        private void OnConnectionPeerOnRequestReceive(IConnectionPeer peer, IValue value, ICallbacks callbacks)
        {
            RequestReceived?.Invoke(value, callbacks);
        }

        // PORTED_RVA: 0x8940f78
        private void OnConnectionPeerOnQualityUpdate(IConnectionPeer peer, int roundtriptime, float packetloss, int mtu)
        {
            QualityUpdated?.Invoke(roundtriptime, packetloss, mtu);
        }

        // PORTED_RVA: 0x8940fa0
        private void OnConnectionPeerConnectTimeout(IConnectionPeer peer)
        {
            _connectAuthorizeAwaiter.Complete(new Left<ValueTuple<PeerConnectFail, string>, Unit>(new ValueTuple<PeerConnectFail, string>(PeerConnectFail.Timeout, "timeout")));
        }

        // PORTED_RVA: 0x893efb4
        private void InitPeer()
        {
            if (_connectionPeer != null && _peerPort == _connectionParams.Port && _peerAddress == _connectionParams.Address)
            {
                return;
            }

            DestroyPeer();
            _logger.Info("Create peer {0}", _id);
            if (_lastRtt == 0 || _peerAddress != _connectionParams.Address)
            {
                _lastRtt = _connectionParams.DefaultPing;
            }

            _peerAddress = _connectionParams.Address;
            _peerPort = _connectionParams.Port;
            _connectionPeer = _connectionHost.Create(_connectionParams.IpAddress, _peerPort, _lastRtt);
            _connectionPeer.Connected += OnConnectionPeerConnect;
            _connectionPeer.Authorized += OnConnectionPeerOnAuthorize;
            _connectionPeer.Authorizing += OnConnectionPeerOnAuthorizing;
            _connectionPeer.Closed += OnConnectionPeerOnClose;
            _connectionPeer.Connecting += OnConnectionPeerOnConnecting;
            _connectionPeer.Disconnected += OnConnectionPeerOnDisconnect;
            _connectionPeer.ErrorReceived += OnConnectionPeerOnErrorReceive;
            _connectionPeer.QualityUpdated += OnConnectionPeerOnQualityUpdate;
            _connectionPeer.RequestReceived += OnConnectionPeerOnRequestReceive;
            _connectionPeer.StatisticUpdated += OnConnectionPeerOnStatisticUpdate;
            _connectionPeer.ConnectTimeout += OnConnectionPeerConnectTimeout;
        }

        // PORTED_RVA: 0x8941094
        private void DestroyPeer()
        {
            if (_connectionPeer == null)
            {
                return;
            }

            _logger.Info("Destroy peer {0}", _id);
            _connectionPeer.Connected -= OnConnectionPeerConnect;
            _connectionPeer.Authorized -= OnConnectionPeerOnAuthorize;
            _connectionPeer.Authorizing -= OnConnectionPeerOnAuthorizing;
            _connectionPeer.Closed -= OnConnectionPeerOnClose;
            _connectionPeer.Connecting -= OnConnectionPeerOnConnecting;
            _connectionPeer.Disconnected -= OnConnectionPeerOnDisconnect;
            _connectionPeer.ErrorReceived -= OnConnectionPeerOnErrorReceive;
            _connectionPeer.QualityUpdated -= OnConnectionPeerOnQualityUpdate;
            _connectionPeer.RequestReceived -= OnConnectionPeerOnRequestReceive;
            _connectionPeer.StatisticUpdated -= OnConnectionPeerOnStatisticUpdate;
            _connectionPeer.ConnectTimeout -= OnConnectionPeerConnectTimeout;
            _connectionPeer = null;
        }
    }
}
