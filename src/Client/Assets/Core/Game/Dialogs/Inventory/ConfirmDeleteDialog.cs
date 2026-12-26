// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ConfirmDeleteDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ConfirmDeleteDialog : ModalDialogController
    {
        [Space]
        public Button CancelButton;
        public CustomText DeleteLabel;
        private string _deleteTerm;
        private const string DeleteStr = "ui_delete_dialog_question";

        // PORTED_RVA: 0x502c554
        // PORTED_RVA: 0x502c604
        private event Action<bool> OnClose;

        // PORTED_RVA: 0x502c6b4
        public void Setup(string deleteTerm)
        {
            _deleteTerm = deleteTerm;
            DeleteLabel.text = LocalizationManager.GetTermTranslation(_deleteTerm);
        }

        // PORTED_RVA: 0x502c768
        protected override void OnInit()
        {
            CancelButton.onClick.AddListener(CallCancel);
            Setup(DeleteStr);
        }

        // PORTED_RVA: 0x502c890
        private void CallCancel()
        {
            PlayClickSound();
            if (IsShow)
            {
                OnBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x502c8b0
        protected override void OnBackgroundButtonClick()
        {
            OnClose?.Invoke(false);
            base.OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x502c8e4
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x502c8f4
        protected override void OnConfirmButtonClick()
        {
            OnClose?.Invoke(true);
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x502c928
        public void AddOnClose(Action<bool> onClose)
        {
            OnClose += onClose;
        }

        // PORTED_RVA: 0x502c92c
        protected override void OnHide()
        {
            OnClose = null;
        }

        // PORTED_RVA: 0x502c950
        public override void Dispose()
        {
            OnClose = null;
            CancelButton.onClick.RemoveListener(CallCancel);
            base.Dispose();
        }

        // PORTED_RVA: 0x502ca00
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x502ca94
        public ConfirmDeleteDialog()
        {
        }
    }
}
