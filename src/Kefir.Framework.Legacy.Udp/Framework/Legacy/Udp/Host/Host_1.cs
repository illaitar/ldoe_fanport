// PORTED_CLASS: Framework.Legacy.Udp.Host.Host`1
using System.Net;
using System.Net.Sockets;

namespace Framework.Legacy.Udp.Host
{
    public abstract class Host<T> : IHost<T>
    {
        // PORTED_RVA: 0x6c98248
        // PORTED_RVA: 0x6c982f8
        public event HostStoppedHandler<T> Stopped;

        // PORTED_RVA: 0x6c983a8
        // PORTED_RVA: 0x6c98458
        public event HostErrorReceivedHandler<T> ErrorReceived;

        // PORTED_RVA: 0x6c98548
        protected Host()
        {
        }

        public abstract T Create(IPAddress address, int port, int startRtt);
        public abstract bool Start(AddressFamily addressFamily);
        public abstract void Stop();
        public abstract void Update();

        // PORTED_RVA: 0x6c98508
        protected void CallStopped()
        {
            Stopped?.Invoke(this);
        }

        // PORTED_RVA: 0x6c98528
        protected void CallErrorReceived()
        {
            ErrorReceived?.Invoke(this);
        }
    }
}
