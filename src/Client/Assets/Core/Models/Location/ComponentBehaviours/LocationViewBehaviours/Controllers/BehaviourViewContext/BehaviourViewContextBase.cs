// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext.BehaviourViewContextBase
using Assets.Core.Game.Battle;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext
{
    public abstract class BehaviourViewContextBase : IBehaviourViewContext
    {
        // PORTED_RVA: 0x5d2a428
        public BattleController BattleController { get; }

        // PORTED_RVA: 0x5d2a430
        public Player Player { get; }

        // PORTED_RVA: 0x5d2a438
        protected BehaviourViewContextBase(BattleController battleController)
        {
            BattleController = battleController;
            Player = battleController.Manager.Player;
        }
    }
}
