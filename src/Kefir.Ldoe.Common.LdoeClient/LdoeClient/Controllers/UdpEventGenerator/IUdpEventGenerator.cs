// PORTED_CLASS: LdoeClient.Controllers.UdpEventGenerator.IUdpEventGenerator
namespace LdoeClient.Controllers.UdpEventGenerator
{
    public interface IUdpEventGenerator
    {
        event UdpEventGeneratorHandler Generated;
        void Activate();
        void Deactivate();
    }
}
