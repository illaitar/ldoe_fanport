// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext.BehaviourContextBase
using Assets.Core.Game.Battle;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext
{
    public abstract class BehaviourContextBase : IBehaviourContext
    {
        // PORTED_RVA: 0x5d526f4
        public BattleController BattleController { get; }

        // PORTED_RVA: 0x5d526fc
        protected BehaviourContextBase(BattleController battleController)
        {
            BattleController = battleController;
        }
    }
}
