// PORTED_CLASS: Assets.Core.Game.Dialogs.CloseAppDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class CloseAppDialogController : ModalDialogController
    {
        [Space]
        public Button CancelButton;

        // PORTED_RVA: 0x4d22a0c
        protected override void OnInit()
        {
            CancelButton.onClick.AddListener(OnBackButtonClick);
        }

        // PORTED_RVA: 0x4d22aa0
        private void OnBackButtonClick()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4d22ad8
        protected override void OnBackgroundButtonClick()
        {
            PlayClickSound();
            Hide();
        }

        // PORTED_RVA: 0x4d22b40
        protected override void OnConfirmButtonClick()
        {
            CallBackgroundButtonClick();
            _manager.CallApplicationQuit();
        }

        // PORTED_RVA: 0x4d22b7c
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4d22b98
        public override void Dispose()
        {
            CancelButton.onClick.RemoveListener(OnBackButtonClick);
            base.Dispose();
        }

        // PORTED_RVA: 0x4d22f24
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4d22fb8
        public CloseAppDialogController()
        {
        }
    }
}
