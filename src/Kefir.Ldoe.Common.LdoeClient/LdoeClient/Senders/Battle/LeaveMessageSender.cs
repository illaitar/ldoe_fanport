// PORTED_CLASS: LdoeClient.Senders.Battle.LeaveMessageSender
using System;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders.Battle
{
    public class LeaveMessageSender : SingleMessageSender
    {
        private ICallbacks _leaveCallbacks;
        private ICallbacks _callbacks;

        // PORTED_RVA: 0x8934ff0
        public LeaveMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8935020
        public void Send(ICallbacks callbacks)
        {
            if (!CanSend)
            {
                return;
            }

            if (_leaveCallbacks == null)
            {
                _leaveCallbacks = CreateLeaveCallbacks(OnComplete, OnFail);
            }

            _callbacks = callbacks;
            _isRequesting = true;
            _wrapper.SendMessage(new LeaveMessage(), _leaveCallbacks);
        }

        // PORTED_RVA: 0x89351d4
        protected override void OnComplete(IValue value)
        {
            base.OnComplete(value);
            _callbacks.Ack(value);
        }

        // PORTED_RVA: 0x8935280
        protected override void OnFail(IValue value)
        {
            base.OnFail(value);
            _callbacks.Fail(value);
        }

        // PORTED_RVA: 0x8935330
        protected virtual ICallbacks CreateLeaveCallbacks(Action<IValue> onCompleteCallback, Action<IValue> onFailCallback)
        {
            return new SimpleCallbacks(onCompleteCallback, onFailCallback);
        }
    }
}
