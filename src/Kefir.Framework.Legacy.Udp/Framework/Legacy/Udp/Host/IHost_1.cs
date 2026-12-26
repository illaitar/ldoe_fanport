// PORTED_CLASS: Framework.Legacy.Udp.Host.IHost`1
namespace Framework.Legacy.Udp.Host
{
    public interface IHost<T>
    {
        event global::Framework.Legacy.Udp.Host.HostStoppedHandler<T> Stopped;
        event global::Framework.Legacy.Udp.Host.HostErrorReceivedHandler<T> ErrorReceived;
        T Create(global::System.Net.IPAddress address, int port, int startRtt);
        bool Start(global::System.Net.Sockets.AddressFamily addressFamily);
        void Stop();
        void Update();
    }
}
