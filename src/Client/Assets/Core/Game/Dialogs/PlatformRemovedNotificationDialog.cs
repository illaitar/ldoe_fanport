// PORTED_CLASS: Assets.Core.Game.Dialogs.PlatformRemovedNotificationDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class PlatformRemovedNotificationDialog : ModalDialogController
    {
        [SerializeField]
        private Button _copyUidButton;
        [SerializeField]
        private Button _redirectButton;
        [SerializeField]
        private AlphaAnimation _uidCopiedAnimation;
        [SerializeField]
        private string _redirectUrl;

        // PORTED_RVA: 0x4d2e9c4
        protected override void OnInit()
        {
            _copyUidButton.onClick.AddListener(OnCopyUidClick);
            _redirectButton.onClick.AddListener(OnRedirectClick);
        }

        // PORTED_RVA: 0x4d2eaac
        protected override void OnShow()
        {
            _copyUidButton.interactable = !string.IsNullOrEmpty(GetParam("uid", string.Empty));
        }

        // PORTED_RVA: 0x4d2eb50
        private void OnRedirectClick()
        {
            Application.OpenURL(_redirectUrl);
        }

        // PORTED_RVA: 0x4d2ebac
        private void OnCopyUidClick()
        {
            CopyUid();
            PlayAlphaAnimation();
        }

        // PORTED_RVA: 0x4d2ebc4
        private void CopyUid()
        {
            UniClipboard.SetText(GetParam("uid", string.Empty));
        }

        // PORTED_RVA: 0x4d2ec48
        private void PlayAlphaAnimation()
        {
            _uidCopiedAnimation.From = 0f;
            _uidCopiedAnimation.To = 1f;
            _uidCopiedAnimation.Play();
        }

        // PORTED_RVA: 0x4d2ec78
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x4d2ec7c
        protected override void OnBackgroundButtonClick()
        {
        }

        // PORTED_RVA: 0x4d2ec80
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4d2ed14
        public PlatformRemovedNotificationDialog()
        {
        }
    }
}
