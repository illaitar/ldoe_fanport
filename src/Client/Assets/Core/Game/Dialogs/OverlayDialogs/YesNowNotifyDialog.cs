// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.YesNowNotifyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class YesNowNotifyDialog : OkNotifyDialog
    {
        [Space]
        public Button CancelButton;

        // PORTED_RVA: 0x4f125b0
        protected override void OnInit()
        {
            base.OnInit();
            if (CancelButton != null)
            {
                CancelButton.onClick.AddListener(OnCancelClick);
            }
        }

        // PORTED_RVA: 0x4f12c84
        protected virtual void OnCancelClick()
        {
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
            }

            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f1faa8
        protected override void OnNativeReturn()
        {
            OnCancelClick();
        }

        // PORTED_RVA: 0x4f16ee8
        public override void Dispose()
        {
            if (CancelButton != null)
            {
                CancelButton.onClick.RemoveListener(OnCancelClick);
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x4f12d38
        public YesNowNotifyDialog()
        {
        }
    }
}
