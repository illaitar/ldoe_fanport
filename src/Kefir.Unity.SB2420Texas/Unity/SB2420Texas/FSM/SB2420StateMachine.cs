// PORTED_CLASS: Unity.SB2420Texas.FSM.SB2420StateMachine
namespace Unity.SB2420Texas.FSM
{
    public class SB2420StateMachine
    {
        // PORTED_RVA: 0x8c5e6a0
        public SB2420StateMachineModel Model { get; }

        // PORTED_RVA: 0x8c5e6a8
        public SB2420StatesFactory StatesFactory { get; }

        private BaseState _currentState;

        // PORTED_RVA: 0x8c5e6b0
        public SB2420StateMachine(BaseStateMachineContext context)
        {
            Model = new SB2420StateMachineModel(context);
            StatesFactory = new SB2420StatesFactory(this, Model);
        }

        // PORTED_RVA: 0x8c5e8bc
        public void Start()
        {
            _currentState = StatesFactory.CreateCheckIfEnabledState();
            _currentState.Start();
        }

        // PORTED_RVA: 0x8c5e968
        public void Stop()
        {
            _currentState.Stop();
        }

        // PORTED_RVA: 0x8c5cf98
        public void TriggerState(BaseState nextState)
        {
            _currentState.Stop();
            _currentState = nextState;
            _currentState.Start();
        }

        // PORTED_RVA: 0x8c5e984
        public void Update()
        {
            _currentState.Update();
        }

        // PORTED_RVA: 0x8c5e9a0
        public bool IsFinished()
        {
            return Model.IsFinished;
        }
    }
}
