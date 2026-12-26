// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OpenTropohyDialogLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class OpenTropohyDialogLocationActionView : OpenDialogLocationActionView<SimpleOpenDialogLocationAction, SimpleLocationActionViewDescription>
    {
        private GameManager _gameManager;

        // PORTED_RVA: 0x463c2fc
        public OpenTropohyDialogLocationActionView(GameManager manager, BattleController battleController, SimpleOpenDialogLocationAction action)
            : base(manager, battleController, action)
        {
            _gameManager = manager;
        }

        // PORTED_RVA: 0x463c37c
        protected override void OpenDialog()
        {
            Dictionary<string, object> dialogParams = new Dictionary<string, object>(Action.Description.Params);
            dialogParams.Add("workbench", Action.Target.GetProperty<IWorkbench>("workbench"));
            dialogParams.Add("uid", Action.Target.UId);
            dialogParams.Add("location", Action.Context.LocationModel.Description.Id);
            dialogParams.Add("building", Action.Target);
            _gameManager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(Action.Description.DialogId, dialogParams));
        }
    }
}
