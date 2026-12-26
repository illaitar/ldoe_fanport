using System;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Manager
{
    public class ConsoleSender : Callbacks
    {
        private readonly Action<IValue> _ok;
        private readonly Action<IValue> _error;

        public ConsoleSender(Action<IValue> ok, Action<IValue> error)
        {
            _ok = ok;
            _error = error;
        }

        public override void Ack(IValue value)
        {
            _ok?.Invoke(value);
        }

        public override void Fail(IValue value)
        {
            _error?.Invoke(value);
        }
    }
}
