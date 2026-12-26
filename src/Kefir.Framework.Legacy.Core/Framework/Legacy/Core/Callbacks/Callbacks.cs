// PORTED_CLASS: Framework.Legacy.Core.Callbacks.Callbacks
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Callbacks
{
    public abstract class Callbacks : ICallbacks
    {
        public abstract void Ack(IValue value);
        public abstract void Fail(IValue value);

        // PORTED_RVA: 0x88f1ea0
        protected Callbacks()
        {
        }
    }
}
