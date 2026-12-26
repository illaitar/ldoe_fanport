// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseTurretLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseTurretLocationActionView : LocationActionView<UseTurretLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x466313c
        public UseTurretLocationActionView(GameManager manager, BattleController battleController, UseTurretLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x46631ac
        protected override void OnActionComplete(ILocationAction action)
        {
            BuilderStructureControllerBase buildingController = BattleController.BuilderController.GetBuildingController(Action.Turret, Action.Turret.X, Action.Turret.Y);
            Dictionary<string, object> paramsDict = new Dictionary<string, object>
            {
                { "collection", Action.Turret.Collection },
                { "complete_fx", buildingController },
                { "builder_turret", Action.Turret }
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("builder_turret", paramsDict));
        }
    }
}
