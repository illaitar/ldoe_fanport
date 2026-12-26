// PORTED_CLASS: Framework.Legacy.Udp.NetworkPeer.NetworkPeer
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Udp.Callbacks;
using Framework.Legacy.Udp.Collection;
using Framework.Legacy.Udp.ProtocolPeer;
using Framework.Legacy.Udp.Wrapper;

namespace Framework.Legacy.Udp.NetworkPeer
{
    public class NetworkPeer : IUpdateNetworkPeer, INetworkPeer
    {
        private readonly IValue _timeoutMessage = new StringValue("timeout");
        private readonly IValue _disconnectMessage = new StringValue("disconnect");
        private readonly IValue _notConnectedMessage = new StringValue("not_connected");
        private readonly IProtocolPeer _peer;
        private readonly INow _now;
        private readonly int _timeout;
        private readonly ISetCollection<IUpdateNetworkPeer> _collection;
        private bool _isConnected;
        private long _count;
        private readonly IDictionary<long, LinkedListNode<Tuple<long, ICallbacks, long>>> _requests = new Dictionary<long, LinkedListNode<Tuple<long, ICallbacks, long>>>();
        private readonly LinkedList<Tuple<long, ICallbacks, long>> _sent = new LinkedList<Tuple<long, ICallbacks, long>>();

        // PORTED_RVA: 0x890ebf4
        // PORTED_RVA: 0x890ec90
        public event NetworkPeerConnectedHandler Connected;

        // PORTED_RVA: 0x890ed2c
        // PORTED_RVA: 0x890edc8
        public event NetworkPeerDisconnectedHandler Disconnected;

        // PORTED_RVA: 0x890ee64
        // PORTED_RVA: 0x890ef00
        public event NetworkPeerQualityUpdatedHandler QualityUpdated;

        // PORTED_RVA: 0x890ef9c
        // PORTED_RVA: 0x890f038
        public event NetworkPeerStatisticUpdatedHandler StatisticUpdated;

        // PORTED_RVA: 0x890f0d4
        // PORTED_RVA: 0x890f170
        public event NetworkPeerAuthorizedHandler Authorized;

        // PORTED_RVA: 0x890f20c
        // PORTED_RVA: 0x890f2a8
        public event NetworkPeerRequestReceivedHandler RequestReceived;

        // PORTED_RVA: 0x890f344
        // PORTED_RVA: 0x890f3e0
        public event NetworkPeerUnreliableRequestReceivedHandler UnreliableRequestReceived;

        // PORTED_RVA: 0x890f47c
        // PORTED_RVA: 0x890f518
        public event NetworkPeerErrorReceivedHandler ErrorReceived;

        // PORTED_RVA: 0x890f5b4
        public NetworkPeer(IProtocolPeer peer, INow now, int timeout, ISetCollection<IUpdateNetworkPeer> collection)
        {
            _peer = peer;
            _now = now;
            _timeout = timeout;
            _collection = collection;
        }

        // PORTED_RVA: 0x890f7ac
        public void Connect()
        {
            _peer.Connected += OnPeerConnected;
            _peer.Disconnected += OnPeerDisconnected;
            _peer.Authorized += OnPeerAuthorized;
            _peer.RequestReceived += OnPeerRequestReceived;
            _peer.UnreliableRequestReceived += OnPeerUnreliableRequestReceived;
            _peer.AckReceived += OnPeerAckReceived;
            _peer.FailReceived += OnPeerFailReceived;
            _peer.ErrorReceived += OnPeerErrorReceived;
            _peer.QualityUpdated += OnPeerQualityUpdated;
            _peer.StatisticUpdated += OnPeerStatisticUpdated;
            _peer.Connect();
        }

        // PORTED_RVA: 0x890fed8
        public void DisconnectNow()
        {
            _peer.DisconnectNow();
        }

        // PORTED_RVA: 0x890ff7c
        public void Disconnect()
        {
            _peer.Disconnect();
        }

        // PORTED_RVA: 0x8910020
        public void Authorize(string destination, string peer, string token)
        {
            _peer.Authorize(destination, peer, token);
        }

        // PORTED_RVA: 0x89100e4
        public void Request(IValue value, ICallbacks callbacks)
        {
            if (!_isConnected)
            {
                callbacks.Fail(_notConnectedMessage);
                return;
            }
            Tuple<long, ICallbacks, long> value2 = new Tuple<long, ICallbacks, long>((long)_now.Get, callbacks, _count);
            LinkedListNode<Tuple<long, ICallbacks, long>> value3 = _sent.AddLast(value2);
            _requests.Add(_count, value3);
            _peer.Request(_count, value);
            _count++;
        }

        // PORTED_RVA: 0x89103f4
        public void UnreliableRequest(IValue value)
        {
            _peer.UnreliableRequest(value);
        }

        // PORTED_RVA: 0x89104a0
        public void Update()
        {
            while (_sent.Count > 0)
            {
                LinkedListNode<Tuple<long, ICallbacks, long>> first = _sent.First;
                Tuple<long, ICallbacks, long> value = first.Value;
                if ((long)_now.Get < value.Item1 + _timeout)
                {
                    break;
                }
                Fail(first, value, _timeoutMessage);
            }
        }

        // PORTED_RVA: 0x8910770
        private void Clear()
        {
            while (_sent.Count > 0)
            {
                LinkedListNode<Tuple<long, ICallbacks, long>> first = _sent.First;
                Fail(first, first.Value, _disconnectMessage);
            }
        }

        // PORTED_RVA: 0x89107f4
        private void ReceiveAck(long id, IValue value)
        {
            if (_requests.TryGetValue(id, out LinkedListNode<Tuple<long, ICallbacks, long>> value2))
            {
                _sent.Remove(value2);
                _requests.Remove(id);
                value2.Value.Item2.Ack(value);
            }
        }

        // PORTED_RVA: 0x89109f4
        private void ReceiveFail(long id, IValue value)
        {
            if (_requests.TryGetValue(id, out LinkedListNode<Tuple<long, ICallbacks, long>> value2))
            {
                _sent.Remove(value2);
                _requests.Remove(id);
                value2.Value.Item2.Fail(value);
            }
        }

        // PORTED_RVA: 0x89105f0
        private void Fail(LinkedListNode<Tuple<long, ICallbacks, long>> node, Tuple<long, ICallbacks, long> tuple, IValue message)
        {
            _sent.Remove(node);
            _requests.Remove(tuple.Item3);
            tuple.Item2.Fail(message);
        }

        // PORTED_RVA: 0x8910bf8
        private void OnPeerConnected(IProtocolPeer peer)
        {
            _isConnected = true;
            _collection.Add(this);
            CallConnected();
        }

        // PORTED_RVA: 0x8910cec
        private void OnPeerDisconnected(IProtocolPeer peer)
        {
            _isConnected = false;
            _peer.Connected -= OnPeerConnected;
            _peer.Disconnected -= OnPeerDisconnected;
            _peer.Authorized -= OnPeerAuthorized;
            _peer.RequestReceived -= OnPeerRequestReceived;
            _peer.UnreliableRequestReceived -= OnPeerUnreliableRequestReceived;
            _peer.AckReceived -= OnPeerAckReceived;
            _peer.FailReceived -= OnPeerFailReceived;
            _peer.ErrorReceived -= OnPeerErrorReceived;
            _peer.QualityUpdated -= OnPeerQualityUpdated;
            _peer.StatisticUpdated -= OnPeerStatisticUpdated;
            Clear();
            _collection.Remove(this);
            CallDisconnected();
        }

        // PORTED_RVA: 0x8911490
        private void OnPeerAuthorized(IProtocolPeer peer)
        {
            CallAuthorized();
        }

        // PORTED_RVA: 0x89114d0
        private void OnPeerRequestReceived(IProtocolPeer peer, long id, IValue value)
        {
            CallRequestReceived(value, new UdpNetworkCallbacks(id, _peer.Response));
        }

        // PORTED_RVA: 0x8911690
        private void OnPeerUnreliableRequestReceived(IProtocolPeer peer, IValue value)
        {
            CallUnreliableRequestReceived(value);
        }

        // PORTED_RVA: 0x89116d8
        private void OnPeerAckReceived(IProtocolPeer peer, long id, IValue value)
        {
            ReceiveAck(id, value);
        }

        // PORTED_RVA: 0x89116e4
        private void OnPeerFailReceived(IProtocolPeer peer, long id, IValue value)
        {
            ReceiveFail(id, value);
        }

        // PORTED_RVA: 0x89116f0
        private void OnPeerErrorReceived(IProtocolPeer peer, IValue error)
        {
            CallErrorReceived(error);
        }

        // PORTED_RVA: 0x8911738
        private void OnPeerQualityUpdated(IProtocolPeer peer, int roundTripTime, float packetLoss, int mtu)
        {
            CallQualityUpdated(roundTripTime, packetLoss, mtu);
        }

        // PORTED_RVA: 0x8911788
        private void OnPeerStatisticUpdated(IProtocolPeer peer, PeerNetworkStatistic networkStatistic)
        {
            CallStatisticUpdated(networkStatistic);
        }

        // PORTED_RVA: 0x8910ccc
        private void CallConnected()
        {
            Connected?.Invoke(this);
        }

        // PORTED_RVA: 0x8911470
        private void CallDisconnected()
        {
            Disconnected?.Invoke(this);
        }

        // PORTED_RVA: 0x891175c
        private void CallQualityUpdated(int roundTripTime, float packetLoss, int mtu)
        {
            QualityUpdated?.Invoke(this, roundTripTime, packetLoss, mtu);
        }

        // PORTED_RVA: 0x89117cc
        private void CallStatisticUpdated(PeerNetworkStatistic networkStatistic)
        {
            StatisticUpdated?.Invoke(this, networkStatistic);
        }

        // PORTED_RVA: 0x89114b0
        private void CallAuthorized()
        {
            Authorized?.Invoke(this);
        }

        // PORTED_RVA: 0x8911664
        private void CallRequestReceived(IValue value, ICallbacks callbacks)
        {
            RequestReceived?.Invoke(this, value, callbacks);
        }

        // PORTED_RVA: 0x89116b0
        private void CallUnreliableRequestReceived(IValue value)
        {
            UnreliableRequestReceived?.Invoke(this, value);
        }

        // PORTED_RVA: 0x8911710
        private void CallErrorReceived(IValue reason)
        {
            ErrorReceived?.Invoke(this, reason);
        }
    }
}
