// PORTED_CLASS: LdoeClient.Network.IUdpWrapper
namespace LdoeClient.Network
{
    public interface IUdpWrapper
    {
        event global::System.Action Connecting;
        event global::System.Action<string> Closed;
        event global::System.Action Authorized;
        event global::System.Action Disconnected;
        event global::System.Action<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Callbacks.ICallbacks> RequestReceived;
        event global::System.Action<int> LatencyUpdated;
        global::LdoeClient.Utils.INetworkStatistic Statistic { get; }
        bool IsAuthenticated { get; }
        global::LdoeClient.Network.NetworkClientConnectState ConnectState { get; }
        void SendMessage(global::Framework.Legacy.Core.Message.IMessage message, global::Framework.Legacy.Core.Callbacks.ICallbacks callbacks);
        void SendUnreliableMessage(global::Framework.Legacy.Core.Message.IMessage message);
        global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::System.ValueTuple<global::LdoeClient.Network.PeerConnectFail, string>, global::Framework.Legacy.Core.Custom.Async.Unit>> Connect(string address, int port, string destination, string peer, string token, int defaultPing);
        void Close(string reason);
        void CloseNow(string reason);
        bool IsConnectionParamsEquals(string address, int port, string token);
    }
}
