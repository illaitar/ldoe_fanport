// PORTED_CLASS: LdoeClient.Callbacks.SimpleCallbacks
using System;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class SimpleCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly Action<IValue> _complete;
        private readonly Action<IValue> _fail;

        // PORTED_RVA: 0x8a864ec
        public SimpleCallbacks(Action<IValue> complete, Action<IValue> fail)
        {
            _complete = complete;
            _fail = fail;
        }

        // PORTED_RVA: 0x8a86530
        public override void Ack(IValue value)
        {
            _complete(value);
        }

        // PORTED_RVA: 0x8a86550
        public override void Fail(IValue value)
        {
            _fail(value);
        }
    }
}
