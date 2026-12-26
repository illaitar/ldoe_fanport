// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseWatchtowerLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseWatchtowerLocationActionView : LocationActionView<UseWatchtowerLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x46633cc
        public UseWatchtowerLocationActionView(GameManager manager, BattleController battleController, UseWatchtowerLocationAction action)
            : base(manager, battleController, action)
        {
            Action.CollectionFinalize += OnCollectionFinalize;
        }

        // PORTED_RVA: 0x46634a4
        private void OnCollectionFinalize()
        {
            Manager.AnalyticsManager.CollectionFinalize(Action.Collection.Description.Id);
        }

        // PORTED_RVA: 0x46635e4
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x46635e8
        protected override void OnDispose()
        {
            Action.CollectionFinalize -= OnCollectionFinalize;
            base.OnDispose();
        }
    }
}
