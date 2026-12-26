// PORTED_CLASS: LdoeClient.Network.IConnectionPeer
namespace LdoeClient.Network
{
    public interface IConnectionPeer
    {
        event global::LdoeClient.Network.ConnectionPeerConnectTimeoutHandler ConnectTimeout;
        event global::LdoeClient.Network.ConnectionPeerConnectingHandler Connecting;
        event global::LdoeClient.Network.ConnectionPeerConnectedHandler Connected;
        event global::LdoeClient.Network.ConnectionPeerAuthorizingHandler Authorizing;
        event global::LdoeClient.Network.ConnectionPeerAuthorizedHandler Authorized;
        event global::LdoeClient.Network.ConnectionPeerDisconnectedHandler Disconnected;
        event global::LdoeClient.Network.ConnectionPeerClosedHandler Closed;
        event global::LdoeClient.Network.ConnectionPeerQualityUpdatedHandler QualityUpdated;
        event global::LdoeClient.Network.ConnectionPeerStatisticUpdatedHandler StatisticUpdated;
        event global::LdoeClient.Network.ConnectionPeerRequestReceivedHandler RequestReceived;
        event global::LdoeClient.Network.ConnectionPeerErrorReceivedHandler ErrorReceived;
        void Connect(string destination, string peer, string token);
        void Close();
        void CloseNow();
        void Update();
        void Request(global::Framework.Legacy.Core.Value.IValue value, global::Framework.Legacy.Core.Callbacks.ICallbacks callbacks);
        void UnreliableRequest(global::Framework.Legacy.Core.Value.IValue value);
    }
}
