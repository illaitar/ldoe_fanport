// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.NotifyAndQuitDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class NotifyAndQuitDialog : ModalDialogController
    {
        [SerializeField]
        private Localize _header;
        [SerializeField]
        private Localize _text;
        [SerializeField]
        private CustomText _errorCode;

        // PORTED_RVA: 0x4f14298
        public void SetHeader(string term)
        {
            _header.Term = term;
        }

        // PORTED_RVA: 0x4f142b0
        public void SetText(string term)
        {
            _text.Term = term;
        }

        // PORTED_RVA: 0x4f142c8
        public void SetError(string error)
        {
            _errorCode.text = error;
        }

        // PORTED_RVA: 0x4f142e0
        protected override void OnConfirmButtonClick()
        {
            _manager.CallApplicationQuit();
        }

        // PORTED_RVA: 0x4f142f8
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x4f142fc
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f14390
        public NotifyAndQuitDialog()
        {
        }
    }
}
