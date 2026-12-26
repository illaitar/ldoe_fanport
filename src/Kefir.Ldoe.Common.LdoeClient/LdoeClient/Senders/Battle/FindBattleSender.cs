// PORTED_CLASS: LdoeClient.Senders.Battle.FindBattleSender
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders.Battle
{
    public class FindBattleSender : SingleMessageSender
    {
        private readonly IClusterSelector _clusterSelector;
        private readonly ICallbacks _findBattleCallbacks;
        private ICallbacks _callbacks;

        // PORTED_RVA: 0x8934b18
        public FindBattleSender(IUdpWrapper wrapper, IClusterSelector clusterSelector)
            : base(wrapper)
        {
            _clusterSelector = clusterSelector;
            _findBattleCallbacks = new SimpleCallbacks(OnComplete, OnFail);
        }

        // PORTED_RVA: 0x8934c18
        public void Send(ICallbacks callbacks)
        {
            _callbacks = callbacks;
            _clusterSelector.GetCluster(CreateMessage);
        }

        // PORTED_RVA: 0x8934d1c
        private void CreateMessage(string clusterId)
        {
            if (clusterId == null)
            {
                OnFail(new StringValue("battle_server_not_found"));
                return;
            }

            if (CanSend)
            {
                _isRequesting = true;
                _wrapper.SendMessage(new FindBattleMessage(clusterId), _findBattleCallbacks);
            }
        }

        // PORTED_RVA: 0x8934e94
        protected override void OnComplete(IValue value)
        {
            base.OnComplete(value);
            _callbacks.Ack(value);
        }

        // PORTED_RVA: 0x8934f40
        protected override void OnFail(IValue value)
        {
            base.OnFail(value);
            _callbacks.Fail(value);
        }
    }
}
