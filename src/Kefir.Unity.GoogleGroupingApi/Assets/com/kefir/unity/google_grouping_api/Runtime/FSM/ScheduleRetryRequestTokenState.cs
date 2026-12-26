// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.ScheduleRetryRequestTokenState
using UnityEngine;

namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    internal class ScheduleRetryRequestTokenState : State
    {
        private float _period;

        // PORTED_RVA: 0x8c54950
        public override string Id => "ScheduleRetryRequestTokenState";

        // PORTED_RVA: 0x8c54990
        public ScheduleRetryRequestTokenState(StateMachine stateMachine, Model model)
            : base(stateMachine, model)
        {
        }

        // PORTED_RVA: 0x8c54994
        protected override void OnStart()
        {
            _period = _model.GetRetryTokenDelay();
            _stateMachine.Model.ClearToken();
            _stateMachine.Model.Log(string.Format("ScheduleRetryRequestTokenState Start, _period: {0}", _period));
        }

        // PORTED_RVA: 0x8c54a48
        protected override void OnStop()
        {
        }

        // PORTED_RVA: 0x8c54a4c
        protected override void OnUpdate()
        {
            if (_period > 0f)
            {
                _period -= Time.deltaTime;
                return;
            }

            _stateMachine.TriggerState(_stateMachine.StatesFactory.CreateRequestAccessGrantState());
        }
    }
}
