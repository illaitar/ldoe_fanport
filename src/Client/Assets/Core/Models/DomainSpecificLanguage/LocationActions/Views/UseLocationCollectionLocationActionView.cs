// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseLocationCollectionLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseLocationCollectionLocationActionView : OpenDialogLocationActionView<SimpleOpenDialogLocationAction, SimpleLocationActionViewDescription>
    {
        private Arguments.Arguments _arguments;

        // PORTED_RVA: 0x4660790
        public UseLocationCollectionLocationActionView(GameManager manager, BattleController battleController, SimpleOpenDialogLocationAction action)
            : base(manager, battleController, action)
        {
            _arguments = new Arguments.Arguments();
            _arguments.Set<IEntity>("character", Manager.Player.Character);
        }

        // PORTED_RVA: 0x4660880
        protected override void OnActionComplete(ILocationAction action)
        {
            string viewId = Action.Target.GetProperty<IPrimitiveProperty<string>>("view_id").Value;
            ContentView contentView = Manager.Player.References.ContentViews[viewId];
            IBuildingCollection collection = Manager.Player.Get<IBuildingCollection>(contentView.ParamsNode.GetString("collection_id", ""));
            CollectionView collectionView = Manager.References.CollectionViews[collection.Description.Id];
            LocationDecorCollectionController decorController = BattleController.LocationController.ObjectsCollection.GetViewController<LocationDecorCollectionController>(Action.Target);
            if (collection.IsCompleted)
            {
                OnCollectionComplete(decorController, _arguments);
                return;
            }

            Dictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "collection", collection },
                { "complete_fx", decorController }
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(collectionView.DialogID, dialogParams));
            base.OnActionComplete(action);
        }

        // PORTED_RVA: 0x4660e30
        protected virtual void OnCollectionComplete(LocationDecorCollectionController controller, Arguments.Arguments arguments)
        {
        }

        // PORTED_RVA: 0x4660e34
        protected override void OpenDialog()
        {
        }
    }
}
