// PORTED_CLASS: Assets.Core.Game.Dialogs.SystemRequirementsDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class SystemRequirementsDialogController : ModalDialogController
    {
        public Action<bool> OnConfirm;
        public CustomText Text;
        public Button CheckBox;
        public Image ChackBoxItem;

        // PORTED_RVA: 0x4d3bc64
        protected override void OnInit()
        {
            CheckBox.onClick.AddListener(OnClick);
            FillWarningText();
        }

        // PORTED_RVA: 0x4d3bd08
        private void FillWarningText()
        {
            Text.text = LocalizationManager.GetTermTranslation("system_requirements_dialog_android_memory_text", true, 0, true, false, null, null, true);
        }

        // PORTED_RVA: 0x4d3bdb4
        private void OnClick()
        {
            ChackBoxItem.enabled = !ChackBoxItem.enabled;
        }

        // PORTED_RVA: 0x4d3bde8
        protected override void OnConfirmButtonClick()
        {
            OnConfirm?.Invoke(ChackBoxItem.enabled);
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x4d3be3c
        protected override void OnBackgroundButtonClick()
        {
        }

        // PORTED_RVA: 0x4d3be40
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x4d3be44
        public override void Dispose()
        {
            CheckBox.onClick.RemoveListener(OnClick);
            OnConfirm = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4d3bef0
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4d3bf84
        public SystemRequirementsDialogController()
        {
        }
    }
}
