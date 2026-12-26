// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ExtractorStartLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ExtractorStartLocationActionView : LocationActionView<ExtractorStartLocationAction, PlaySoundLocationActionViewDescription>
    {
        // PORTED_RVA: 0x46078b4
        public ExtractorStartLocationActionView(GameManager manager, BattleController battleController, ExtractorStartLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnComplete += OnActionComplete;
        }

        // PORTED_RVA: 0x4607988
        protected override void OnDispose()
        {
            Action.OnComplete -= OnActionComplete;
        }

        // PORTED_RVA: 0x4607a14
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Action.Result)
            {
                Manager.SoundManager.PlaySound(ViewDescription.Sound);
            }
        }
    }
}
