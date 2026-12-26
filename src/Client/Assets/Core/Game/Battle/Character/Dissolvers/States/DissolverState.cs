// PORTED_CLASS: Assets.Core.Game.Battle.Character.Dissolvers.States.DissolverState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Dissolvers.States
{
    public abstract class DissolverState
    {
        protected readonly global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine StateMachine;

        // PORTED_RVA: 0x4bddad0
        protected DissolverState(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine stateMachine)
        {
            StateMachine = stateMachine;
        }

        public abstract void Start();
        public abstract void Stop();
        public abstract void Update();
        public abstract bool IsCompleted();
        public abstract bool IsBreakable();
        public abstract void Dispose();
    }
}
