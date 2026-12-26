// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.CustomButtonShowMessageNotifyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class CustomButtonShowMessageNotifyDialog : global::Assets.Core.Game.Dialogs.OverlayDialogs.ShowMessageNotifyDialog
    {
        public global::TMPro.CustomText Button;
        private string _button;

        // PORTED_RVA: 0x4f0e040
        public void SetButtonTerm(string term)
        {
            _button = global::I2.Loc.LocalizationManager.GetTermTranslation(term, true, 0, true, false, null, null, true);
        }

        // PORTED_RVA: 0x4f0e0d8
        protected override void OnShow()
        {
            base.OnShow();
            Button.text = _button;
        }

        // PORTED_RVA: 0x4f0e104
        protected override void OnHidden()
        {
            base.OnHidden();
            Button.text = string.Empty;
        }

        // PORTED_RVA: 0x4f0e140
        public override void Dispose()
        {
            base.Dispose();
            Button.Release();
        }

        // PORTED_RVA: 0x4f0e168
        public CustomButtonShowMessageNotifyDialog()
        {
            _button = string.Empty;
        }
    }
}
