// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ForceShowMessageNotifyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class ForceShowMessageNotifyDialog : ShowMessageNotifyDialog
    {
        // PORTED_RVA: 0x4f10444
        public void ForceHide()
        {
            bool prevFastClose = IsFastClose;
            IsFastClose = true;
            Hide();
            IsFastClose = prevFastClose;
        }

        // PORTED_RVA: 0x4f10474
        public ForceShowMessageNotifyDialog()
        {
        }
    }
}
