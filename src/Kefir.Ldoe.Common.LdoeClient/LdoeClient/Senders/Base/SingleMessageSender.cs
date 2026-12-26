// PORTED_CLASS: LdoeClient.Senders.Base.SingleMessageSender
using Framework.Legacy.Core.Value;
using LdoeClient.Network;

namespace LdoeClient.Senders.Base
{
    public abstract class SingleMessageSender : BaseMessageSender
    {
        protected bool _isRequesting;

        public virtual bool CanSend
        {
            // PORTED_RVA: 0x89268dc
            get => !_isRequesting;
        }

        // PORTED_RVA: 0x8926098
        protected SingleMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892f3cc
        protected virtual void OnComplete(IValue value)
        {
            _isRequesting = false;
        }

        // PORTED_RVA: 0x892f410
        protected virtual void OnFail(IValue value)
        {
            _isRequesting = false;
        }
    }
}
