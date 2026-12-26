// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseTargetLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users.Reasoner;
using Assets.Core.Models.Users.Reasoner.View;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseTargetLocationActionView : LocationActionView<ObjectLocationActionBase, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x46625fc
        public UseTargetLocationActionView(GameManager manager, BattleController battleController, ObjectLocationActionBase action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x466266c
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Action.Target is IReasoner reasoner && reasoner.HasReasons)
            {
                string priorityReason = reasoner.GetPriorityReason();
                FactoryManager.Factory.Build<ReasonView>(priorityReason, priorityReason, reasoner, BattleController.BattleContext).Show(BattleController);
            }
        }
    }
}
