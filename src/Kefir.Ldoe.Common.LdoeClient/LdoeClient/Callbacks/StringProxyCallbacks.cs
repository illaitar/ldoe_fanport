// PORTED_CLASS: LdoeClient.Callbacks.StringProxyCallbacks
using System;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class StringProxyCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly string _str;
        private readonly Action<string, IValue> _complete;
        private readonly Action<string, IValue> _fail;
        private readonly ICallbacks _callbacks;

        // PORTED_RVA: 0x8a86570
        public StringProxyCallbacks(string str, Action<string, IValue> complete, Action<string, IValue> fail, ICallbacks callbacks)
        {
            _str = str;
            _complete = complete;
            _fail = fail;
            _callbacks = callbacks;
        }

        // PORTED_RVA: 0x8a865e4
        public override void Ack(IValue value)
        {
            _complete(_str, value);
            _callbacks.Ack(value);
        }

        // PORTED_RVA: 0x8a866ac
        public override void Fail(IValue value)
        {
            _fail(_str, value);
            _callbacks.Fail(value);
        }
    }
}
