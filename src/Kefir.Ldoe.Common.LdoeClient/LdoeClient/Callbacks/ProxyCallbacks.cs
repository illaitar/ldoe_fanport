// PORTED_CLASS: LdoeClient.Callbacks.ProxyCallbacks
using System;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class ProxyCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly Action<IValue> _complete;
        private readonly Action<IValue> _fail;
        private readonly ICallbacks _callbacks;

        // PORTED_RVA: 0x8a85fd4
        public ProxyCallbacks(Action<IValue> complete, Action<IValue> fail, ICallbacks callbacks)
        {
            _complete = complete;
            _fail = fail;
            _callbacks = callbacks;
        }

        // PORTED_RVA: 0x8a86034
        public override void Ack(IValue value)
        {
            _complete(value);
            _callbacks.Ack(value);
        }

        // PORTED_RVA: 0x8a860f8
        public override void Fail(IValue value)
        {
            _fail(value);
            _callbacks.Fail(value);
        }
    }
}
