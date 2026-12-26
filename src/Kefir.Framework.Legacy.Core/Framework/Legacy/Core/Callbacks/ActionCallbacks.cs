// PORTED_CLASS: Framework.Legacy.Core.Callbacks.ActionCallbacks
using System;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Callbacks
{
    public class ActionCallbacks : Callbacks
    {
        private readonly Action<IValue> _ack;
        private readonly Action<IValue> _fail;

        // PORTED_RVA: 0x88f1e5c
        public ActionCallbacks(Action<IValue> ack, Action<IValue> fail)
        {
            _ack = ack;
            _fail = fail;
        }

        // PORTED_RVA: 0x88f1ea8
        public override void Ack(IValue value)
        {
            _ack(value);
        }

        // PORTED_RVA: 0x88f1ec8
        public override void Fail(IValue value)
        {
            _fail(value);
        }
    }
}
