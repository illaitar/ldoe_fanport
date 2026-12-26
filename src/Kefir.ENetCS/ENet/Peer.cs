// PORTED_CLASS: ENet.Peer
using System;
using ENetCS.NativeStructs;

namespace ENet
{
    public unsafe struct Peer
    {
        private ENetPeer* _peer;

        public uint Mtu
        {
            // PORTED_RVA: 0x88b0e7c
            get => _peer->mtu;
        }

        public uint RoundTripTime
        {
            // PORTED_RVA: 0x88b0e94
            get => _peer->roundTripTime;
            // PORTED_RVA: 0x88b0eac
            set => _peer->roundTripTime = value;
        }

        public uint LastRoundTripTime
        {
            // PORTED_RVA: 0x88b0ec4
            get => _peer->lastRoundTripTime;
            // PORTED_RVA: 0x88b0edc
            set => _peer->lastRoundTripTime = value;
        }

        public uint LowestRoundTripTime
        {
            // PORTED_RVA: 0x88b0ef4
            get => _peer->lowestRoundTripTime;
            // PORTED_RVA: 0x88b0f0c
            set => _peer->lowestRoundTripTime = value;
        }

        public uint PacketsLost
        {
            // PORTED_RVA: 0x88b0f24
            get => _peer->packetsLost;
        }

        public uint PacketLoss
        {
            // PORTED_RVA: 0x88b0f3c
            get => _peer->packetLoss;
        }

        public uint PacketsSent
        {
            // PORTED_RVA: 0x88b0f54
            get => _peer->packetsSent;
        }

        public uint IncomingDataTotal
        {
            // PORTED_RVA: 0x88b0f6c
            get => _peer->incomingDataTotal;
        }

        public uint OutgoingDataTotal
        {
            // PORTED_RVA: 0x88b0f84
            get => _peer->outgoingDataTotal;
        }

        public ENetPeer* NativeData
        {
            // PORTED_RVA: 0x88b0f9c
            get => _peer;
        }

        // PORTED_RVA: 0x88b0e74
        public Peer(ENetPeer* peer)
        {
            _peer = peer;
        }

        // PORTED_RVA: 0x88b0fa4
        private void CheckCreated()
        {
            if (_peer == null)
            {
                throw new InvalidOperationException("No native peer.");
            }
        }

        // PORTED_RVA: 0x88b0ffc
        public void ConfigureThrottle(uint interval, uint acceleration, uint deceleration)
        {
            CheckCreated();
            Native.enet_peer_throttle_configure(_peer, interval, acceleration, deceleration);
        }

        // PORTED_RVA: 0x88b103c
        public void SetTimeout(uint timeoutLimit, uint timeoutMinimum, uint timeoutMaximum)
        {
            CheckCreated();
            Native.enet_peer_timeout(_peer, timeoutLimit, timeoutMinimum, timeoutMaximum);
        }

        // PORTED_RVA: 0x88b107c
        public void Disconnect(uint data)
        {
            CheckCreated();
            Native.enet_peer_disconnect(_peer, data);
        }

        // PORTED_RVA: 0x88b10a4
        public void DisconnectNow(uint data)
        {
            CheckCreated();
            Native.enet_peer_disconnect_now(_peer, data);
        }

        // PORTED_RVA: 0x88b10cc
        public bool Send(byte channelID, byte[] data, PacketFlags flags)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }
            return Send(channelID, data, 0, data.Length, flags);
        }

        // PORTED_RVA: 0x88b112c
        public bool Send(byte channelID, byte[] data, int offset, int length, PacketFlags flags)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }
            using (Packet packet = default)
            {
                packet.Create(data, offset, length, flags);
                return Send(channelID, packet);
            }
        }

        // PORTED_RVA: 0x88b1250
        public bool Send(byte channelID, Packet packet)
        {
            CheckCreated();
            packet.CheckCreated();
            return Native.enet_peer_send(_peer, channelID, packet.NativeData) >= 0;
        }
    }
}
