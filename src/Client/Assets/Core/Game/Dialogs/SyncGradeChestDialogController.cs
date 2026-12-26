// PORTED_CLASS: Assets.Core.Game.Dialogs.SyncGradeChestDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Sync;
using I2.Loc;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Inventories;
using Models.InventoryItemInfo;
using Models.Model.Inventory;
using Models.Model.InventoryItem;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public class SyncGradeChestDialogController : YesNowNotifyDialog
    {
        [Space]
        [SerializeField]
        private CustomText _captionLabel;
        [SerializeField]
        private CustomText _okButtonLabel;
        [Space]
        [SerializeField]
        private List<SyncGradeChestItemController> _payItems;
        private TooltipModelView _tooltipModelView;

        // PORTED_RVA: 0x4d39f5c
        public void Setup(ISizeInventoryModel inventoryModel, IPlayerEntityModel playerModel)
        {
            _okButtonLabel.text = LocalizationManager.GetTermTranslation("ui_turret_upgrade_button", true, 0, true, false, null, null, true);
            _tooltipModelView = _manager.ModelView.TooltipModelView;
            ISizeInventoryGradeDescription gradeDescription = inventoryModel.GetGradeDescription(inventoryModel.CurrentGrade);
            int size = inventoryModel.Size;
            int additionalSlots = gradeDescription.AdditionalSlots;
            _captionLabel.text = string.Format(
                LocalizationManager.GetTermTranslation("sync_gradable_chest_size_caption", true, 0, true, false, null, null, true),
                additionalSlots + size);

            int index = 0;
            foreach (KeyValuePair<IInventoryItemDescription, int> priceItem in gradeDescription.PriceItems)
            {
                SyncGradeChestItemController payItem = _payItems[index];
                SyncInventoryItemViewDescription viewDescription = _manager.References.SyncInventoryItemViewDescriptions[priceItem.Key.Id];
                IInventoryItemInfo itemInfo = playerModel.InventoryInfoAgent.InventoryInfoController[priceItem.Key];
                payItem.Init(_manager.LoadManager, _tooltipModelView, priceItem.Key, viewDescription.Icon, itemInfo.Amount, priceItem.Value);
                index++;
            }

            while (index < _payItems.Count)
            {
                _payItems[index].Dispose();
                index++;
            }

            ConfirmButton.interactable = inventoryModel.CheckGrade(playerModel.EntityForBehavior);
        }

        // PORTED_RVA: 0x4d3ac14
        private void DisposePayItems()
        {
            foreach (SyncGradeChestItemController payItem in _payItems)
            {
                payItem.Dispose();
            }
        }

        // PORTED_RVA: 0x4d3ad50
        protected override void OnHidden()
        {
            DisposePayItems();
            base.OnHidden();
        }

        // PORTED_RVA: 0x4d3ad6c
        public override void Dispose()
        {
            DisposePayItems();
            base.Dispose();
        }

        // PORTED_RVA: 0x4d3ad88
        public SyncGradeChestDialogController()
        {
        }
    }
}
