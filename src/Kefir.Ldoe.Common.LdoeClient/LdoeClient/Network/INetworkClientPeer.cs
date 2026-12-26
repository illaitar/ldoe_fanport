// PORTED_CLASS: LdoeClient.Network.INetworkClientPeer
namespace LdoeClient.Network
{
    public interface INetworkClientPeer
    {
        event global::LdoeClient.Network.ConnectingHandler Connecting;
        event global::LdoeClient.Network.ConnectedHandler Connected;
        event global::LdoeClient.Network.AuthorizedHandler Authorized;
        event global::LdoeClient.Network.DisconnectedHandler TransientDisconnected;
        event global::LdoeClient.Network.ClosedHandler TerminalClosed;
        event global::LdoeClient.Network.RequestReceivedHandler RequestReceived;
        event global::LdoeClient.Network.QualityUpdatedHandler QualityUpdated;
        event global::LdoeClient.Network.MessageSentHandler MessageSent;
        event global::LdoeClient.Network.StatisticUpdatedHandler StatisticUpdated;
        string Id { get; }
        string Address { get; }
        int Port { get; }
        string Token { get; }
        string LastCloseReason { get; }
        global::LdoeClient.Network.NetworkClientConnectState ConnectState { get; }
        global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::System.ValueTuple<global::LdoeClient.Network.PeerConnectFail, string>, global::Framework.Legacy.Core.Custom.Async.Unit>> Connect(string hostname, global::System.Net.IPAddress ipAddress, int port, string destination, string peer, string token, int defaultPing);
        void Reconnect();
        void SendMessage(global::Framework.Legacy.Core.Message.IMessage message, global::Framework.Legacy.Core.Callbacks.ICallbacks callbacks);
        void SendUnreliableMessage(global::Framework.Legacy.Core.Message.IMessage message);
        void Start();
        void Stop();
        void Update();
        void Close(string reason);
        void CloseNow(string reason);
    }
}
