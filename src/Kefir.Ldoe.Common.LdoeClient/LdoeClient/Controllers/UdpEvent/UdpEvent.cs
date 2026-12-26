// PORTED_CLASS: LdoeClient.Controllers.UdpEvent.UdpEvent
namespace LdoeClient.Controllers.UdpEvent
{
    public abstract class UdpEvent : IUdpEvent
    {
        public abstract void Execute();

        // PORTED_RVA: 0x8a7b0f8
        protected UdpEvent()
        {
        }
    }
}
