// PORTED_CLASS: LdoeClient.Controllers.UdpEvent.RequestUdpEvent
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Controllers.UdpEvent
{
    public class RequestUdpEvent : UdpEvent
    {
        private readonly Action<IValue> _action;
        private readonly IValue _value;

        // PORTED_RVA: 0x8a7b174
        public RequestUdpEvent(Action<IValue> action, IValue value)
        {
            _action = action;
            _value = value;
        }

        // PORTED_RVA: 0x8a7b1b8
        public override void Execute()
        {
            _action(_value);
        }
    }
}
