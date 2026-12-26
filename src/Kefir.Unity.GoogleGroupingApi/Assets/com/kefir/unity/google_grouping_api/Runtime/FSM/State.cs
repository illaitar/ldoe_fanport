// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.State
namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    public abstract class State
    {
        protected bool _inProcess;
        protected readonly Model _model;
        protected readonly StateMachine _stateMachine;

        public abstract string Id { get; }

        // PORTED_RVA: 0x8c5201c
        protected State(StateMachine stateMachine, Model model)
        {
            _stateMachine = stateMachine;
            _model = model;
            _inProcess = false;
        }

        // PORTED_RVA: 0x8c54e50
        public void Start()
        {
            _inProcess = true;
            OnStart();
        }

        // PORTED_RVA: 0x8c54e64
        public void Stop()
        {
            _inProcess = false;
            OnStop();
        }

        // PORTED_RVA: 0x8c54e74
        public void Update()
        {
            if (_inProcess)
            {
                OnUpdate();
            }
        }

        // PORTED_RVA: 0x8c521ec
        public void Log(string text)
        {
            _model.Log("State: " + Id + ", " + text);
        }

        protected abstract void OnStart();
        protected abstract void OnStop();
        protected abstract void OnUpdate();
    }
}
