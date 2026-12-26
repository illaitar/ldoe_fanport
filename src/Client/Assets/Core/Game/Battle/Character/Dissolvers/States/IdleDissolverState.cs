// PORTED_CLASS: Assets.Core.Game.Battle.Character.Dissolvers.States.IdleDissolverState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Dissolvers.States
{
    public sealed class IdleDissolverState : global::Assets.Core.Game.Battle.Character.Dissolvers.States.DissolverState
    {
        // PORTED_RVA: 0x4bdd880
        public IdleDissolverState(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine stateMachine, global::Assets.Core.Game.Battle.Character.Dissolvers.Data.IDissolverStateData data)
            : base(stateMachine)
        {
        }

        // PORTED_RVA: 0x4bde47c
        public override void Start()
        {
        }

        // PORTED_RVA: 0x4bde480
        public override void Stop()
        {
        }

        // PORTED_RVA: 0x4bde484
        public override void Update()
        {
        }

        // PORTED_RVA: 0x4bde488
        public override bool IsCompleted()
        {
            return true;
        }

        // PORTED_RVA: 0x4bde490
        public override bool IsBreakable()
        {
            return true;
        }

        // PORTED_RVA: 0x4bde498
        public override void Dispose()
        {
        }
    }
}
