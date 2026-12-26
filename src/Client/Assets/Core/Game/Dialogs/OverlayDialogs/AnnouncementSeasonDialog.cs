// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.AnnouncementSeasonDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Content;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class AnnouncementSeasonDialog : EmergenceDialogBase
    {
        [Space]
        public CustomText Header;

        // PORTED_RVA: 0x4f0c254
        protected override void InitContent(ContentView contentView)
        {
            base.InitContent(contentView);
            Description.text = LocalizationManager.GetTermTranslation(_view.Description, true);
            Image.sprite = _manager.LoadManager.GetSprite(_view.Sprite);
            Header.text = LocalizationManager.GetTermTranslation(contentView.ParamsNode.GetString("caption", string.Empty), true);
        }

        // PORTED_RVA: 0x4f0c4ac
        public AnnouncementSeasonDialog()
        {
        }
    }
}
