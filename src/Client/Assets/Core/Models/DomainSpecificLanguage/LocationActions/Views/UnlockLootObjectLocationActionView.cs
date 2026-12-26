// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UnlockLootObjectLocationActionView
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
    public class UnlockLootObjectLocationActionView : UnlockLootObjectLocationActionViewBase<UnlockLootObjectLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x465b4d0
        public UnlockLootObjectLocationActionView(GameManager manager, BattleController battleController, UnlockLootObjectLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x465b540
        protected override void OnUnlocked()
        {
            LocationChestController lootController = GetLootController();
            lootController.UpdateViewStateByLockCount(false);
            LootObjectModel lootModel = (LootObjectModel)Action.Target;
            LootObjectView lootObjectView = Manager.References.LootObjectViews[lootController.LootModel.LootDescription.Id];
            DialogModelView dialogModelView = Manager.ModelView.DialogsModel;
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("inventories", lootModel.Inventories);
            dialogParams.Add("title_icon", lootObjectView.TitleIcon);
            dialogParams.Add("title_label", LocalizationManager.GetTermTranslation(lootObjectView.TitleName));
            dialogParams.Add("loot_source", "loot");
            dialogModelView.ShowDialogAsync(new DialogParams("loot", dialogParams));
            if (lootObjectView.LootSounds.Count > lootModel.PrefabIndex)
            {
                Manager.SoundManager.PlaySound(lootObjectView.LootSounds[lootModel.PrefabIndex]);
            }
        }
    }
}
