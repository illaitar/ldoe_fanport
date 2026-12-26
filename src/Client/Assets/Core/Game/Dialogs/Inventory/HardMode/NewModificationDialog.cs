// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.NewModificationDialog
namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class NewModificationDialog : global::Assets.Core.Game.Dialogs.OverlayDialogs.OkNotifyDialog
    {
        public global::TMPro.CustomText CaptionLabel;
        public global::TMPro.CustomText DescriptionLabel;
        public global::UnityEngine.UI.Image Icon;

        // PORTED_RVA: 0x50c4fd4
        public void Setup(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.HardMode.BunkerHardReputationRewardViewDescription viewDescription)
        {
            CaptionLabel.text = global::I2.Loc.LocalizationManager.GetTranslation(viewDescription.Caption);
            DescriptionLabel.text = global::I2.Loc.LocalizationManager.GetTranslation(viewDescription.Description);
            Icon.sprite = manager.LoadManager.GetSprite(viewDescription.RewardIcon);
            Icon.SetNativeSize();
        }

        // PORTED_RVA: 0x50c510c
        public NewModificationDialog()
        {
        }
    }
}
