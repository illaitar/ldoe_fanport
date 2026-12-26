// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PlayerCollectionObjectDialogLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PlayerCollectionObjectDialogLocationActionView : OpenDialogLocationActionView<SimpleOpenDialogLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly GameManager _manager;

        // PORTED_RVA: 0x463ff90
        public PlayerCollectionObjectDialogLocationActionView(GameManager manager, BattleController battleController, SimpleOpenDialogLocationAction action)
            : base(manager, battleController, action)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x4640010
        protected override void OpenDialog()
        {
            LyingObjectModel target = (LyingObjectModel)Action.Target;
            PlayerCollectionComponentDescription collectionComponent = target.Description.Components.Get<PlayerCollectionComponentDescription>("collection");
            KeyValuePair<GameObject, ILocationObjectController> pair = BattleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair(target);
            Dictionary<string, object> dialogParams = new Dictionary<string, object>(Action.Description.Params);
            dialogParams["collection"] = collectionComponent.GetCollection(_manager.Player);
            dialogParams["complete_fx"] = pair.Value.Container as ICollectionCompleteFx;
            _manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(Action.Description.DialogId, dialogParams));
        }
    }
}
