// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DelayLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DelayLocationActionView : LocationActionView<DelayLocationAction<DelayLocationActionDescription>, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45fe2c0
        public DelayLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
            Action.DelayComplete += OnDelayComplete;
        }

        // PORTED_RVA: 0x45fe394
        protected virtual void OnDelayComplete()
        {
        }

        // PORTED_RVA: 0x45fe398
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x45fe39c
        protected override void OnDispose()
        {
            Action.DelayComplete -= OnDelayComplete;
            base.OnDispose();
        }
    }
}
