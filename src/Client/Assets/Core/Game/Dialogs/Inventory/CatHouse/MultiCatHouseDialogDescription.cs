// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.MultiCatHouseDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Cats.Playpen;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class MultiCatHouseDialogDescription : Description
    {
        // PORTED_RVA: 0x5170ac4
        // PORTED_RVA: 0x5170acc
        public string ExperienceTerm { get; private set; }

        // PORTED_RVA: 0x5170ad4
        // PORTED_RVA: 0x5170adc
        public string RandomRewardTooltipHeader { get; private set; }

        // PORTED_RVA: 0x5170ae4
        // PORTED_RVA: 0x5170aec
        public string RandomRewardTooltipBody { get; private set; }

        // PORTED_RVA: 0x5170af4
        // PORTED_RVA: 0x5170afc
        public string ChooseCatTerm { get; private set; }

        // PORTED_RVA: 0x5170b04
        // PORTED_RVA: 0x5170b0c
        public string CurtainPanelHeaderTerm { get; private set; }

        // PORTED_RVA: 0x5170b14
        // PORTED_RVA: 0x5170b1c
        public string ConfirmDialogHeader { get; private set; }

        // PORTED_RVA: 0x5170b24
        // PORTED_RVA: 0x5170b2c
        public string ConfirmDialogDescription { get; private set; }

        // PORTED_RVA: 0x5170b34
        // PORTED_RVA: 0x5170b3c
        public string ConfirmDialogConfirmButton { get; private set; }

        // PORTED_RVA: 0x5170b44
        // PORTED_RVA: 0x5170b4c
        public string NotificationNoCats { get; private set; }

        // PORTED_RVA: 0x5170b54
        // PORTED_RVA: 0x5170b5c
        public string NotificationUpgrade { get; private set; }

        // PORTED_RVA: 0x5170b64
        // PORTED_RVA: 0x5170b6c
        public string NotificationTakeReward { get; private set; }

        // PORTED_RVA: 0x5170b74
        // PORTED_RVA: 0x5170b7c
        public string NotificationInventoryFull { get; private set; }

        // PORTED_RVA: 0x5170b84
        public CatsSortRuleDescription CatCurtainPanelSortRule { get; }

        // PORTED_RVA: 0x516d12c
        public MultiCatHouseDialogDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            ExperienceTerm = descrNode.GetString("experience_term", string.Empty);
            RandomRewardTooltipHeader = descrNode.GetString("random_reward_tooltip_header", string.Empty);
            RandomRewardTooltipBody = descrNode.GetString("random_reward_tooltip_body", string.Empty);
            ChooseCatTerm = descrNode.GetString("choose_cat_term", string.Empty);
            CurtainPanelHeaderTerm = descrNode.GetString("curtain_panel_header_term", string.Empty);
            ConfirmDialogHeader = descrNode.GetString("confirm_dialog_header", string.Empty);
            ConfirmDialogDescription = descrNode.GetString("confirm_dialog_description", string.Empty);
            ConfirmDialogConfirmButton = descrNode.GetString("confirm_dialog_confirm_button", string.Empty);
            NotificationNoCats = descrNode.GetString("notification_no_cats", string.Empty);
            NotificationUpgrade = descrNode.GetString("notification_upgrade", string.Empty);
            NotificationTakeReward = descrNode.GetString("notification_take_reward", string.Empty);
            NotificationInventoryFull = descrNode.GetString("notification_inventory_full", string.Empty);
            CatCurtainPanelSortRule = new CatsSortRuleDescription(descrNode.GetNode("cat_curtain_panel_sort_rule"));
        }
    }
}
