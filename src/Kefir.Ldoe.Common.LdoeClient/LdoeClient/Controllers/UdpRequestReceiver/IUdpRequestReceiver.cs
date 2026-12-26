// PORTED_CLASS: LdoeClient.Controllers.UdpRequestReceiver.IUdpRequestReceiver
using LdoeClient.Controllers.UdpEventGenerator;

namespace LdoeClient.Controllers.UdpRequestReceiver
{
    public interface IUdpRequestReceiver
    {
        void Register(IUdpEventGenerator udpEventGenerator);
        void Unregister(IUdpEventGenerator udpEventGenerator);
        void Receive();
    }
}
