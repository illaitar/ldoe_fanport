// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.ScheduleRetrySendTagState
using UnityEngine;

namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    internal class ScheduleRetrySendTagState : State
    {
        private float _period;

        // PORTED_RVA: 0x8c54aac
        public override string Id => "ScheduleRetrySendTagState";

        // PORTED_RVA: 0x8c54aec
        public ScheduleRetrySendTagState(StateMachine stateMachine, Model model)
            : base(stateMachine, model)
        {
        }

        // PORTED_RVA: 0x8c54af0
        protected override void OnStart()
        {
            _period = _model.GetRetrySendTagDelay();
        }

        // PORTED_RVA: 0x8c54b14
        protected override void OnStop()
        {
        }

        // PORTED_RVA: 0x8c54b18
        protected override void OnUpdate()
        {
            if (_period > 0f)
            {
                _period -= Time.deltaTime;
                return;
            }

            _stateMachine.TriggerState(_stateMachine.StatesFactory.CreateSendTagsState());
        }
    }
}
