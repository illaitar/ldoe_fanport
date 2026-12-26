// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PlaySoundLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PlaySoundLocationActionView : LocationActionView<ILocationAction, PlaySoundLocationActionViewDescription>
    {
        // PORTED_RVA: 0x463fd34
        public PlaySoundLocationActionView(GameManager manager, BattleController battleController, ILocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnComplete += OnActionComplete;
        }

        // PORTED_RVA: 0x463fe58
        protected override void OnDispose()
        {
            Action.OnComplete -= OnActionComplete;
        }

        // PORTED_RVA: 0x463ff34
        protected override void OnActionComplete(ILocationAction action)
        {
            Manager.SoundManager.PlaySound(ViewDescription.Sound);
        }
    }
}
