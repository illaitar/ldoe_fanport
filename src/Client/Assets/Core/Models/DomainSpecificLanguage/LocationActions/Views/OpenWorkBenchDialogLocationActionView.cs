// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OpenWorkBenchDialogLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public sealed class OpenWorkBenchDialogLocationActionView : OpenDialogLocationActionView<SimpleOpenDialogLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x463cbf4
        public OpenWorkBenchDialogLocationActionView(GameManager manager, BattleController battleController, SimpleOpenDialogLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x463cc64
        protected override void OpenDialog()
        {
            Dictionary<string, object> dialogParams = new Dictionary<string, object>(Action.Description.Params);
            if (!Action.Description.Params.ContainsKey("player_workbench"))
            {
                if (Action.Target is MultiWorkbenchFurnitureBuilding multiWorkbench)
                {
                    dialogParams.Add("workbenches", multiWorkbench.Workbenches);
                }
                else
                {
                    dialogParams.Add("workbench", Action.Target.GetProperty<IWorkbench>("workbench"));
                }
            }

            dialogParams.Add("uid", Action.Target.UId);
            dialogParams.Add("location", Action.Context.LocationModel.Description.Id);
            if (Action.Target is IBuilding building)
            {
                dialogParams.Add("building", building);
            }

            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(Action.Description.DialogId, dialogParams));
        }
    }
}
