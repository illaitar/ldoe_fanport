// PORTED_CLASS: Framework.Legacy.Udp.ProtocolPeer.IProtocolPeer
namespace Framework.Legacy.Udp.ProtocolPeer
{
    public interface IProtocolPeer
    {
        event global::Framework.Legacy.Udp.ProtocolPeer.ProtocolPeerConnectedHandler Connected;
        event global::Framework.Legacy.Udp.ProtocolPeer.ProtocolPeerDisconnectedHandler Disconnected;
        event global::Framework.Legacy.Udp.ProtocolPeer.ProtocolPeerQualityUpdatedHandler QualityUpdated;
        event global::Framework.Legacy.Udp.ProtocolPeer.ProtocolPeerStatisticUpdatedHandler StatisticUpdated;
        event global::Framework.Legacy.Udp.ProtocolPeer.ProtocolPeerAuthorizedHandler Authorized;
        event global::Framework.Legacy.Udp.ProtocolPeer.ProtocolPeerRequestReceivedHandler RequestReceived;
        event global::Framework.Legacy.Udp.ProtocolPeer.ProtocolPeerUnreliableRequestReceivedHandler UnreliableRequestReceived;
        event global::Framework.Legacy.Udp.ProtocolPeer.ProtocolPeerResponseReceivedHandler AckReceived;
        event global::Framework.Legacy.Udp.ProtocolPeer.ProtocolPeerResponseReceivedHandler FailReceived;
        event global::Framework.Legacy.Udp.ProtocolPeer.ProtocolPeerErrorReceivedHandler ErrorReceived;
        void Connect();
        void DisconnectNow();
        void Disconnect();
        void Authorize(string destination, string peer, string token);
        void Request(long id, global::Framework.Legacy.Core.Value.IValue value);
        void UnreliableRequest(global::Framework.Legacy.Core.Value.IValue value);
        void Response(long id, global::Framework.Legacy.Core.Value.IValue value);
    }
}
