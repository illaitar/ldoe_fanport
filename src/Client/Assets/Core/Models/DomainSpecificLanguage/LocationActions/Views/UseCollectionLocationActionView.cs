// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseCollectionLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseCollectionLocationActionView : LocationActionView<UseCollectionLocationAction, SimpleLocationActionViewDescription>
    {
        private BuilderStructureControllerBase _structureController;

        // PORTED_RVA: 0x465d4a4
        public UseCollectionLocationActionView(GameManager manager, BattleController battleController, UseCollectionLocationAction action)
            : base(manager, battleController, action)
        {
            _structureController = BattleController.BuilderController.GetBuildingController(Action.Building, Action.Building.X, Action.Building.Y);
            Vector3 direction = (GetUseTransform().position - Action.Character.Position).normalized;
            Action.Character.SetRotation(direction.RotationVector(), true);
        }

        // PORTED_RVA: 0x465d77c
        private Transform GetUseTransform()
        {
            return _structureController.Container.UseTransform != null
                ? _structureController.Container.UseTransform
                : _structureController.Container.Transform;
        }

        // PORTED_RVA: 0x465d824
        protected override void OnActionComplete(ILocationAction action)
        {
            IBuildingCollection collection = Action.Building.Get<IBuildingCollection>("collection");
            CollectionView collectionView = Manager.References.CollectionViews[collection.Description.Id];
            if (!collection.IsCompleted)
            {
                Dictionary<string, object> dialogParams = new Dictionary<string, object>
                {
                    { "collection", collection },
                    { "complete_fx", _structureController },
                    { "building", Action.Building }
                };
                Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(collectionView.DialogID, dialogParams));
                return;
            }

            if (_structureController.Building.Id != "buildingsite_radiotable")
            {
                return;
            }

            if (_structureController is RadioStructureController && Manager.LocationsManager.Current.Id == "home")
            {
                Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("radio", null));
            }
        }
    }
}
