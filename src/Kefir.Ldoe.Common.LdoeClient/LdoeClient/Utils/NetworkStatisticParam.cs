// PORTED_CLASS: LdoeClient.Utils.NetworkStatisticParam
namespace LdoeClient.Utils
{
    public struct NetworkStatisticParam
    {
        // PORTED_RVA: 0x89233f0
        public double Ping { get; }

        // PORTED_RVA: 0x89233f8
        public int OutgoingTraffic { get; }

        // PORTED_RVA: 0x8923400
        public int IngoingTraffic { get; }

        // PORTED_RVA: 0x8923408
        public int AverageOutgoingTraffic { get; }

        // PORTED_RVA: 0x8923410
        public int AverageIngoingTraffic { get; }

        // PORTED_RVA: 0x8923418
        public string ClusterId { get; }

        // PORTED_RVA: 0x8923420
        public double PacketLost { get; }

        // PORTED_RVA: 0x8923428
        public double EnetPacketLost { get; }

        // PORTED_RVA: 0x8923430
        public double AveragePacketLost { get; }

        // PORTED_RVA: 0x8923438
        public double Jitter { get; }

        // PORTED_RVA: 0x8923440
        public int Mtu { get; }

        // PORTED_RVA: 0x8923448
        public NetworkStatisticParam(double ping, int outgoingTraffic, int ingoingTraffic, int averageOutgoingTraffic, int averageIngoingTraffic, double packetLost, double enetPacketLost, double averagePacketLost, double jitter, string clusterIdr, int mtu)
        {
            Ping = ping;
            OutgoingTraffic = outgoingTraffic;
            IngoingTraffic = ingoingTraffic;
            AverageOutgoingTraffic = averageOutgoingTraffic;
            AverageIngoingTraffic = averageIngoingTraffic;
            ClusterId = clusterIdr;
            PacketLost = packetLost;
            EnetPacketLost = enetPacketLost;
            AveragePacketLost = averagePacketLost;
            Jitter = jitter;
            Mtu = mtu;
        }
    }
}
