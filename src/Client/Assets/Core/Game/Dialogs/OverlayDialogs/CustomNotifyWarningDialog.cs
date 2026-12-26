// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.CustomNotifyWarningDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class CustomNotifyWarningDialog : global::Assets.Core.Game.Dialogs.OverlayDialogs.CustomNotifyDialog
    {
        public global::TMPro.CustomText Warning;
        public global::UnityEngine.RectTransform Panel;

        // PORTED_RVA: 0x4f0e55c
        public override void Setup(string viewId)
        {
            base.Setup(viewId);
            global::Assets.Core.Models.Content.ContentView contentView = _manager.References.ContentViews[viewId];
            Warning.text = global::I2.Loc.LocalizationManager.GetTermTranslation(global::Extensions.RawNodeExtension.GetString(contentView.ParamsNode, "warning", string.Empty), true, 0, true, false, null, null, true);
        }

        // PORTED_RVA: 0x4f0e688
        protected override void OnShow()
        {
            base.OnShow();
            global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(Panel);
        }

        // PORTED_RVA: 0x4f0e6f0
        public CustomNotifyWarningDialog()
        {
        }
    }
}
