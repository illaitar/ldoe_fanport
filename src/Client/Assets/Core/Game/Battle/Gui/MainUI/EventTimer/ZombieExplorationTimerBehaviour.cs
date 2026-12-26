// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.EventTimer.ZombieExplorationTimerBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.EventTimer
{
    public class ZombieExplorationTimerBehaviour : global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.TimerBehaviour
    {
        // PORTED_RVA: 0x4cdc200
        public ZombieExplorationTimerBehaviour(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.EventTimerContainer container, global::Assets.Core.Game.Battle.Gui.MainUI.EventTimer.ITimerResourcesWatcher timerResourcesWatcher, global::System.Collections.Generic.IDictionary<string, object> contentParam) : base(manager, entity, container, timerResourcesWatcher, contentParam)
        {
        }

        // PORTED_RVA: 0x4cdf500
        public override void OnTimerExpired()
        {
            _manager.Player.ZombieExplorationContracts.Update();
        }
    }
}
