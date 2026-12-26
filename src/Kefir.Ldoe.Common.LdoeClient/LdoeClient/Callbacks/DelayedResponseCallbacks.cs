// PORTED_CLASS: LdoeClient.Callbacks.DelayedResponseCallbacks
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Models;

namespace LdoeClient.Callbacks
{
    public class DelayedResponseCallbacks : Framework.Legacy.Core.Callbacks.Callbacks
    {
        private readonly IDelayedResponseModel _delayedResponseModel;
        private readonly ICallbacks _callbacks;

        // PORTED_RVA: 0x8a8499c
        public DelayedResponseCallbacks(IDelayedResponseModel delayedResponseModel, ICallbacks callbacks)
        {
            _delayedResponseModel = delayedResponseModel;
            _callbacks = callbacks;
        }

        // PORTED_RVA: 0x8a849e0
        public override void Ack(IValue value)
        {
            _delayedResponseModel.AwaitResponse(value.AsLong(), _callbacks);
        }

        // PORTED_RVA: 0x8a84b0c
        public override void Fail(IValue value)
        {
            _callbacks.Fail(value);
        }
    }
}
