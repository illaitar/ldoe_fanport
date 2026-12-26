// PORTED_CLASS: Unity.SB2420Texas.FSM.CheckIfEnabledState
namespace Unity.SB2420Texas.FSM
{
    public class CheckIfEnabledState : BaseState
    {
        private readonly SB2420StateMachine _stateMachine;
        private readonly SB2420StateMachineModel _model;
        private readonly SB2420StatesFactory _statesFactory;
        private bool _inProcess;

        // PORTED_RVA: 0x8c5cd10
        public CheckIfEnabledState(SB2420StateMachine stateMachine, SB2420StateMachineModel model, SB2420StatesFactory statesFactory)
        {
            _stateMachine = stateMachine;
            _model = model;
            _statesFactory = statesFactory;
            _inProcess = false;
        }

        // PORTED_RVA: 0x8c5cd78
        public override void Start()
        {
            _model.IsEnabled = _model.CheckIfEnabled();
            if (!_model.IsEnabled)
            {
                _model.Success = Sb2420TexasResultEnum.Success;
            }

            _model.Log(string.Format("IsEnabled: {0}, success: {1}", _model.IsEnabled, _model.Success));
            _inProcess = true;
        }

        // PORTED_RVA: 0x8c5cec4
        public override void Stop()
        {
            _inProcess = false;
        }

        // PORTED_RVA: 0x8c5cecc
        public override void Update()
        {
            if (!_inProcess)
            {
                return;
            }

            _inProcess = false;
            if (_model.IsEnabled)
            {
                _stateMachine.TriggerState(_statesFactory.CreateRequestConsentState());
            }
            else
            {
                _stateMachine.TriggerState(_statesFactory.CreateFinishedState());
            }
        }
    }
}
