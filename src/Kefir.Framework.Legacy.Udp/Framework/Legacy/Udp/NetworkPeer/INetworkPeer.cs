// PORTED_CLASS: Framework.Legacy.Udp.NetworkPeer.INetworkPeer
namespace Framework.Legacy.Udp.NetworkPeer
{
    public interface INetworkPeer
    {
        event global::Framework.Legacy.Udp.NetworkPeer.NetworkPeerConnectedHandler Connected;
        event global::Framework.Legacy.Udp.NetworkPeer.NetworkPeerDisconnectedHandler Disconnected;
        event global::Framework.Legacy.Udp.NetworkPeer.NetworkPeerQualityUpdatedHandler QualityUpdated;
        event global::Framework.Legacy.Udp.NetworkPeer.NetworkPeerStatisticUpdatedHandler StatisticUpdated;
        event global::Framework.Legacy.Udp.NetworkPeer.NetworkPeerAuthorizedHandler Authorized;
        event global::Framework.Legacy.Udp.NetworkPeer.NetworkPeerRequestReceivedHandler RequestReceived;
        event global::Framework.Legacy.Udp.NetworkPeer.NetworkPeerUnreliableRequestReceivedHandler UnreliableRequestReceived;
        event global::Framework.Legacy.Udp.NetworkPeer.NetworkPeerErrorReceivedHandler ErrorReceived;
        void Connect();
        void DisconnectNow();
        void Disconnect();
        void Authorize(string destination, string peer, string token);
        void Request(global::Framework.Legacy.Core.Value.IValue value, global::Framework.Legacy.Core.Callbacks.ICallbacks callbacks);
        void UnreliableRequest(global::Framework.Legacy.Core.Value.IValue value);
    }
}
