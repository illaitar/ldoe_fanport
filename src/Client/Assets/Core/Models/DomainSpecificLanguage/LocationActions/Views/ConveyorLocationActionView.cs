// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ConveyorLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.LootObjects.Views;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ConveyorLocationActionView : LocationActionView<ConveyorLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45fa6a8
        public ConveyorLocationActionView(GameManager manager, BattleController battleController, ConveyorLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45fa718
        protected override void OnActionComplete(ILocationAction action)
        {
            LocationChestController controller = BattleController.LocationController.ObjectsCollection.LocationLoots[(LootObjectModel)Action.Target];
            controller.UpdateViewStateByLockCount(false);
            LootObjectView lootView = Manager.References.LootObjectViews[controller.LootModel.Id];
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("inventories", controller.LootModel.Inventories);
            data.Add("title_icon", lootView.TitleIcon);
            data.Add("title_label", LocalizationManager.GetTermTranslation(lootView.TitleName));
            data.Add("loot_source", "loot");
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("loot", data));
            Manager.SoundManager.PlaySound(lootView.LootSounds[controller.LootModel.PrefabIndex]);
        }
    }
}
