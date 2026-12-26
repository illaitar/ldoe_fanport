// PORTED_CLASS: LdoeClient.Network.INetworkClientHost
namespace LdoeClient.Network
{
    public interface INetworkClientHost
    {
        event global::LdoeClient.Network.StoppedHandler Stopped;
        event global::LdoeClient.Network.ErrorReceivedHandler ErrorReceived;
        global::LdoeClient.Network.INetworkClientPeer Create(string id, bool connectOnStart);
        bool Start(global::System.Net.Sockets.AddressFamily addressFamily);
        void Stop();
        void Update();
    }
}
