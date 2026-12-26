// PORTED_CLASS: LdoeClient.Network.IUdpHost
namespace LdoeClient.Network
{
    public interface IUdpHost
    {
        event global::System.Action<int> LogUdpConnected;
        event global::System.Action<string> ExceptionReceived;
        event global::System.Action NetworkErrorReceived;
        event global::System.Action<double> TsReceived;
        global::LdoeClient.Network.IUdpWrapper UdpUserWrapper { get; }
        global::LdoeClient.Network.IUdpWrapper UdpBattleWrapper { get; }
        bool IsTransportStopped { get; }
        global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::System.ValueTuple<global::LdoeClient.Network.PeerConnectFail, string>, global::Framework.Legacy.Core.Custom.Async.Unit>> Connect(string host, int port, string uid, string token, int defaultPing);
        void SetClusterSelector(global::LdoeClient.Network.IClusterSelector clusterSelector);
        void Close(string reason);
        void Pause();
        void Unpause();
        void SendMessage(global::Framework.Legacy.Core.Message.IMessage message, global::Framework.Legacy.Core.Callbacks.ICallbacks callbacks);
        void SendBattleMessage(global::Framework.Legacy.Core.Message.IMessage message, global::Framework.Legacy.Core.Callbacks.ICallbacks callbacks);
        void AddRequest(global::LdoeClient.Network.ISocketRequest request);
        void FreezeAllNetworkHandlers();
        void UnfreezeAllNetworkHandlers();
        void Update();
        global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::System.ValueTuple<global::LdoeClient.Network.PeerConnectFail, string>, global::Framework.Legacy.Core.Custom.Async.Unit>> BattleConnect(string address, int port, string destination, string token, string clusterId);
        void Dispose();
    }
}
