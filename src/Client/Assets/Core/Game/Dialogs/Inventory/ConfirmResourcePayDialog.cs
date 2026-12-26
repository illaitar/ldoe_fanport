// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ConfirmResourcePayDialog
using System;
using Assets.Core.Game.Dialogs;
using Assets.Core.Models.Content;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ConfirmResourcePayDialog : ModalDialogController
    {
        private Action<bool> _onClose;
        [SpaceAttribute]
        public Image ResourceIcon;
        public Image PayResourceIcon;
        [SpaceAttribute]
        public CustomText CaptionLabel;
        public CustomText QuestionLabel;
        public CustomText ResourceAmountLabel;
        public CustomText AmountLabel;
        public CustomText PayLabel;
        [SpaceAttribute]
        public Button CancelButton;

        // PORTED_RVA: 0x502eb68
        protected override void OnInit()
        {
            CancelButton.onClick.AddListener(CallCancel);
        }

        // PORTED_RVA: 0x502ebf8
        public void Setup(string contentId)
        {
            ContentView contentView = _manager.References.ContentViews[contentId];
            string resourceId = contentView.ParamsNode.GetString("resource_id", string.Empty);
            string resourceAmount = string.Empty;
            string spriteId = string.Empty;
            if (_manager.Player.Resources.ContainsKey(resourceId))
            {
                resourceAmount = _manager.Player.Resources[resourceId].GetAmount().ToString();
                spriteId = _manager.References.ResourceViewDescriptions[resourceId].Icon;
            }
            else if (_manager.Player.Context.SyncModels.UserModel.Resources.Contains(resourceId))
            {
                resourceAmount = _manager.Player.Context.SyncModels.UserModel.Resources[resourceId].Amount.ToString();
                spriteId = _manager.References.ServerResourceViewDescriptions[resourceId].Icon;
            }

            Sprite sprite = _manager.LoadManager.GetSprite(spriteId);
            ResourceIcon.sprite = sprite;
            PayResourceIcon.sprite = sprite;
            ResourceAmountLabel.text = resourceAmount;
            AmountLabel.text = contentView.ParamsNode.GetString("amount_label", string.Empty);
            PayLabel.text = LocalizationManager.GetTermTranslation(contentView.ParamsNode.GetString("confirm_label", string.Empty));
            CaptionLabel.text = LocalizationManager.GetTermTranslation(contentView.Name);
            QuestionLabel.text = LocalizationManager.GetTermTranslation(contentView.Description);
        }

        // PORTED_RVA: 0x502f418
        public void SetPayAmount(string priceAmount)
        {
            AmountLabel.text = priceAmount;
        }

        // PORTED_RVA: 0x502f430
        public void AddOnConfirm(Action<bool> action)
        {
            _onClose += action;
        }

        // PORTED_RVA: 0x502f4d8
        private void CallOnClose(bool result)
        {
            _onClose?.Invoke(result);
            _onClose = null;
        }

        // PORTED_RVA: 0x502f510
        protected override void OnConfirmButtonClick()
        {
            CallOnClose(true);
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x502f530
        protected override void OnBackgroundButtonClick()
        {
            CallOnClose(false);
            base.OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x502f550
        private void CallCancel()
        {
            PlayClickSound();
            if (IsShow)
            {
                OnBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x502f570
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                OnBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x502f578
        public override void Dispose()
        {
            _onClose = null;
            CancelButton.onClick.RemoveListener(CallCancel);
            base.Dispose();
        }

        // PORTED_RVA: 0x502f628
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x502f6bc
        public ConfirmResourcePayDialog()
        {
        }
    }
}
