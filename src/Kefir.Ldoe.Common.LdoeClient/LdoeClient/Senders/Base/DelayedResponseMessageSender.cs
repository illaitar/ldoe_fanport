// PORTED_CLASS: LdoeClient.Senders.Base.DelayedResponseMessageSender
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Models;
using LdoeClient.Network;
using LdoeClient.Utils;

namespace LdoeClient.Senders.Base
{
    public abstract class DelayedResponseMessageSender : BaseMessageSender
    {
        private bool _requesting;
        private readonly IDelayedResponseModel _delayedResponseModel;

        public virtual bool CanSend
        {
            // PORTED_RVA: 0x89361f8
            get => !_requesting;
        }

        // PORTED_RVA: 0x8932384
        protected DelayedResponseMessageSender(IUdpWrapper wrapper, IDelayedResponseModel delayedResponseModel)
            : base(wrapper)
        {
            _delayedResponseModel = delayedResponseModel;
        }

        // PORTED_RVA: 0x89324fc
        protected ICallbacks CreateDelayedCallbacks(ICallbacks callbacks)
        {
            if (callbacks == null)
            {
                ClientLogger.LogError(LogChannel.DEFAULT, "Callbacks can't be null");
            }

            return new DelayedResponseCallbacks(_delayedResponseModel, new ProxyCallbacks(UnlockSender, UnlockSender, callbacks));
        }

        // PORTED_RVA: 0x89324f0
        protected void LockSender()
        {
            _requesting = true;
        }

        // PORTED_RVA: 0x89361f0
        protected void UnlockSender(IValue value)
        {
            _requesting = false;
        }
    }
}
