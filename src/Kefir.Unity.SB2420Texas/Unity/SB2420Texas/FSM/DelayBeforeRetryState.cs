// PORTED_CLASS: Unity.SB2420Texas.FSM.DelayBeforeRetryState
using UnityEngine;

namespace Unity.SB2420Texas.FSM
{
    public class DelayBeforeRetryState : BaseState
    {
        private readonly SB2420StateMachine _stateMachine;
        private readonly SB2420StateMachineModel _model;
        private readonly SB2420StatesFactory _statesFactory;
        private float _delay;
        private bool _isFinished;

        // PORTED_RVA: 0x8c5d058
        public DelayBeforeRetryState(SB2420StateMachine stateMachine, SB2420StateMachineModel model, SB2420StatesFactory statesFactory)
        {
            _stateMachine = stateMachine;
            _model = model;
            _statesFactory = statesFactory;
        }

        // PORTED_RVA: 0x8c5d0b8
        public override void Start()
        {
            _model.RegisterRetry();
            _delay = _model.GetRetryDelay();
            _isFinished = false;
        }

        // PORTED_RVA: 0x8c5d128
        public override void Stop()
        {
            _isFinished = true;
        }

        // PORTED_RVA: 0x8c5d134
        public override void Update()
        {
            if (_isFinished)
            {
                return;
            }

            _delay -= Time.deltaTime;
            if (_delay < 0f)
            {
                _isFinished = true;
                _stateMachine.TriggerState(_statesFactory.CreateRequestConsentState());
            }
        }
    }
}
