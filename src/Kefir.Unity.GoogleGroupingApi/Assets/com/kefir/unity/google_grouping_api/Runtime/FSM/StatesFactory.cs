// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.StatesFactory
namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    internal class StatesFactory
    {
        private readonly StateMachine _stateMachine;
        private readonly Model _model;

        // PORTED_RVA: 0x8c54f60
        public StatesFactory(StateMachine stateMachine, Model model)
        {
            _stateMachine = stateMachine;
            _model = model;
        }

        // PORTED_RVA: 0x8c5500c
        public State CreateCheckTokenState()
        {
            return new CheckTokenState(_stateMachine, _model);
        }

        // PORTED_RVA: 0x8c52508
        public State CreateRequestAccessGrantState()
        {
            return new RequestAccessGrantState(_stateMachine, _model);
        }

        // PORTED_RVA: 0x8c546b4
        public State CreateRequestGroupingApiTokenState()
        {
            return new RequestGroupingApiTokenState(_stateMachine, _model);
        }

        // PORTED_RVA: 0x8c5228c
        public State CreateSendTagsState()
        {
            return new SendTagsState(_stateMachine, _model);
        }

        // PORTED_RVA: 0x8c54654
        public State CreateScheduleRetryRequestTokenState()
        {
            return new ScheduleRetryRequestTokenState(_stateMachine, _model);
        }

        // PORTED_RVA: 0x8c54df0
        public State CreateScheduleRetrySendTagState()
        {
            return new ScheduleRetrySendTagState(_stateMachine, _model);
        }
    }
}
