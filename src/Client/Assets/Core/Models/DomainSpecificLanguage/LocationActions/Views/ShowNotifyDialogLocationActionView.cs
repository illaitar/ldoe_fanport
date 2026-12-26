// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ShowNotifyDialogLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ShowNotifyDialogLocationActionView : LocationActionView<ILocationAction, ShowNotifyDialogLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4649304
        public ShowNotifyDialogLocationActionView(GameManager manager, BattleController battleController, ILocationAction action) : base(manager, battleController, action)
        {
            if (ViewDescription.ShowOnActionStart)
            {
                Show();
            }
        }

        // PORTED_RVA: 0x46493b0
        private void Show()
        {
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "caption_term", ViewDescription.CaptionTerm },
                { "sprite", ViewDescription.Sprite }
            };
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("new_skin_notify", param));
        }

        // PORTED_RVA: 0x4649540
        protected override void OnActionComplete(ILocationAction action)
        {
            if (!ViewDescription.ShowOnActionStart)
            {
                Show();
            }
        }
    }
}
