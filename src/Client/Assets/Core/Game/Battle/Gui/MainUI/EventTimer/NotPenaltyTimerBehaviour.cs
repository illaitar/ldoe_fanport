// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.EventTimer.NotPenaltyTimerBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.EventTimer
{
    public class NotPenaltyTimerBehaviour : global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.BasePenaltyBehaviour
    {
        // PORTED_RVA: 0x4cdd72c
        public NotPenaltyTimerBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.EventTimerContainer container) : base(manager, entity, container)
        {
        }

        // PORTED_RVA: 0x4cdd730
        public override void Init()
        {
        }

        // PORTED_RVA: 0x4cdd734
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4cdd738
        public override int GetResourceAmount()
        {
            return 0;
        }
    }
}
