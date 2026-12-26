// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EmergenceDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class EmergenceDialog : global::Assets.Core.Game.Dialogs.OverlayDialogs.EmergenceDialogBase
    {
        // PORTED_RVA: 0x4f0eb20
        protected override void InitContent(global::Assets.Core.Models.Content.ContentView contentView)
        {
            base.InitContent(contentView);
            Description.text = global::I2.Loc.LocalizationManager.GetTermTranslation(_view.Description, true, 0, true, false, null, null, true);
            Image.sprite = _manager.LoadManager.GetSprite(_view.Sprite);
        }

        // PORTED_RVA: 0x4f0ec10
        public EmergenceDialog()
        {
        }
    }
}
