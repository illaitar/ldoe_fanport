// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OpenPlayerCollectionLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class OpenPlayerCollectionLocationActionView : OpenDialogLocationActionView<OpenPlayerCollectionLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x463bbf4
        public OpenPlayerCollectionLocationActionView(GameManager manager, BattleController battleController, OpenPlayerCollectionLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x463bc64
        protected override void OpenDialog()
        {
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("collection", Manager.Player.Collections.Get<IBuildingCollection>(Action.Description.CollectionId));
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("collection", dialogParams));
        }
    }
}
