// PORTED_CLASS: Framework.Legacy.Udp.TransportPeer.TransportPeer
using Framework.Legacy.Udp.Wrapper;

namespace Framework.Legacy.Udp.TransportPeer
{
    public abstract class TransportPeer : ITransportPeer
    {
        // PORTED_RVA: 0x890a8a4
        // PORTED_RVA: 0x890a940
        public event TransportPeerConnectedHandler Connected;

        // PORTED_RVA: 0x890a9dc
        // PORTED_RVA: 0x890aa78
        public event TransportPeerDisconnectedHandler Disconnected;

        // PORTED_RVA: 0x890ab14
        // PORTED_RVA: 0x890abb0
        public event TransportPeerQualityUpdatedHandler QualityUpdated;

        // PORTED_RVA: 0x890ac4c
        // PORTED_RVA: 0x890ace8
        public event TransportPeerStatisticUpdatedHandler StatisticUpdated;

        // PORTED_RVA: 0x890ad84
        // PORTED_RVA: 0x890ae20
        public event TransportPeerReceivedHandler Received;

        // PORTED_RVA: 0x890aebc
        // PORTED_RVA: 0x890af58
        public event TransportPeerReceivedHandler UnreliableReceived;

        // PORTED_RVA: 0x8909b94
        protected TransportPeer()
        {
        }

        public abstract void Connect();
        public abstract void DisconnectNow();
        public abstract void Disconnect();
        public abstract void Send(byte[] bytes);
        public abstract void UnreliableSend(byte[] bytes);

        // PORTED_RVA: 0x8909f0c
        protected void CallConnected()
        {
            Connected?.Invoke(this);
        }

        // PORTED_RVA: 0x890a154
        protected void CallDisconnected()
        {
            Disconnected?.Invoke(this);
        }

        // PORTED_RVA: 0x890a22c
        protected void CallQualityUpdated(int roundTripTime, float packetLoss, int mtu)
        {
            QualityUpdated?.Invoke(this, roundTripTime, packetLoss, mtu);
        }

        // PORTED_RVA: 0x890a29c
        protected void CallStatisticUpdated(PeerNetworkStatistic networkStatistic)
        {
            StatisticUpdated?.Invoke(this, networkStatistic);
        }

        // PORTED_RVA: 0x890a1b4
        protected void CallReceived(byte[] bytes)
        {
            Received?.Invoke(this, bytes);
        }

        // PORTED_RVA: 0x890a1dc
        protected void CallUnreliableReceived(byte[] bytes)
        {
            UnreliableReceived?.Invoke(this, bytes);
        }
    }
}
