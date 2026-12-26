// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OpenBuildingDialogLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public sealed class OpenBuildingDialogLocationActionView : OpenDialogLocationActionView<SimpleOpenDialogLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x463b244
        public OpenBuildingDialogLocationActionView(GameManager manager, BattleController battleController, SimpleOpenDialogLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x463b2b4
        protected override void OpenDialog()
        {
            Dictionary<string, object> dialogParams = new Dictionary<string, object>(Action.Description.Params);
            dialogParams.Add("building", (IBuilding)Action.Target);
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(Action.Description.DialogId, dialogParams));
        }
    }
}
