// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.CheckTokenState
namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    internal class CheckTokenState : State
    {
        // PORTED_RVA: 0x8c51fd8
        public override string Id => "CheckTokenState";

        // PORTED_RVA: 0x8c52018
        public CheckTokenState(StateMachine stateMachine, Model model)
            : base(stateMachine, model)
        {
        }

        // PORTED_RVA: 0x8c52068
        protected override void OnStart()
        {
            bool success = _model.CheckToken();
            Log(string.Format("_model.CheckToken success: {0}", success));
            if (success)
            {
                _stateMachine.TriggerState(_stateMachine.StatesFactory.CreateSendTagsState());
            }
            else
            {
                _model.ClearToken();
                _stateMachine.TriggerState(_stateMachine.StatesFactory.CreateRequestAccessGrantState());
            }
        }

        // PORTED_RVA: 0x8c52568
        protected override void OnStop()
        {
        }

        // PORTED_RVA: 0x8c5256c
        protected override void OnUpdate()
        {
        }
    }
}
