// PORTED_CLASS: LdoeClient.Controllers.UdpEvent.ClosedUdpEvent
using System;

namespace LdoeClient.Controllers.UdpEvent
{
    public class ClosedUdpEvent : UdpEvent
    {
        private readonly Action<string> _action;
        private readonly string _reason;

        // PORTED_RVA: 0x8a7b0b4
        public ClosedUdpEvent(Action<string> action, string reason)
        {
            _action = action;
            _reason = reason;
        }

        // PORTED_RVA: 0x8a7b100
        public override void Execute()
        {
            _action(_reason);
        }
    }
}
