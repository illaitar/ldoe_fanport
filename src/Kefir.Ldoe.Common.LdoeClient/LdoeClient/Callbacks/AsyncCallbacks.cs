// PORTED_CLASS: LdoeClient.Callbacks.AsyncCallbacks
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Callbacks
{
    public class AsyncCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly Awaiter<IEither<IValue, IValue>> _awaiter;

        // PORTED_RVA: 0x8a83414
        public AsyncCallbacks()
        {
            _awaiter = new Awaiter<IEither<IValue, IValue>>();
        }

        // PORTED_RVA: 0x8a8349c
        public override void Ack(IValue value)
        {
            _awaiter.Complete(new Right<IValue, IValue>(value));
        }

        // PORTED_RVA: 0x8a83540
        public override void Fail(IValue value)
        {
            _awaiter.Complete(new Left<IValue, IValue>(value));
        }

        // PORTED_RVA: 0x8a835e4
        public IAwaiter<IEither<IValue, IValue>> GetResultAsync()
        {
            return _awaiter;
        }
    }
}
