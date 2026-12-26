// PORTED_CLASS: Framework.Legacy.Udp.Wrapper.PeerNetworkStatistic
namespace Framework.Legacy.Udp.Wrapper
{
    public readonly struct PeerNetworkStatistic
    {
        // PORTED_RVA: 0x8908590
        public int PacketsSent { get; }

        // PORTED_RVA: 0x8908598
        public int PacketsLost { get; }

        // PORTED_RVA: 0x89085a0
        public int IncomingDataTotal { get; }

        // PORTED_RVA: 0x89085a8
        public int OutgoingDataTotal { get; }

        // PORTED_RVA: 0x89085b0
        public int RoundTripTime { get; }

        // PORTED_RVA: 0x89085b8
        public int LastRoundTripTime { get; }

        // PORTED_RVA: 0x89085c0
        public int LowestRoundTripTime { get; }

        // PORTED_RVA: 0x89085c8
        public PeerNetworkStatistic(int packetsSent, int packetsLost, int incomingDataTotal, int outgoingDataTotal, int roundTripTime, int lastRoundTripTime, int lowestRoundTripTime)
        {
            PacketsSent = packetsSent;
            PacketsLost = packetsLost;
            IncomingDataTotal = incomingDataTotal;
            OutgoingDataTotal = outgoingDataTotal;
            RoundTripTime = roundTripTime;
            LastRoundTripTime = lastRoundTripTime;
            LowestRoundTripTime = lowestRoundTripTime;
        }

        // PORTED_RVA: 0x89085dc
        public override string ToString()
        {
            return $"PacketsSent {PacketsSent} PacketsLost {PacketsLost} IncomingDataTotal {IncomingDataTotal} OutgoingDataTotal {OutgoingDataTotal} RoundTripTime {RoundTripTime} LastRoundTripTime {LastRoundTripTime} LowestRoundTripTime {LowestRoundTripTime}";
        }
    }
}
