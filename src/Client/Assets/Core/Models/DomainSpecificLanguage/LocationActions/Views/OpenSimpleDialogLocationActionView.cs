// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OpenSimpleDialogLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class OpenSimpleDialogLocationActionView : OpenDialogLocationActionView<SimpleOpenDialogLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly GameManager _gameManager;

        // PORTED_RVA: 0x463bdf8
        public OpenSimpleDialogLocationActionView(GameManager manager, BattleController battleController, SimpleOpenDialogLocationAction action)
            : base(manager, battleController, action)
        {
            _gameManager = manager;
        }

        // PORTED_RVA: 0x463be78
        protected override void OpenDialog()
        {
            Dictionary<string, object> dialogParams = new Dictionary<string, object>(Action.Description.Params);
            dialogParams["target_object"] = Action.Target;
            dialogParams["battle_context"] = Action.Context;
            _gameManager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(Action.Description.DialogId, dialogParams));
        }
    }
}
