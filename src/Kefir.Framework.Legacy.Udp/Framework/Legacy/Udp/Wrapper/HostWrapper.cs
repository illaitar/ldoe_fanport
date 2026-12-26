// PORTED_CLASS: Framework.Legacy.Udp.Wrapper.HostWrapper
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using ENet;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Queue;

namespace Framework.Legacy.Udp.Wrapper
{
    public class HostWrapper
    {
        private ENet.Host _host;
        private Thread _thread;
        private bool _isStarted;
        private bool _isBackgroundThreadRunning;
        private readonly IQueue<Action> _incomingCommands = new LockFreeQueue<Action>();
        private readonly IQueue<Action> _outgoingCommands = new LockFreeQueue<Action>();
        private readonly int _maxConnections;
        private readonly int _updateTime;
        private readonly int _timeoutMinimum;
        private readonly int _timeoutMaximum;
        private readonly int _throttleInterval;
        private readonly bool _isChecksumEnabled;
        private readonly bool _isStatisticEnabled;
        private readonly int _statisticUpdateTime;
        private readonly INow _now;
        private readonly IDictionary<Peer, PeerWrapper> _peers = new Dictionary<Peer, PeerWrapper>();

        // PORTED_RVA: 0x8905ffc
        // PORTED_RVA: 0x8906098
        public event HostWrapperStoppedHandler Stopped;

        // PORTED_RVA: 0x8906134
        // PORTED_RVA: 0x89061d0
        public event HostWrapperErrorReceivedHandler ErrorReceived;

        // PORTED_RVA: 0x890626c
        public HostWrapper(int maxConnections, int updateTime, int timeoutMinimum, int timeoutMaximum, int throttleInterval, bool isChecksumEnabled, bool isStatisticEnabled, int statisticUpdateTime, INow now)
        {
            _maxConnections = maxConnections;
            _updateTime = updateTime;
            _timeoutMinimum = timeoutMinimum;
            _timeoutMaximum = timeoutMaximum;
            _throttleInterval = throttleInterval;
            _isChecksumEnabled = isChecksumEnabled;
            _isStatisticEnabled = isStatisticEnabled;
            _statisticUpdateTime = statisticUpdateTime;
            _now = now;
        }

        // PORTED_RVA: 0x89063d8
        public bool Start(AddressFamily addressFamily)
        {
            if (_host != null)
            {
                return false;
            }

            Library.Initialize();
            _host = new ENet.Host();
            _host.Create(null, addressFamily, _maxConnections, 2);
            _host.Checksum(_isChecksumEnabled);
            _thread = new Thread(BackgroundThread)
            {
                IsBackground = true
            };
            _isStarted = true;
            _isBackgroundThreadRunning = true;
            _thread.Start();
            return true;
        }

        // PORTED_RVA: 0x8906548
        public void Stop()
        {
            _isStarted = false;
            EnqueueOutgoing(Dispose);
        }

        // PORTED_RVA: 0x89065dc
        // PORTED_RVA: 0x890672c
        // PORTED_RVA: 0x8908528
        public void Connect(IPAddress address, int port, int startRtt, Action<PeerWrapper> ack, Action fail)
        {
            if (_isStarted)
            {
                EnqueueOutgoing(() => SendConnect(address, port, (uint)startRtt, ack, fail));
            }
            else
            {
                fail();
            }
        }

        // PORTED_RVA: 0x8906734
        public void Update()
        {
            Execute(_incomingCommands);
        }

        // PORTED_RVA: 0x8906808
        // PORTED_RVA: 0x8907da0
        // PORTED_RVA: 0x890854c
        private void BackgroundThread()
        {
            try
            {
                bool isError = false;
                while (_isBackgroundThreadRunning)
                {
                    Execute(_outgoingCommands);
                    if (_peers.Count > 0)
                    {
                        foreach (PeerWrapper peer in _peers.Values)
                        {
                            peer.UpdateQuality();
                        }

                        if (_isStatisticEnabled)
                        {
                            double ts = _now.Get;
                            foreach (PeerWrapper peer in _peers.Values)
                            {
                                peer.UpdateStatistic(ts);
                            }
                        }

                        int result = _host.Service(_updateTime);
                        if (result < 0)
                        {
                            if (!isError)
                            {
                                EnqueueIncoming(CallErrorReceived);
                            }
                            else
                            {
                                Thread.Sleep(_updateTime);
                            }
                        }
                        else
                        {
                            while (_host.CheckEvents(out Event message) > 0)
                            {
                                switch (message.Type)
                                {
                                    case EventType.Connect:
                                        ConnectMessage(message);
                                        break;
                                    case EventType.Disconnect:
                                        DisconnectMessage(message);
                                        break;
                                    case EventType.Receive:
                                        ReceiveMessage(message);
                                        break;
                                }
                            }
                        }

                        isError = result < 0;
                    }
                    else
                    {
                        Thread.Sleep(_updateTime);
                    }
                }
            }
            catch (Exception e)
            {
                EnqueueIncoming(() => throw e);
            }

            EnqueueDisconnectAll();
            Clear();
        }

        // PORTED_RVA: 0x8907958
        private void EnqueueDisconnectAll()
        {
            foreach (PeerWrapper peer in _peers.Values)
            {
                peer.ReceiveDisconnected();
            }
        }

        // PORTED_RVA: 0x8907c70
        private void Clear()
        {
            _host.Dispose();
            Clear(_outgoingCommands);
            _peers.Clear();
            Library.Deinitialize();
            _host = null;
            EnqueueIncoming(CallStopped);
        }

        // PORTED_RVA: 0x89075cc
        private void ConnectMessage(Event message)
        {
            Peer peer = message.Peer;
            peer.ConfigureThrottle((uint)_throttleInterval, 2u, 0u);
            if (_peers.TryGetValue(peer, out PeerWrapper wrapper))
            {
                wrapper.ReceiveConnected();
            }
            else
            {
                peer.DisconnectNow(0u);
            }
        }

        // PORTED_RVA: 0x89076dc
        private void DisconnectMessage(Event message)
        {
            Peer peer = message.Peer;
            if (_peers.TryGetValue(peer, out PeerWrapper wrapper))
            {
                _peers.Remove(peer);
                wrapper.ReceiveDisconnected();
            }
        }

        // PORTED_RVA: 0x8907824
        private void ReceiveMessage(Event message)
        {
            Peer peer = message.Peer;
            Packet packet = message.Packet;
            if (_peers.TryGetValue(peer, out PeerWrapper wrapper))
            {
                wrapper.ReceiveMessage(message.ChannelID, packet.GetBytes());
            }

            packet.Dispose();
        }

        // PORTED_RVA: 0x8908040
        private void Dispose()
        {
            _isBackgroundThreadRunning = false;
        }

        // PORTED_RVA: 0x8908048
        // PORTED_RVA: 0x89082c8
        // PORTED_RVA: 0x890856c
        private void SendConnect(IPAddress address, int port, uint startRtt, Action<PeerWrapper> ack, Action fail)
        {
            Address enetAddress = new Address();
            enetAddress.SetHostIp(address);
            enetAddress.Port = (ushort)port;
            Peer peer = _host.Connect(enetAddress, 2, 0u);
            peer.SetTimeout(64u, (uint)_timeoutMinimum, (uint)_timeoutMaximum);
            if (startRtt != 0u)
            {
                peer.RoundTripTime = startRtt;
                peer.LastRoundTripTime = startRtt;
                peer.LowestRoundTripTime = startRtt;
            }

            PeerWrapper wrapper = new PeerWrapper(peer, _incomingCommands, _outgoingCommands, _peers, _statisticUpdateTime);
            _peers.Add(peer, wrapper);
            EnqueueIncoming(() => ack(wrapper));
        }

        // PORTED_RVA: 0x8907948
        private void EnqueueIncoming(Action command)
        {
            Enqueue(_incomingCommands, command);
        }

        // PORTED_RVA: 0x89065cc
        private void EnqueueOutgoing(Action command)
        {
            Enqueue(_outgoingCommands, command);
        }

        // PORTED_RVA: 0x8908444
        private void Enqueue(IQueue<Action> queue, Action command)
        {
            queue.Enqueue(command);
        }

        // PORTED_RVA: 0x890673c
        private void Execute(IQueue<Action> queue)
        {
            while (queue.Dequeue(out Action command))
            {
                command();
            }
        }

        // PORTED_RVA: 0x8907e2c
        private void Clear(IQueue<Action> queue)
        {
            while (queue.Dequeue(out Action _))
            {
            }
        }

        // PORTED_RVA: 0x89084e8
        private void CallStopped()
        {
            Stopped?.Invoke(this);
        }

        // PORTED_RVA: 0x8908508
        private void CallErrorReceived()
        {
            ErrorReceived?.Invoke(this);
        }
    }
}
