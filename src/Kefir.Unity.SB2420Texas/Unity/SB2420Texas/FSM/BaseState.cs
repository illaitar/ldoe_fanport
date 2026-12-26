// PORTED_CLASS: Unity.SB2420Texas.FSM.BaseState
namespace Unity.SB2420Texas.FSM
{
    public abstract class BaseState
    {
        // PORTED_RVA: 0x8c5cd08
        protected BaseState()
        {
        }

        public abstract void Start();
        public abstract void Stop();
        public abstract void Update();
    }
}
