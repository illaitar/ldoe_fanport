// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext.WorkerBehaviourContext
using Assets.Core.Game.Battle;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext
{
    public class WorkerBehaviourContext : BehaviourContextBase
    {
        private readonly Worker _worker;

        // PORTED_RVA: 0x5d5275c
        public Worker Worker => _worker;

        // PORTED_RVA: 0x5d4c710
        public WorkerBehaviourContext(BattleController battleController, Worker worker)
            : base(battleController)
        {
            _worker = worker;
        }
    }
}
