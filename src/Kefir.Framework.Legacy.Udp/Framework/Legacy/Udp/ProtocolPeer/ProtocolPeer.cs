// PORTED_CLASS: Framework.Legacy.Udp.ProtocolPeer.ProtocolPeer
using Framework.Legacy.Core.Format;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Udp.TransportPeer;
using Framework.Legacy.Udp.Wrapper;

namespace Framework.Legacy.Udp.ProtocolPeer
{
    public class ProtocolPeer : IProtocolPeer
    {
        private readonly IValue _authorize = new StringValue("authorize");
        private readonly IValue _response = new StringValue("response");
        private readonly IValue _request = new StringValue("request");
        private readonly ITransportPeer _peer;
        private readonly IFormat _format;

        // PORTED_RVA: 0x890ba30
        // PORTED_RVA: 0x890bacc
        public event ProtocolPeerConnectedHandler Connected;

        // PORTED_RVA: 0x890bb68
        // PORTED_RVA: 0x890bc04
        public event ProtocolPeerDisconnectedHandler Disconnected;

        // PORTED_RVA: 0x890bca0
        // PORTED_RVA: 0x890bd3c
        public event ProtocolPeerQualityUpdatedHandler QualityUpdated;

        // PORTED_RVA: 0x890bdd8
        // PORTED_RVA: 0x890be74
        public event ProtocolPeerStatisticUpdatedHandler StatisticUpdated;

        // PORTED_RVA: 0x890bf10
        // PORTED_RVA: 0x890bfac
        public event ProtocolPeerAuthorizedHandler Authorized;

        // PORTED_RVA: 0x890c048
        // PORTED_RVA: 0x890c0e4
        public event ProtocolPeerRequestReceivedHandler RequestReceived;

        // PORTED_RVA: 0x890c180
        // PORTED_RVA: 0x890c21c
        public event ProtocolPeerUnreliableRequestReceivedHandler UnreliableRequestReceived;

        // PORTED_RVA: 0x890c2b8
        // PORTED_RVA: 0x890c354
        public event ProtocolPeerResponseReceivedHandler AckReceived;

        // PORTED_RVA: 0x890c3f0
        // PORTED_RVA: 0x890c48c
        public event ProtocolPeerResponseReceivedHandler FailReceived;

        // PORTED_RVA: 0x890c528
        // PORTED_RVA: 0x890c5c4
        public event ProtocolPeerErrorReceivedHandler ErrorReceived;

        // PORTED_RVA: 0x890c660
        public ProtocolPeer(ITransportPeer peer, IFormat format)
        {
            _peer = peer;
            _format = format;
        }

        // PORTED_RVA: 0x890c79c
        public void Connect()
        {
            _peer.Connected += OnPeerConnected;
            _peer.Disconnected += OnPeerDisconnected;
            _peer.Received += OnPeerReceived;
            _peer.UnreliableReceived += OnPeerUnreliableReceived;
            _peer.QualityUpdated += OnPeerQualityUpdated;
            _peer.StatisticUpdated += OnPeerStatisticUpdated;
            _peer.Connect();
        }

        // PORTED_RVA: 0x890cc28
        public void DisconnectNow()
        {
            _peer.DisconnectNow();
        }

        // PORTED_RVA: 0x890cccc
        public void Disconnect()
        {
            _peer.Disconnect();
        }

        // PORTED_RVA: 0x890cd70
        public void Authorize(string destination, string peer, string token)
        {
            Send(new ListValue(new IValue[]
            {
                _authorize,
                new StringValue(destination),
                new StringValue(peer),
                new StringValue(token)
            }));
        }

        // PORTED_RVA: 0x890d07c
        public void Request(long id, IValue value)
        {
            Send(new TupleValue(new IValue[]
            {
                _request,
                new LongValue(id),
                value
            }));
        }

        // PORTED_RVA: 0x890d1f8
        public void UnreliableRequest(IValue value)
        {
            UnreliableSend(value);
        }

        // PORTED_RVA: 0x890d324
        public void Response(long id, IValue value)
        {
            Send(new ListValue(new IValue[]
            {
                _response,
                new LongValue(id),
                value
            }));
        }

        // PORTED_RVA: 0x890cf54
        private void Send(IValue value)
        {
            _peer.Send(_format.Encode(value));
        }

        // PORTED_RVA: 0x890d1fc
        private void UnreliableSend(IValue value)
        {
            _peer.UnreliableSend(_format.Encode(value));
        }

        // PORTED_RVA: 0x890d4a0
        private void OnPeerConnected(ITransportPeer peer)
        {
            CallConnected();
        }

        // PORTED_RVA: 0x890d4e0
        private void OnPeerDisconnected(ITransportPeer peer)
        {
            _peer.Connected -= OnPeerConnected;
            _peer.Disconnected -= OnPeerDisconnected;
            _peer.Received -= OnPeerReceived;
            _peer.UnreliableReceived -= OnPeerUnreliableReceived;
            _peer.QualityUpdated -= OnPeerQualityUpdated;
            _peer.StatisticUpdated -= OnPeerStatisticUpdated;
            CallDisconnected();
        }

        // PORTED_RVA: 0x890d95c
        private void OnPeerReceived(ITransportPeer peer, byte[] bytes)
        {
            IValue value = _format.Decode(bytes);
            string text = value[0].AsString();
            if (text == "request")
            {
                CallRequestReceived(value[1].AsLong(), value[2]);
            }
            else if (text == "ack")
            {
                CallAckReceived(value[1].AsLong(), value[2]);
            }
            else if (text == "fail")
            {
                CallFailReceived(value[1].AsLong(), value[2]);
            }
            else if (text == "authorized")
            {
                CallAuthorized();
            }
            else if (text == "error")
            {
                CallErrorReceived(value[1]);
            }
        }

        // PORTED_RVA: 0x890e0fc
        private void OnPeerUnreliableReceived(ITransportPeer peer, byte[] bytes)
        {
            CallUnreliableRequestReceived(_format.Decode(bytes));
        }

        // PORTED_RVA: 0x890e1fc
        private void OnPeerQualityUpdated(ITransportPeer peer, int roundTripTime, float packetLoss, int mtu)
        {
            CallQualityUpdated(roundTripTime, packetLoss, mtu);
        }

        // PORTED_RVA: 0x890e24c
        private void OnPeerStatisticUpdated(ITransportPeer peer, PeerNetworkStatistic networkStatistic)
        {
            CallStatisticUpdated(networkStatistic);
        }

        // PORTED_RVA: 0x890d4c0
        private void CallConnected()
        {
            Connected?.Invoke(this);
        }

        // PORTED_RVA: 0x890d93c
        private void CallDisconnected()
        {
            Disconnected?.Invoke(this);
        }

        // PORTED_RVA: 0x890e220
        private void CallQualityUpdated(int roundTripTime, float packetLoss, int mtu)
        {
            QualityUpdated?.Invoke(this, roundTripTime, packetLoss, mtu);
        }

        // PORTED_RVA: 0x890e290
        private void CallStatisticUpdated(PeerNetworkStatistic networkStatistic)
        {
            StatisticUpdated?.Invoke(this, networkStatistic);
        }

        // PORTED_RVA: 0x890e0b4
        private void CallAuthorized()
        {
            Authorized?.Invoke(this);
        }

        // PORTED_RVA: 0x890e030
        private void CallRequestReceived(long id, IValue value)
        {
            RequestReceived?.Invoke(this, id, value);
        }

        // PORTED_RVA: 0x890e1d4
        private void CallUnreliableRequestReceived(IValue value)
        {
            UnreliableRequestReceived?.Invoke(this, value);
        }

        // PORTED_RVA: 0x890e05c
        private void CallAckReceived(long id, IValue value)
        {
            AckReceived?.Invoke(this, id, value);
        }

        // PORTED_RVA: 0x890e088
        private void CallFailReceived(long id, IValue value)
        {
            FailReceived?.Invoke(this, id, value);
        }

        // PORTED_RVA: 0x890e0d4
        private void CallErrorReceived(IValue reason)
        {
            ErrorReceived?.Invoke(this, reason);
        }
    }
}
