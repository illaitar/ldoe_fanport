// PORTED_CLASS: Unity.SB2420Texas.FSM.RequestConsentState
namespace Unity.SB2420Texas.FSM
{
    public class RequestConsentState : BaseState
    {
        private readonly SB2420StateMachine _stateMachine;
        private readonly SB2420StateMachineModel _model;
        private readonly SB2420StatesFactory _statesFactory;
        private bool _isFinished;

        // PORTED_RVA: 0x8c5d2ec
        public RequestConsentState(SB2420StateMachine stateMachine, SB2420StateMachineModel model, SB2420StatesFactory statesFactory)
        {
            _stateMachine = stateMachine;
            _model = model;
            _statesFactory = statesFactory;
        }

        // PORTED_RVA: 0x8c5d34c
        public override void Start()
        {
            _model.Log("start");
            _isFinished = false;
            _model.RequestConsent();
        }

        // PORTED_RVA: 0x8c5e06c
        public override void Stop()
        {
            _isFinished = true;
        }

        // PORTED_RVA: 0x8c5e078
        public override void Update()
        {
            if (_isFinished)
            {
                return;
            }

            RequestStateEnum requestState = _model.GetRequestState();
            if (requestState != RequestStateEnum.Success && requestState != RequestStateEnum.Fail)
            {
                return;
            }

            _model.Log(string.Format("Update request complete, requestState: {0}", requestState));
            _isFinished = true;
            _model.Success = _model.CheckRequestConsentResults();
            if (_model.Success == Sb2420TexasResultEnum.Success || !_model.CheckRetry())
            {
                _model.Log("Update CreateFinishedState");
                _stateMachine.TriggerState(_statesFactory.CreateFinishedState());
            }
            else
            {
                _model.Log("Update retry");
                _stateMachine.TriggerState(_statesFactory.CreateDelayBeforeRetryState());
            }
        }
    }
}
