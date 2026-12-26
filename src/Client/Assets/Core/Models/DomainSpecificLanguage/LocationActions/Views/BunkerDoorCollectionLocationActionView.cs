// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.BunkerDoorCollectionLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class BunkerDoorCollectionLocationActionView : LocationActionView<UseBunkerDoorCollectionLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45f0384
        public BunkerDoorCollectionLocationActionView(GameManager manager, BattleController battleController, UseBunkerDoorCollectionLocationAction action)
            : base(manager, battleController, action)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data["collection"] = Action.Building.Get<IBuildingCollection>("collection");
            data["complete_fx"] = battleController.BuilderController.GetBuildingController(Action.Building);
            manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("bunker", data));
        }

        // PORTED_RVA: 0x45f0604
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
