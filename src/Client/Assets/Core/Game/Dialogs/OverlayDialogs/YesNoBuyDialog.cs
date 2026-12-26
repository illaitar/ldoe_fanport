// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.YesNoBuyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public sealed class YesNoBuyDialog : YesNoDialog
    {
        public Button CloseButton;
        public Image ConfirmIcon;
        public CustomText CancelButtonCaption;
        public CustomText ConfirmPrice;
        public StateElementBase ConfirmButtonState;
        public StateElementBase ButtonsState;

        // PORTED_RVA: 0x4f1ea44
        protected override void OnInit()
        {
            base.OnInit();
            CloseButton.onClick.AddListener(OnCancelClick);
        }

        // PORTED_RVA: 0x4f1eacc
        protected override void OnDispose()
        {
            base.OnDispose();
            CloseButton.onClick.RemoveListener(OnCancelClick);
        }

        // PORTED_RVA: 0x4f1ec28
        protected override void OnSetupParams()
        {
            base.OnSetupParams();
            UpdateButtonsState();
            UpdateConfirmIcon();
            UpdateConfirmPrice();
            UpdateConfirmButtonState();
            UpdateCancelButton();
        }

        // PORTED_RVA: 0x4f1efb4
        private void UpdateCancelButton()
        {
            CancelButtonCaption.text = LocalizationManager.GetTermTranslation(GetParam("cancel_button_text", "ui_cancel_button"), true);
        }

        // PORTED_RVA: 0x4f1ed50
        private void UpdateButtonsState()
        {
            ButtonsState.State = GetParam("buttons_state", 0);
        }

        // PORTED_RVA: 0x4f1ef28
        private void UpdateConfirmButtonState()
        {
            ConfirmButtonState.State = GetParam("confirm_button_state", 0);
        }

        // PORTED_RVA: 0x4f1eea0
        private void UpdateConfirmPrice()
        {
            ConfirmPrice.text = GetParam<string>("confirm_price");
        }

        // PORTED_RVA: 0x4f1eddc
        private void UpdateConfirmIcon()
        {
            string icon = GetParam<string>("confirm_icon");
            if (string.IsNullOrEmpty(icon))
            {
                return;
            }

            ConfirmIcon.sprite = _manager.LoadManager.GetSprite(icon);
        }

        // PORTED_RVA: 0x4f1f0b4
        public YesNoBuyDialog()
        {
        }
    }
}
