// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.RunAtvHarpoonSelectorIfPossibleLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    internal class RunAtvHarpoonSelectorIfPossibleLocationActionView : AtvHarpoonSelectorAssociatedLocationActionView<RunAtvHarpoonSelectorIfPossibleLocationAction, AtvHarpoonSelectorAssociatedLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4647038
        public RunAtvHarpoonSelectorIfPossibleLocationActionView(GameManager manager, BattleController battleController, RunAtvHarpoonSelectorIfPossibleLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x46470a8
        protected override void OnInit()
        {
            base.OnInit();
            ResolveHarpoonTargetSelector();
        }

        // PORTED_RVA: 0x46470f8
        private void ResolveHarpoonTargetSelector()
        {
            if (CheckStack() && TryResolveSelector(out HarpoonTargetSelector selector))
            {
                Action.Selector = selector;
            }
        }

        // PORTED_RVA: 0x4647194
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
