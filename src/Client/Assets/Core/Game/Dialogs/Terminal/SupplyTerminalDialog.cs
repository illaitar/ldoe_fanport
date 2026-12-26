// PORTED_CLASS: Assets.Core.Game.Dialogs.Terminal.SupplyTerminalDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.Cleanliness;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Content;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Terminal
{
    public class SupplyTerminalDialog : ConfirmCleanlinessDialog
    {
        public Image ResourseIcon;
        public CustomText Title;
        public CustomText Text1;
        public CustomText Text2;

        // PORTED_RVA: 0x4dd4c00
        public override void SetAmount(CharacterModel character, IActionDescription actionDescription, string stackId)
        {
            ResourseIcon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[stackId].Sprite);
            base.SetAmount(character, actionDescription, stackId);
            ContentView contentView = _manager.References.ContentViews[actionDescription.Id];
            Title.text = LocalizationManager.GetTermTranslation(contentView.ParamsNode.GetString("title", string.Empty));
            Text1.text = LocalizationManager.GetTermTranslation(contentView.ParamsNode.GetString("description_1", string.Empty));
            Text2.text = LocalizationManager.GetTermTranslation(contentView.ParamsNode.GetString("description_2", string.Empty));
        }

        // PORTED_RVA: 0x4dd4f00
        public SupplyTerminalDialog()
        {
        }
    }
}
