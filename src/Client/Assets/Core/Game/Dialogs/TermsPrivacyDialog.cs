// PORTED_CLASS: Assets.Core.Game.Dialogs.TermsPrivacyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class TermsPrivacyDialog : ModalDialogController
    {
        [Space]
        public Button TermsButton;
        public Button PrivacyButton;
        public Button GoogleCmpButton;
        private string _termsURL;
        private string _privacyURL;

        // PORTED_RVA: 0x4d3bf8c
        protected override void OnInit()
        {
            TermsButton.onClick.AddListener(OnTermsClick);
            PrivacyButton.onClick.AddListener(OnPrivacyClick);
            GoogleCmpButton.onClick.AddListener(OnCmpClick);
            var licenseNode = _manager.BaseRawData.GetNode("license").GetNode(Platform.CurrentName);
            _termsURL = licenseNode.GetString("url", string.Empty);
            _privacyURL = licenseNode.GetString("privacy_url", string.Empty);
            base.OnInit();
        }

        // PORTED_RVA: 0x4d3c1d0
        private void OnTermsClick()
        {
            Application.OpenURL(_termsURL);
        }

        // PORTED_RVA: 0x4d3c22c
        private void OnPrivacyClick()
        {
            Application.OpenURL(_privacyURL);
        }

        // PORTED_RVA: 0x4d3c288
        protected override void OnShow()
        {
            GameObject go = GoogleCmpButton.gameObject;
            bool available = _manager.AnalyticsManager.CheckCmpFormAvailability();
            if (go.activeSelf != available)
            {
                go.SetActive(available);
            }
        }

        // PORTED_RVA: 0x4d3c2d8
        private void OnCmpClick()
        {
            _manager.AnalyticsManager.CmpController.ReOpenCMPForm();
        }

        // PORTED_RVA: 0x4d3c2fc
        protected override void OnNativeReturn()
        {
            if (!Blocked)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4d3c304
        public override void Dispose()
        {
            TermsButton.onClick.RemoveListener(OnTermsClick);
            PrivacyButton.onClick.RemoveListener(OnPrivacyClick);
            GoogleCmpButton.onClick.RemoveListener(OnCmpClick);
            base.Dispose();
        }

        // PORTED_RVA: 0x4d3c448
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4d3c4dc
        public TermsPrivacyDialog()
        {
        }
    }
}
