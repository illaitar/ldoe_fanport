// PORTED_CLASS: Framework.Legacy.Udp.Wrapper.PeerWrapper
using System;
using System.Collections.Generic;
using ENet;
using Framework.Legacy.Core.Queue;

namespace Framework.Legacy.Udp.Wrapper
{
    public class PeerWrapper
    {
        private Peer? _peer;
        private readonly IQueue<Action> _incomingCommands;
        private readonly IQueue<Action> _outgoingCommands;
        private readonly IDictionary<Peer, PeerWrapper> _peers;
        private readonly int _statisticUpdateTime;
        private double _lastStatisticUpdateTime;
        private uint _roundTripTime;
        private uint _packetLoss;
        private uint _mtu;
        private readonly StatisticParameter _packetsSent = new StatisticParameter();
        private readonly StatisticParameter _packetsLost = new StatisticParameter();
        private readonly StatisticParameter _incomingDataTotal = new StatisticParameter();
        private readonly StatisticParameter _outgoingDataTotal = new StatisticParameter();

        // PORTED_RVA: 0x8908e50
        // PORTED_RVA: 0x8908eec
        public event PeerWrapperConnectedHandler Connected;

        // PORTED_RVA: 0x8908f88
        // PORTED_RVA: 0x8909024
        public event PeerWrapperDisconnectedHandler Disconnected;

        // PORTED_RVA: 0x89090c0
        // PORTED_RVA: 0x890915c
        public event PeerWrapperReceivedHandler Received;

        // PORTED_RVA: 0x89091f8
        // PORTED_RVA: 0x8909294
        public event PeerWrapperQualityUpdatedHandler QualityUpdated;

        // PORTED_RVA: 0x8909330
        // PORTED_RVA: 0x89093cc
        public event PeerWrapperStatisticUpdatedHandler StatisticUpdated;

        // PORTED_RVA: 0x89082d0
        public PeerWrapper(Peer peer, IQueue<Action> incomingCommands, IQueue<Action> outgoingCommands, IDictionary<Peer, PeerWrapper> peers, int statisticUpdateTime)
        {
            _peer = peer;
            _incomingCommands = incomingCommands;
            _outgoingCommands = outgoingCommands;
            _peers = peers;
            _statisticUpdateTime = statisticUpdateTime;
        }

        // PORTED_RVA: 0x89071f8
        // PORTED_RVA: 0x8909470
        // PORTED_RVA: 0x89099d0
        public void UpdateQuality()
        {
            Peer peer = _peer.Value;
            uint roundTripTime = peer.LastRoundTripTime;
            uint packetLoss = peer.PacketLoss;
            uint mtu = peer.Mtu;
            if (roundTripTime != _roundTripTime || packetLoss != _packetLoss || mtu != _mtu)
            {
                _roundTripTime = roundTripTime;
                _packetLoss = packetLoss;
                _mtu = mtu;
                EnqueueIncoming(() => CallQualityUpdated((int)roundTripTime, (float)packetLoss / 65536f * 100f, (int)mtu));
            }
        }

        // PORTED_RVA: 0x890734c
        // PORTED_RVA: 0x8909488
        // PORTED_RVA: 0x8909a28
        public void UpdateStatistic(double ts)
        {
            if (!_peer.HasValue)
            {
                return;
            }

            Peer peer = _peer.Value;
            _packetsSent.Update(peer.PacketsSent);
            _packetsLost.Update(peer.PacketsLost);
            _incomingDataTotal.Update(peer.IncomingDataTotal);
            _outgoingDataTotal.Update(peer.OutgoingDataTotal);
            if (ts - _lastStatisticUpdateTime > _statisticUpdateTime)
            {
                _lastStatisticUpdateTime = ts;
                PeerNetworkStatistic networkStatistic = new PeerNetworkStatistic(
                    (int)_packetsSent.Value,
                    (int)_packetsLost.Value,
                    (int)_incomingDataTotal.Value,
                    (int)_outgoingDataTotal.Value,
                    (int)peer.RoundTripTime,
                    (int)peer.LastRoundTripTime,
                    (int)peer.LowestRoundTripTime);
                EnqueueIncoming(() => CallStatisticUpdated(networkStatistic));
            }
        }

        // PORTED_RVA: 0x89094bc
        // PORTED_RVA: 0x89095a8
        // PORTED_RVA: 0x8909a74
        public void Send(byte channel, byte[] bytes, PacketFlags flags)
        {
            EnqueueOutgoing(() =>
            {
                if (_peer.HasValue)
                {
                    _peer.Value.Send(channel, bytes, flags);
                }
            });
        }

        // PORTED_RVA: 0x89095c0
        // PORTED_RVA: 0x890984c
        public void DisconnectNow()
        {
            EnqueueOutgoing(() =>
            {
                if (_peer.HasValue)
                {
                    Peer peer = _peer.Value;
                    peer.DisconnectNow(0u);
                    _peers.Remove(peer);
                    ReceiveDisconnected();
                }
            });
        }

        // PORTED_RVA: 0x8909640
        // PORTED_RVA: 0x8909958
        public void Disconnect()
        {
            EnqueueOutgoing(() =>
            {
                if (_peer.HasValue)
                {
                    _peer.Value.Disconnect(0u);
                }
            });
        }

        // PORTED_RVA: 0x8907edc
        public void ReceiveConnected()
        {
            EnqueueIncoming(CallConnected);
        }

        // PORTED_RVA: 0x8907da8
        public void ReceiveDisconnected()
        {
            _peer = null;
            EnqueueIncoming(CallDisconnected);
        }

        // PORTED_RVA: 0x8907f5c
        // PORTED_RVA: 0x89096c0
        // PORTED_RVA: 0x8909afc
        public void ReceiveMessage(byte channel, byte[] bytes)
        {
            EnqueueIncoming(() => CallReceived(channel, bytes));
        }

        // PORTED_RVA: 0x8909478
        private void EnqueueIncoming(Action command)
        {
            Enqueue(_incomingCommands, command);
        }

        // PORTED_RVA: 0x89095b0
        private void EnqueueOutgoing(Action command)
        {
            Enqueue(_outgoingCommands, command);
        }

        // PORTED_RVA: 0x89096c8
        private void Enqueue(IQueue<Action> queue, Action command)
        {
            queue.Enqueue(command);
        }

        // PORTED_RVA: 0x890976c
        private void CallConnected()
        {
            Connected?.Invoke(this);
        }

        // PORTED_RVA: 0x890978c
        private void CallDisconnected()
        {
            Disconnected?.Invoke(this);
        }

        // PORTED_RVA: 0x89097ac
        private void CallReceived(byte channel, byte[] bytes)
        {
            Received?.Invoke(this, channel, bytes);
        }

        // PORTED_RVA: 0x89097d8
        private void CallQualityUpdated(int roundTripTime, float packetLoss, int mtu)
        {
            QualityUpdated?.Invoke(this, roundTripTime, packetLoss, mtu);
        }

        // PORTED_RVA: 0x8909804
        private void CallStatisticUpdated(PeerNetworkStatistic networkStatistic)
        {
            StatisticUpdated?.Invoke(this, networkStatistic);
        }
    }
}
