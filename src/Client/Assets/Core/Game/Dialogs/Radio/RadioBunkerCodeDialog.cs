// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioBunkerCodeDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs;
using I2.Loc;
using TMPro;

namespace Assets.Core.Game.Dialogs.Radio
{
    public class RadioBunkerCodeDialog : OkNotifyDialog
    {
        public CustomText HeaderText;
        public CustomText MessageText;
        public CustomText CodeText;
        private string _code;
        private string _headerText;
        private string _bodyText;

        // PORTED_RVA: 0x4ec94d4
        public void SetCode(string headerTerm, string bodyTerm, string code)
        {
            _code = code;
            _headerText = LocalizationManager.GetTermTranslation(headerTerm, true);
            _bodyText = LocalizationManager.GetTermTranslation(bodyTerm, true);
        }

        // PORTED_RVA: 0x4ec95c4
        protected override void OnShow()
        {
            base.OnShow();
            HeaderText.text = _headerText;
            MessageText.text = _bodyText;
            CodeText.text = _code;
        }

        // PORTED_RVA: 0x4ec9618
        public RadioBunkerCodeDialog()
        {
        }
    }
}
