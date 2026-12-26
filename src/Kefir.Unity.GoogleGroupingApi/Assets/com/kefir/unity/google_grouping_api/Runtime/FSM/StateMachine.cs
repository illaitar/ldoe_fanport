// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.StateMachine
namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    public class StateMachine
    {
        // PORTED_RVA: 0x8c54e8c
        // PORTED_RVA: 0x8c54e94
        internal Model Model { get; private set; }

        // PORTED_RVA: 0x8c54e9c
        internal StatesFactory StatesFactory { get; }

        private State _state;

        // PORTED_RVA: 0x8c54ea4
        public StateMachine(IGoogleGroupingApiContext context)
        {
            Model = new Model(context);
            StatesFactory = new StatesFactory(this, Model);
        }

        // PORTED_RVA: 0x8c54fa4
        public void Start()
        {
            Model.Log("StateMachine Start");
            TriggerState(StatesFactory.CreateCheckTokenState());
        }

        // PORTED_RVA: 0x8c5506c
        public void Stop()
        {
            Model.Log("StateMachine Stop");
            _state?.Stop();
        }

        // PORTED_RVA: 0x8c550e0
        public void Update()
        {
            _state?.Update();
        }

        // PORTED_RVA: 0x8c522ec
        public void TriggerState(State state)
        {
            string prev = _state != null ? _state.Id : "";
            Model.Log("StateMachine TriggerState prev: " + prev + ", next: " + state.Id);
            _state?.Stop();
            _state = state;
            _state.Start();
        }
    }
}
