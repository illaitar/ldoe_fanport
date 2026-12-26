// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ProtectedConfirmDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class ProtectedConfirmDialog : YesNowNotifyDialog
    {
        public CustomText ValidationKeyLabel;
        public TMP_InputField InputField;
        private string _validationKey;

        // PORTED_RVA: 0x4f16c7c
        public string ValidationKey => _validationKey;

        // PORTED_RVA: 0x4f16c84
        protected override void OnInit()
        {
            base.OnInit();
            InputField.onSubmit.AddListener(OnSubmit);
        }

        // PORTED_RVA: 0x4f16d20
        protected override void OnShow()
        {
            _validationKey = Random.Range(1000, 9999).ToString();
            InputField.text = string.Empty;
            ShowValidationKey(_validationKey);
        }

        // PORTED_RVA: 0x4f16dc8
        protected virtual void ShowValidationKey(string key)
        {
            ValidationKeyLabel.SetText(key);
        }

        // PORTED_RVA: 0x4f16de0
        protected override void OnConfirmButtonClick()
        {
            if (Validate(InputField.text))
            {
                base.OnConfirmButtonClick();
                return;
            }

            InputField.text = string.Empty;
        }

        // PORTED_RVA: 0x4f16e3c
        protected bool Validate(string userInput)
        {
            return _validationKey == userInput;
        }

        // PORTED_RVA: 0x4f16e48
        protected virtual void OnSubmit(string userInput)
        {
        }

        // PORTED_RVA: 0x4f16e4c
        public override void Dispose()
        {
            InputField.onSubmit.RemoveListener(OnSubmit);
            base.Dispose();
        }

        // PORTED_RVA: 0x4f16fc0
        public ProtectedConfirmDialog()
        {
        }
    }
}
