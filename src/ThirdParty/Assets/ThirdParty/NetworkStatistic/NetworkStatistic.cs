// PORTED_CLASS: Assets.ThirdParty.NetworkStatistic.NetworkStatistic
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Udp.Wrapper;
using LdoeClient.Network;
using LdoeClient.Utils;

namespace Assets.ThirdParty.NetworkStatistic
{
    public class NetworkStatistic : INetworkStatistic
    {
        private readonly Queue<int> _queuePing = new Queue<int>();
        private readonly INetworkClientPeer _networkPeer;
        private readonly INow _now;
        private readonly double _averageTime;
        private readonly int _timePeriodPing = 30000;
        private readonly double _pingInterval = 100.0;
        private readonly int _queryCountMax;
        private bool _active;
        private int _lastLatency;
        private double _currentTime;
        private int _packetsSent;
        private int _buffersPacketSent;
        private int _packetsLost;
        private int _buffersPacketLost;
        private int _averagePacketsSend;
        private int _averagePacketsLost;
        private double _averageJitter;
        private int _bytesSend;
        private int _bufferBytesSend;
        private int _bytesReceive;
        private int _bufferBytesReceive;
        private int _averageBytesSend;
        private int _averageBytesReceive;
        private double _ping;
        private float _packetLoss;
        private string _expectedCluster;
        private string _realCluster;
        private readonly Queue<NetworkParameterTick> _queueParameter = new Queue<NetworkParameterTick>();
        private int _mtu;
        private bool _defaultCluster;

        // PORTED_RVA: 0x95912b4
        public NetworkStatistic(INetworkClientPeer networkPeer, INow now, double averageTime)
        {
            _networkPeer = networkPeer;
            _now = now;
            _averageTime = averageTime;
            SetActive(true);
            _queryCountMax = (int)((double)_timePeriodPing / _pingInterval);
            AddEventListeners();
        }

        // PORTED_RVA: 0x95916a8
        private void NetworkOnDisconnected()
        {
            _bufferBytesReceive = _bytesReceive;
            _bufferBytesSend = _bytesSend;
            _buffersPacketSent = _packetsSent;
            _buffersPacketLost = _packetsLost;
        }

        // PORTED_RVA: 0x95916cc
        private void NetworkOnStatisticUpdated(PeerNetworkStatistic networkStatistic)
        {
            int newPacketsSent = _buffersPacketSent + networkStatistic.PacketsSent;
            int deltaPacketsSent = newPacketsSent - _packetsSent;
            _packetsSent = newPacketsSent;

            int newPacketsLost = _buffersPacketLost + networkStatistic.PacketsLost;
            int deltaPacketsLost = newPacketsLost - _packetsLost;
            _packetsLost = newPacketsLost;

            _averagePacketsSend += deltaPacketsSent;
            _averagePacketsLost += deltaPacketsLost;

            int newBytesReceive = _bufferBytesReceive + networkStatistic.IncomingDataTotal;
            int deltaBytesReceive = newBytesReceive - _bytesReceive;
            _bytesReceive = newBytesReceive;

            int newBytesSend = _bufferBytesSend + networkStatistic.OutgoingDataTotal;
            int deltaBytesSend = newBytesSend - _bytesSend;
            _bytesSend = newBytesSend;

            _averageBytesSend += deltaBytesSend;
            _averageBytesReceive += deltaBytesReceive;

            double jitter = Math.Abs(_ping - (double)_lastLatency);
            _ping = _lastLatency;
            _averageJitter += jitter;

            _queueParameter.Enqueue(new NetworkParameterTick(deltaPacketsSent, deltaPacketsLost, deltaBytesReceive, deltaBytesSend, jitter, _now.Get));

            if (_queueParameter.Count > 0)
            {
                while (_now.Get - _queueParameter.Peek().Time > _averageTime)
                {
                    NetworkParameterTick tick = _queueParameter.Dequeue();
                    _averageBytesSend -= tick.BytesSend;
                    _averageBytesReceive -= tick.BytesReceive;
                    _averagePacketsSend -= tick.PacketSend;
                    _averagePacketsLost -= tick.PacketLost;
                    _averageJitter -= tick.Jitter;
                }
            }
        }

        // PORTED_RVA: 0x9591420
        public void SetActive(bool active)
        {
            if (_active != active)
            {
                _active = active;
                if (!_active)
                {
                    Reset();
                }
                else
                {
                    _currentTime = _now.Get;
                }
            }
        }

        // PORTED_RVA: 0x95919ac
        private void Reset()
        {
            _averageBytesSend = 0;
            _averageBytesReceive = 0;
            _bytesReceive = 0;
            _bufferBytesReceive = 0;
            _bytesSend = 0;
            _bufferBytesSend = 0;
            _averageJitter = 0.0;
            _averagePacketsSend = 0;
            _averagePacketsLost = 0;
            _packetsLost = 0;
            _buffersPacketLost = 0;
            _packetsSent = 0;
            _buffersPacketSent = 0;
            _queueParameter.Clear();
        }

        // PORTED_RVA: 0x9591a10
        public void SetLatency(int latency, float packetLoss, int mtu)
        {
            if (latency > 0 && _active)
            {
                AddLatency();
                _lastLatency = latency;
            }

            _packetLoss = packetLoss;
            _mtu = mtu;
        }

        // PORTED_RVA: 0x9591c74
        public void SetRealCluster(string clusterId)
        {
            _realCluster = clusterId;
        }

        // PORTED_RVA: 0x9591c7c
        public int GetForcedCluster()
        {
            if (_realCluster != _expectedCluster)
            {
                return 1;
            }

            return _defaultCluster ? 2 : 0;
        }

        // PORTED_RVA: 0x9591cb0
        public void SetExpectedCluster(string clusterId, bool defaultCluster)
        {
            _expectedCluster = clusterId;
            _defaultCluster = defaultCluster;
        }

        // PORTED_RVA: 0x9591a60
        private void AddLatency()
        {
            double now = _now.Get;
            if (_lastLatency != 0)
            {
                int count = (int)Math.Round((now - _currentTime) / _pingInterval);
                for (int i = 0; i < count; i++)
                {
                    _queuePing.Enqueue(_lastLatency);
                }

                int excess = _queuePing.Count - _queryCountMax;
                for (int i = 0; i < excess; i++)
                {
                    _queuePing.Dequeue();
                }
            }

            _currentTime = now;
        }

        // PORTED_RVA: 0x9591cdc
        public void Clear()
        {
            _queuePing.Clear();
        }

        // PORTED_RVA: 0x9591d2c
        public NetworkStatisticParam GetParam()
        {
            return new NetworkStatisticParam(
                _ping,
                _bytesSend,
                _bytesReceive,
                _averageBytesSend,
                _averageBytesReceive,
                (double)_packetsLost / (double)_packetsSent,
                (double)_packetLoss,
                (double)_averagePacketsLost / (double)_averagePacketsSend,
                _averageJitter / (double)_queueParameter.Count,
                _realCluster,
                _mtu);
        }

        // PORTED_RVA: 0x9591de0
        public bool Check()
        {
            return _queuePing.Count > 0;
        }

        // PORTED_RVA: 0x9591e30
        public int GetLastPing()
        {
            AddLatency();
            return _queuePing.Peek();
        }

        // PORTED_RVA: 0x9591e88
        public int GetPercentile(double level)
        {
            if (_queuePing.Count <= 0)
            {
                return 0;
            }

            List<int> list = new List<int>();
            foreach (int item in _queuePing)
            {
                list.Add(item);
            }

            int[] array = list.ToArray();
            Array.Sort(array);
            int index = (int)((double)array.Length / 100.0 * level);
            return array[index];
        }

        // PORTED_RVA: 0x9592148
        public float GetPacketLoss()
        {
            return _packetLoss / 65536f * 100f;
        }

        // PORTED_RVA: 0x9592168
        public string Cluster()
        {
            return _realCluster ?? _expectedCluster;
        }

        // PORTED_RVA: 0x9592180
        public int GetMtu()
        {
            return _mtu;
        }

        // PORTED_RVA: 0x9591500
        private void AddEventListeners()
        {
            _networkPeer.StatisticUpdated += NetworkOnStatisticUpdated;
            _networkPeer.TransientDisconnected += NetworkOnDisconnected;
        }

        // PORTED_RVA: 0x9592188
        private void RemoveEventListeners()
        {
            _networkPeer.StatisticUpdated -= NetworkOnStatisticUpdated;
            _networkPeer.TransientDisconnected -= NetworkOnDisconnected;
        }
    }
}
