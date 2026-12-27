// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ConfirmDonateDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.Content;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Ecs.Resource;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ConfirmDonateDialog : ModalDialogController
    {
        private Action<bool> _onClose;

        [Space]
        public CustomText CaptionLabel;
        public CustomText QuestionLabel;
        public CustomText DonateAmountLabel;
        public Image DonateIcon;
        public CustomText AmountLabel;
        public CustomText PayLabel;

        [Space]
        public Button CancelButton;
        private IResource _coins;

        // PORTED_RVA: 0x502ca9c
        protected override void OnInit()
        {
            CancelButton.onClick.AddListener(CallCancel);
            _coins = _manager.Player.Context.SyncModels.UserModel.Resources["coins"];
            UpdateDonate();
        }

        // PORTED_RVA: 0x502cdb8
        private void CoinsOnChanged(IResource resource, long oldValue, long newValue)
        {
            UpdateDonate();
        }

        // PORTED_RVA: 0x502cce4
        private void UpdateDonate()
        {
            DonateAmountLabel.text = _coins.Amount.ToString();
        }

        // PORTED_RVA: 0x502cdbc
        public void SetResource(string resource)
        {
            _coins = _manager.Player.Context.SyncModels.UserModel.Resources[resource];
            DonateIcon.sprite = _manager.LoadManager.GetSprite(_manager.References.ServerResourceViewDescriptions[resource].IconSmall);
        }

        // PORTED_RVA: 0x502cffc
        public void SetText(string contentId, string amount)
        {
            ContentView contentView = _manager.References.ContentViews[contentId];
            AmountLabel.text = amount;
            PayLabel.text = LocalizationManager.GetTermTranslation(contentView.ParamsNode.GetString("confirm_label", string.Empty));
            CaptionLabel.text = LocalizationManager.GetTermTranslation(contentView.Name);
            QuestionLabel.text = LocalizationManager.GetTermTranslation(contentView.Description);
        }

        // PORTED_RVA: 0x502d1c4
        public void AddOnConfirm(Action<bool> action)
        {
            _onClose += action;
        }

        // PORTED_RVA: 0x502d26c
        protected override void OnConfirmButtonClick()
        {
            CallOnClose(true);
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x502d2c4
        protected override void OnBackgroundButtonClick()
        {
            CallOnClose(false);
            base.OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x502d28c
        private void CallOnClose(bool result)
        {
            _onClose?.Invoke(result);
            _onClose = null;
        }

        // PORTED_RVA: 0x502d2e4
        private void CallCancel()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (IsShow)
            {
                OnBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x502d34c
        protected override void OnShow()
        {
            base.OnShow();
            UpdateDonate();
            _coins.AmountChanged += CoinsOnChanged;
        }

        // PORTED_RVA: 0x502d450
        protected override void OnHide()
        {
            base.OnHide();
            _onClose = null;
            _coins.AmountChanged -= CoinsOnChanged;
        }

        // PORTED_RVA: 0x502d560
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x502d570
        public override void Dispose()
        {
            _coins.AmountChanged -= CoinsOnChanged;
            _onClose = null;
            CancelButton.onClick.RemoveListener(CallCancel);
            base.Dispose();
        }

        // PORTED_RVA: 0x502d6e8
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x502d77c
        public ConfirmDonateDialog()
        {
        }
    }
}
