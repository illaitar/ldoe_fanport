// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext.WorkerBehaviourViewContext
using Assets.Core.Game.Battle;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext
{
    public class WorkerBehaviourViewContext : BehaviourViewContextBase
    {
        private readonly Worker _worker;

        // PORTED_RVA: 0x5d2a494
        public Worker Worker => _worker;

        // PORTED_RVA: 0x5d2a49c
        public WorkerBehaviourViewContext(BattleController battleController, Worker worker)
            : base(battleController)
        {
            _worker = worker;
        }
    }
}
