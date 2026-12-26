// PORTED_CLASS: Unity.SB2420Texas.FSM.SB2420StatesFactory
namespace Unity.SB2420Texas.FSM
{
    public class SB2420StatesFactory
    {
        private readonly SB2420StateMachine _stateMachine;
        private readonly SB2420StateMachineModel _model;

        // PORTED_RVA: 0x8c5e878
        public SB2420StatesFactory(SB2420StateMachine stateMachine, SB2420StateMachineModel model)
        {
            _stateMachine = stateMachine;
            _model = model;
        }

        // PORTED_RVA: 0x8c5e8fc
        public CheckIfEnabledState CreateCheckIfEnabledState()
        {
            return new CheckIfEnabledState(_stateMachine, _model, this);
        }

        // PORTED_RVA: 0x8c5cfec
        public RequestConsentState CreateRequestConsentState()
        {
            return new RequestConsentState(_stateMachine, _model, this);
        }

        // PORTED_RVA: 0x8c5e634
        public DelayBeforeRetryState CreateDelayBeforeRetryState()
        {
            return new DelayBeforeRetryState(_stateMachine, _model, this);
        }

        // PORTED_RVA: 0x8c5cf2c
        public FinishedState CreateFinishedState()
        {
            return new FinishedState(_model);
        }
    }
}
