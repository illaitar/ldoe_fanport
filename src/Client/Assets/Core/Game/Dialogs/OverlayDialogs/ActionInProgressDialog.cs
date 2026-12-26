// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ActionInProgressDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class ActionInProgressDialog : ModalDialogController
    {
        private Awaiter<(bool, object)> _showAwaiter = new Awaiter<(bool, object)>();

        // PORTED_RVA: 0x4f0c074
        protected override void OnShow()
        {
            _showAwaiter = new Awaiter<(bool, object)>();
        }

        // PORTED_RVA: 0x4f0c0f0
        protected override void OnConfirmButtonClick()
        {
        }

        // PORTED_RVA: 0x4f0c0f4
        protected override void OnBackgroundButtonClick()
        {
        }

        // PORTED_RVA: 0x4f0c0f8
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x4f0c0fc
        protected override void OnHidden()
        {
            _showAwaiter.Complete((true, Unit.unit));
        }

        // PORTED_RVA: 0x4f0c1c4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return _showAwaiter;
        }

        // PORTED_RVA: 0x4f0c1cc
        public ActionInProgressDialog()
        {
        }
    }
}
