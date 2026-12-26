using System;
using Assets.Core.Extensions;
using Assets.ThirdParty.NetworkStatistic;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Custom.Async;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Network;
using LdoeClient.Utils;

namespace Assets.Core.Manager.BtlConnectManager
{
    public class ClientUdpWrapper : UdpWrapper
    {
        private readonly IAnalyticsManager _analyticsManager;
        private readonly LogCounter _connectCounter;
        private readonly bool _enablePingStatistic;
        private readonly INetworkClientPeer _networkPeer;
        private readonly INetworkStatistic _statistic;

        public event Action<IMessage> MessageSent;
        public event Action<IMessage> UnreliableMessageSent;

        public override INetworkStatistic Statistic => _statistic;
        public override bool IsAuthenticated => _networkPeer.ConnectState == NetworkClientConnectState.Connected;
        public override string Connection => _networkPeer.Id;
        public override NetworkClientConnectState ConnectState => _networkPeer.ConnectState;

        public ClientUdpWrapper(
            INetworkClientPeer networkPeer,
            IAnalyticsManager analyticsManager,
            INow now,
            LogCounter connectCounter,
            bool enableFullStatistics,
            bool enablePingStatistic)
        {
            _networkPeer = networkPeer;
            _analyticsManager = analyticsManager;
            _connectCounter = connectCounter;
            _enablePingStatistic = enablePingStatistic;
            AddEventListeners();
            if (enablePingStatistic)
            {
                _statistic = new NetworkStatistic(networkPeer, now, 60000.0);
                _statistic.SetActive(enableFullStatistics);
            }
        }

        public override async IAwaiter<IEither<ValueTuple<PeerConnectFail, string>, Unit>> Connect(
            string hostname,
            int port,
            string destination,
            string peer,
            string token,
            int defaultPing)
        {
            return await _networkPeer.Connect(hostname, null, port, destination, peer, token, defaultPing);
        }

        public override void Reconnect()
        {
            _networkPeer.Reconnect();
        }

        public override void SendMessage(IMessage message, ICallbacks callbacks)
        {
            StringProxyCallbacks proxyCallbacks = new StringProxyCallbacks(
                message.GetExtendedType(),
                OnMessageAcked,
                OnMessageFailed,
                callbacks);
            _networkPeer.SendMessage(message, proxyCallbacks);
            MessageSent?.Invoke(message);
        }

        public override void SendUnreliableMessage(IMessage message)
        {
            _networkPeer.SendUnreliableMessage(message);
            UnreliableMessageSent?.Invoke(message);
        }

        public override void Close(string reason)
        {
            _networkPeer.Close(reason);
        }

        public override void CloseNow(string reason)
        {
            _networkPeer.CloseNow(reason);
        }

        public override bool IsConnectionParamsEquals(string address, int port, string token)
        {
            return _networkPeer.Address == address
                && _networkPeer.Port == port
                && _networkPeer.Token == token;
        }

        private void OnConnecting()
        {
            if (_connectCounter != null)
            {
                _connectCounter.Inc();
            }
            CallConnecting();
        }

        private void OnConnected()
        {
            if (_connectCounter != null)
            {
                _connectCounter.Call();
            }
        }

        private void OnAuthorized()
        {
            CallAuthorized();
        }

        private void OnQualityUpdated(int roundTripTime, float packetLoss, int mtu)
        {
            CallLatencyUpdated(roundTripTime);
            if (_statistic != null)
            {
                _statistic.SetLatency(roundTripTime, packetLoss, mtu);
            }
        }

        private void OnClosed(string reason)
        {
            CallClosed(reason);
        }

        private void OnRequestReceived(IValue value, ICallbacks callbacks)
        {
            CallRequestReceived(value, callbacks);
        }

        private void OnDisconnected()
        {
            CallDisconnected();
        }

        private void OnMessageSent(IMessage message)
        {
            _analyticsManager.SendRequestTrack(message.GetExtendedType(), "send");
        }

        private void OnMessageAcked(string messageType, IValue value)
        {
            _analyticsManager.SendRequestTrack(messageType, "ack");
        }

        private void OnMessageFailed(string messageType, IValue value)
        {
            _analyticsManager.SendRequestTrackResult(messageType, "fail", value.AsString(value.ToString()));
        }

        private void AddEventListeners()
        {
            _networkPeer.Connecting += OnConnecting;
            _networkPeer.Connected += OnConnected;
            _networkPeer.TransientDisconnected += OnDisconnected;
            _networkPeer.Authorized += OnAuthorized;
            _networkPeer.RequestReceived += OnRequestReceived;
            _networkPeer.TerminalClosed += OnClosed;
            _networkPeer.MessageSent += OnMessageSent;
            if (_enablePingStatistic)
            {
                _networkPeer.QualityUpdated += OnQualityUpdated;
            }
        }

        private void RemoveEventListeners()
        {
            _networkPeer.Connecting -= OnConnecting;
            _networkPeer.Connected -= OnConnected;
            _networkPeer.TransientDisconnected -= OnDisconnected;
            _networkPeer.Authorized -= OnAuthorized;
            _networkPeer.RequestReceived -= OnRequestReceived;
            _networkPeer.TerminalClosed -= OnClosed;
            _networkPeer.MessageSent -= OnMessageSent;
            if (_enablePingStatistic)
            {
                _networkPeer.QualityUpdated -= OnQualityUpdated;
            }
        }
    }
}
