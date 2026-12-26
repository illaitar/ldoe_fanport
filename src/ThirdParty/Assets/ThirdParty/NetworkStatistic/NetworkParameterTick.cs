// PORTED_CLASS: Assets.ThirdParty.NetworkStatistic.NetworkParameterTick
namespace Assets.ThirdParty.NetworkStatistic
{
    public struct NetworkParameterTick
    {
        // PORTED_RVA: 0x9592330
        public int PacketSend { get; }
        // PORTED_RVA: 0x9592338
        public int PacketLost { get; }
        // PORTED_RVA: 0x9592340
        public int BytesReceive { get; }
        // PORTED_RVA: 0x9592348
        public int BytesSend { get; }
        // PORTED_RVA: 0x9592350
        public double Jitter { get; }
        // PORTED_RVA: 0x9592358
        public double Time { get; }

        // PORTED_RVA: 0x959199c
        public NetworkParameterTick(int packetSend, int packetLost, int bytesReceive, int bytesSend, double jitter, double time)
        {
            PacketSend = packetSend;
            PacketLost = packetLost;
            BytesReceive = bytesReceive;
            BytesSend = bytesSend;
            Jitter = jitter;
            Time = time;
        }
    }
}
