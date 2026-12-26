// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.NotifyActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    internal class NotifyActionView : LocationActionView<ILocationAction, NotifyActionViewDescription>
    {
        // PORTED_RVA: 0x4635be4
        public NotifyActionView(GameManager manager, BattleController battleController, ILocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4635c54
        protected override void OnInit()
        {
            base.OnInit();
            BattleController.BattleUiController.FollowNotify(LocalizationManager.GetTermTranslation(ViewDescription.Message), ViewDescription.Hud, true);
        }

        // PORTED_RVA: 0x4635d40
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
