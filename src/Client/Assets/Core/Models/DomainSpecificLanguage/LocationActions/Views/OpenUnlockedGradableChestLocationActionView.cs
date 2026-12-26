// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OpenUnlockedGradableChestLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class OpenUnlockedGradableChestLocationActionView : UnlockChestLocationActionView
    {
        // PORTED_RVA: 0x463c6c4
        public OpenUnlockedGradableChestLocationActionView(GameManager manager, BattleController battleController, UnlockLootObjectLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x463c6cc
        protected override void ShowDialog()
        {
            InventoryStackView stackView = Manager.References.InventoryStackViews[_structureController.Building.Description.Id];
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("furniture_structure_controller", _structureController);
            dialogParams.Add("inventories", GetInventories());
            dialogParams.Add("title_icon", _structureView.LootTitleSprite);
            dialogParams.Add("title_label", LocalizationManager.GetTermTranslation(stackView.Name));
            dialogParams.Add("loot_source", _structureView.AnalyticsTag);
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams(ViewDescription.LootDialogId, dialogParams));
            if (!string.IsNullOrEmpty(_structureView.LootSound))
            {
                Manager.SoundManager.PlaySound(_structureView.LootSound);
            }
        }
    }
}
