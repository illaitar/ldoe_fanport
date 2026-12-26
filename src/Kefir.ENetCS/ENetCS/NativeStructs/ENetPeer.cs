// PORTED_CLASS: ENetCS.NativeStructs.ENetPeer
using System;
using System.Runtime.InteropServices;
using ENet;

namespace ENetCS.NativeStructs
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct ENetPeer
    {
        public ENetListNode dispatchList;
        public ENetHost* host;
        public ushort outgoingPeerID;
        public ushort incomingPeerID;
        public uint connectID;
        public byte outgoingSessionID;
        public byte incomingSessionID;
        public ENetAddress address;
        public IntPtr data;
        public PeerState state;
        public ENetChannel* channels;
        public byte channelcount;
        public uint incomingBandwidth;
        public uint outgoingBandwidth;
        public uint incomingBandwidthThrottleEpoch;
        public uint outgoingBandwidthThrottleEpoch;
        public uint incomingDataTotal;
        public uint outgoingDataTotal;
        public uint lastSendTime;
        public uint lastReceiveTime;
        public uint nextTimeout;
        public uint earliestTimeout;
        public uint packetLossEpoch;
        public uint packetsSent;
        public uint packetsLost;
        public uint packetLoss;
        public uint packetLossVariance;
        public uint packetThrottle;
        public uint packetThrottleLimit;
        public uint packetThrottleCounter;
        public uint packetThrottleEpoch;
        public uint packetThrottleAcceleration;
        public uint packetThrottleDeceleration;
        public uint packetThrottleInterval;
        public uint pingInterval;
        public uint timeoutLimit;
        public uint timeoutMinimum;
        public uint timeoutMaximum;
        public uint lastRoundTripTime;
        public uint lowestRoundTripTime;
        public uint lastRoundTripTimeVariance;
        public uint highestRoundTripTimeVariance;
        public uint roundTripTime;
        public uint roundTripTimeVariance;
        public uint mtu;
        public uint windowSize;
        public uint reliableDataInTransit;
        public ushort outgoingReliableSequenceNumber;
        public ENetList* acknowledgements;
        public ENetList* sentReliableCommands;
        public ENetList* sentUnreliableCommands;
        public ENetList* outgoingReliableCommands;
        public ENetList* outgoingUnreliableCommands;
        public ENetList* dispatchedCommands;
        public int needsDispatch;
        public ushort incomingUnsequencedGroup;
        public ushort outgoingUnsequencedGroup;
        public uint unsequencedWindow;
        public uint eventData;
    }
}
