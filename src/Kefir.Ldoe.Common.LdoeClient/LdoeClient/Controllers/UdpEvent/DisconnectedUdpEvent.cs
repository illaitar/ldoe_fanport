// PORTED_CLASS: LdoeClient.Controllers.UdpEvent.DisconnectedUdpEvent
using System;

namespace LdoeClient.Controllers.UdpEvent
{
    public class DisconnectedUdpEvent : UdpEvent
    {
        private readonly Action _action;

        // PORTED_RVA: 0x8a7b124
        public DisconnectedUdpEvent(Action action)
        {
            _action = action;
        }

        // PORTED_RVA: 0x8a7b154
        public override void Execute()
        {
            _action();
        }
    }
}
