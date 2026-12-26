// PORTED_CLASS: Framework.Legacy.Udp.TransportPeer.ITransportPeer
namespace Framework.Legacy.Udp.TransportPeer
{
    public interface ITransportPeer
    {
        event global::Framework.Legacy.Udp.TransportPeer.TransportPeerConnectedHandler Connected;
        event global::Framework.Legacy.Udp.TransportPeer.TransportPeerDisconnectedHandler Disconnected;
        event global::Framework.Legacy.Udp.TransportPeer.TransportPeerQualityUpdatedHandler QualityUpdated;
        event global::Framework.Legacy.Udp.TransportPeer.TransportPeerStatisticUpdatedHandler StatisticUpdated;
        event global::Framework.Legacy.Udp.TransportPeer.TransportPeerReceivedHandler Received;
        event global::Framework.Legacy.Udp.TransportPeer.TransportPeerReceivedHandler UnreliableReceived;
        void Connect();
        void DisconnectNow();
        void Disconnect();
        void Send(byte[] bytes);
        void UnreliableSend(byte[] bytes);
    }
}
