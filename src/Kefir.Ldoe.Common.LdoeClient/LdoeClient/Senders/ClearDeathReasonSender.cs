// PORTED_CLASS: LdoeClient.Senders.ClearDeathReasonSender
using System;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Models;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using LdoeClient.Utils;
using Models.Message;

namespace LdoeClient.Senders
{
    public class ClearDeathReasonSender : BaseMessageSender
    {
        private readonly IUserModel _userModel;
        private readonly INow _now;
        private ICallbacks _callbacks;
        private bool _waiting;

        // PORTED_RVA: 0x8925770
        // PORTED_RVA: 0x8925778
        public bool Enabled { private get; set; }

        // PORTED_RVA: 0x89251ec
        public ClearDeathReasonSender(IUdpWrapper wrapper, IUserModel userModel, INow now)
            : base(wrapper)
        {
            _userModel = userModel;
            _now = now;
        }

        // PORTED_RVA: 0x892524c
        private void Send()
        {
            if (_callbacks == null)
            {
                _callbacks = CreateCallbacks(OnAck, OnFail);
            }
            _wrapper.SendMessage(new ClearDeathReasonMessage(), _callbacks);
            _waiting = true;
        }

        // PORTED_RVA: 0x89253e0
        private void OnAck(IValue value)
        {
            ClientLogger.Log("ClearDeathReasonSender - OnAck");
            _waiting = false;
            Enabled = false;
        }

        // PORTED_RVA: 0x892542c
        private void OnFail(IValue value)
        {
            ClientLogger.LogErrorFormat("ClearDeathReasonSender - OnFail value: {0}", value);
            _waiting = false;
            Enabled = false;
        }

        // PORTED_RVA: 0x89254f4
        public void MonoUpdate()
        {
            if (CheckRequest())
            {
                Send();
            }
        }

        // PORTED_RVA: 0x8925518
        private bool CheckRequest()
        {
            return !_waiting && Enabled && _wrapper.IsAuthenticated && CheckDeathReason();
        }

        // PORTED_RVA: 0x89255e8
        private bool CheckDeathReason()
        {
            return _userModel.DeathModel.HasReason;
        }

        // PORTED_RVA: 0x8925704
        protected virtual ICallbacks CreateCallbacks(Action<IValue> onComplete, Action<IValue> onFail)
        {
            return new SimpleCallbacks(onComplete, onFail);
        }
    }
}
