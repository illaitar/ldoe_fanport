// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.EventTimer.BasePenaltyBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.EventTimer
{
    public abstract class BasePenaltyBehaviour
    {
        protected readonly global::Assets.Core.Manager.GameManager _manager;
        protected readonly global::Assets.Core.Models.Entity.IEntity _entity;
        protected readonly global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.EventTimerContainer _container;
        protected bool _isTimerStarted;

        // PORTED_RVA: 0x4cdafb8
        protected BasePenaltyBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.EventTimerContainer container)
        {
            _manager = manager;
            _entity = entity;
            _container = container;
        }

        // PORTED_RVA: 0x4cdb018
        public void SetTimerStarted(bool value)
        {
            _isTimerStarted = value;
        }

        public abstract void Init();
        public abstract void Dispose();
        public abstract int GetResourceAmount();
    }
}
