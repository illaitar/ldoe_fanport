// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.RequestGroupingApiTokenState
namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    internal class RequestGroupingApiTokenState : State
    {
        // PORTED_RVA: 0x8c54778
        public override string Id => "RequestGroupingApiTokenState";

        // PORTED_RVA: 0x8c547b8
        public RequestGroupingApiTokenState(StateMachine stateMachine, Model model)
            : base(stateMachine, model)
        {
        }

        // PORTED_RVA: 0x8c547bc
        protected override void OnStart()
        {
            (_, string accessGrantToken) = _model.GetAccessGrantData();
            string persona = _model.GetPersona();
            _model.Log("RequestGroupingApiToken Start, accessGrantToken: " + accessGrantToken + ", persona: " + persona);
            _model.RequestGroupingApiToken(accessGrantToken, persona);
        }

        // PORTED_RVA: 0x8c5487c
        protected override void OnStop()
        {
        }

        // PORTED_RVA: 0x8c54880
        protected override void OnUpdate()
        {
            if (!_model.GroupingApiTokenRequestIsFinished)
            {
                return;
            }

            string groupingApiToken = _model.GetGroupingApiToken();
            _model.Log("RequestGroupingApiToken complete, groupingApiToken: " + groupingApiToken);
            if (string.IsNullOrEmpty(groupingApiToken))
            {
                _stateMachine.TriggerState(_stateMachine.StatesFactory.CreateScheduleRetryRequestTokenState());
            }
            else
            {
                _stateMachine.TriggerState(_stateMachine.StatesFactory.CreateSendTagsState());
            }
        }
    }
}
