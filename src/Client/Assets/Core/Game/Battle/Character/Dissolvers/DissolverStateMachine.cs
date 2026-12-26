// PORTED_CLASS: Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591, 8509

namespace Assets.Core.Game.Battle.Character.Dissolvers
{
    public class DissolverStateMachine
    {
        public enum DissolverStateEnum
        {
            None = 0,
            Idle = 1,
            InitRenderers = 2,
            Dissolve = 3,
        }

        private global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverQueue _queue;
        private global::Assets.Core.Game.Battle.Character.Dissolvers.States.DissolverState _state;

        // PORTED_RVA: 0x4bdd6d8
        public global::Assets.Core.Game.Battle.Character.Dissolvers.Data.DissolverProcessData DissolverProcessData { get; }

        // PORTED_RVA: 0x4bdd6e0
        public global::UnityEngine.Material HidingObjectStandingMaterial { get; }

        // PORTED_RVA: 0x4bdc930
        public DissolverStateMachine(global::Assets.Core.Game.Battle.Character.Dissolvers.Data.DissolverProcessData dissolverProcessData, global::UnityEngine.Material hidingObjectStandingMaterial)
        {
            _queue = new global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverQueue();
            DissolverProcessData = dissolverProcessData;
            HidingObjectStandingMaterial = hidingObjectStandingMaterial;
            TriggerState(DissolverStateEnum.Idle, null);
        }

        // PORTED_RVA: 0x4bdd6e8
        public void TriggerState(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine.DissolverStateEnum id, global::Assets.Core.Game.Battle.Character.Dissolvers.Data.IDissolverStateData data)
        {
            _state?.Stop();
            _state = Create(id, data);
            _state.Start();
        }

        // PORTED_RVA: 0x4bdd75c
        private global::Assets.Core.Game.Battle.Character.Dissolvers.States.DissolverState Create(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine.DissolverStateEnum id, global::Assets.Core.Game.Battle.Character.Dissolvers.Data.IDissolverStateData data)
        {
            return id switch
            {
                DissolverStateEnum.Idle => new global::Assets.Core.Game.Battle.Character.Dissolvers.States.IdleDissolverState(this, data),
                DissolverStateEnum.InitRenderers => new global::Assets.Core.Game.Battle.Character.Dissolvers.States.InitRenderersDissolverState(this, data),
                DissolverStateEnum.Dissolve => new global::Assets.Core.Game.Battle.Character.Dissolvers.States.DissolveDissolverState(this, data),
            };
        }

        // PORTED_RVA: 0x4bdcb24
        public void Update()
        {
            (bool needChange, DissolverStateEnum nextState, global::Assets.Core.Game.Battle.Character.Dissolvers.Data.IDissolverStateData data) = _queue.SelectNextState(_state);
            if (needChange)
            {
                TriggerState(nextState, data);
                return;
            }

            _state.Update();
        }

        // PORTED_RVA: 0x4bdcafc
        public void Enqueue(global::Assets.Core.Game.Battle.Character.Dissolvers.Intent intent)
        {
            _queue.Enqueue(intent);
        }

        // PORTED_RVA: 0x4bdca88
        public void ClearAndEnqueue(global::Assets.Core.Game.Battle.Character.Dissolvers.Intent intent)
        {
            _queue.Clear();
            _queue.Enqueue(intent);
        }

        // PORTED_RVA: 0x4bdcbdc
        public void Dispose()
        {
            _state.Stop();
            _state.Dispose();
        }
    }
}
