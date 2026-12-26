// PORTED_CLASS: Assets.Core.Game.Dialogs.SB2420Dialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;

namespace Assets.Core.Game.Dialogs
{
    public class SB2420Dialog : ModalDialogController
    {
        public CustomText CaptionLabel;
        public CustomText DescriptionLabel;
        public CustomText ConfirmLabel;
        public CustomText ErrorLabel;

        // PORTED_RVA: 0x4d30004
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x4d30008
        protected override void OnConfirmButtonClick()
        {
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x4d30028
        protected override void OnBackgroundButtonClick()
        {
        }

        // PORTED_RVA: 0x4d3002c
        public void Setup(string caption, string description, string confirm, string error)
        {
            CaptionLabel.text = LocalizationManager.GetTermTranslation(caption);
            DescriptionLabel.text = LocalizationManager.GetTermTranslation(description);
            ConfirmLabel.text = LocalizationManager.GetTermTranslation(confirm);
            ErrorLabel.text = error;
        }

        // PORTED_RVA: 0x4d30178
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4d3020c
        public SB2420Dialog()
        {
        }
    }
}
