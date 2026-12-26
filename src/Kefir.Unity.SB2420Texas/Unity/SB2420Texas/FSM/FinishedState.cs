// PORTED_CLASS: Unity.SB2420Texas.FSM.FinishedState
namespace Unity.SB2420Texas.FSM
{
    public class FinishedState : BaseState
    {
        private readonly SB2420StateMachineModel _model;

        // PORTED_RVA: 0x8c5d1a4
        public FinishedState(SB2420StateMachineModel model)
        {
            _model = model;
        }

        // PORTED_RVA: 0x8c5d1d4
        public override void Start()
        {
            _model.IsFinished = true;
        }

        // PORTED_RVA: 0x8c5d1f0
        public override void Stop()
        {
        }

        // PORTED_RVA: 0x8c5d1f4
        public override void Update()
        {
        }
    }
}
