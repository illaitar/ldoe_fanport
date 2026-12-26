// PORTED_CLASS: LdoeClient.Callbacks.EventCallbacks
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class EventCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        // PORTED_RVA: 0x8a84bb8
        // PORTED_RVA: 0x8a84c68
        public event Action<IValue> Acked;

        // PORTED_RVA: 0x8a84d18
        // PORTED_RVA: 0x8a84dc8
        public event Action<IValue> Failed;

        // PORTED_RVA: 0x8a84e78
        public override void Ack(IValue value)
        {
            Acked?.Invoke(value);
        }

        // PORTED_RVA: 0x8a84e94
        public override void Fail(IValue value)
        {
            Failed?.Invoke(value);
        }

        // PORTED_RVA: 0x8a84eb0
        public EventCallbacks()
        {
        }
    }
}
