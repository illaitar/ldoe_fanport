// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ActionStacksPayLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ActionStacksPayLocationActionView : LocationActionView<ActionStacksPayLocationAction, PlaySoundLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45e83ec
        public ActionStacksPayLocationActionView(GameManager manager, BattleController battleController, ActionStacksPayLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnComplete += OnActionComplete;
        }

        // PORTED_RVA: 0x45e84c0
        protected override void OnDispose()
        {
            Action.OnComplete -= OnActionComplete;
        }

        // PORTED_RVA: 0x45e854c
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Action.Result)
            {
                Manager.SoundManager.PlaySound(ViewDescription.Sound);
            }
        }
    }
}
