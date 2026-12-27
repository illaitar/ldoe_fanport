// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Crossbreeding.CrossbreedingCatsDescription
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Cats.Playpen;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Cats.Crossbreeding
{
    public class CrossbreedingCatsDescription : Description
    {
        // PORTED_RVA: 0x528f59c, 0x528f5a4
        public string ExperienceTerm { get; private set; }

        // PORTED_RVA: 0x528f5ac, 0x528f5b4
        public string RandomRewardTooltipHeader { get; private set; }

        // PORTED_RVA: 0x528f5bc, 0x528f5c4
        public string RandomRewardTooltipBody { get; private set; }

        // PORTED_RVA: 0x528f5cc, 0x528f5d4
        public string CrossbreedingHeaderHint { get; private set; }

        // PORTED_RVA: 0x528f5dc, 0x528f5e4
        public string CrossbreedingHeaderHintNotSelectedSubstring { get; private set; }

        // PORTED_RVA: 0x528f5ec, 0x528f5f4
        public string CrossbreedingHeaderHintMaleSubstring { get; private set; }

        // PORTED_RVA: 0x528f5fc, 0x528f604
        public string CrossbreedingHeaderHintFemaleSubstring { get; private set; }

        // PORTED_RVA: 0x528f60c, 0x528f614
        public string CurtainPanelChooseMaleHeaderTerm { get; private set; }

        // PORTED_RVA: 0x528f61c, 0x528f624
        public string CurtainPanelChooseFemaleHeaderTerm { get; private set; }

        // PORTED_RVA: 0x528f62c, 0x528f634
        public string ConfirmDialogHeaderTerm { get; private set; }

        // PORTED_RVA: 0x528f63c, 0x528f644
        public string RewardsInfoDialogView { get; private set; }

        // PORTED_RVA: 0x528f64c, 0x528f654
        public string ShopCategory { get; private set; }

        // PORTED_RVA: 0x528f65c, 0x528f664
        public string ChooseCatTerm { get; private set; }

        // PORTED_RVA: 0x528f66c, 0x528f674
        public string TutorialId { get; private set; }

        // PORTED_RVA: 0x528f67c
        public CatsSortRuleDescription CatCurtainPanelSortRule { get; }

        // PORTED_RVA: 0x528f684
        public CrossbreedingCatsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            ExperienceTerm = descrNode.GetString("experience_term", "");
            RandomRewardTooltipHeader = descrNode.GetString("random_reward_tooltip_header", "");
            RandomRewardTooltipBody = descrNode.GetString("random_reward_tooltip_body", "");
            CrossbreedingHeaderHint = descrNode.GetString("crossbreeding_header_hint", "");
            CrossbreedingHeaderHintNotSelectedSubstring = descrNode.GetString("crossbreeding_header_hint_not_selected_substring", "");
            CrossbreedingHeaderHintMaleSubstring = descrNode.GetString("crossbreeding_header_hint_male_substring", "");
            CrossbreedingHeaderHintFemaleSubstring = descrNode.GetString("crossbreeding_header_hint_female_substring", "");
            CurtainPanelChooseMaleHeaderTerm = descrNode.GetString("curtain_panel_choose_male_header_term", "");
            CurtainPanelChooseFemaleHeaderTerm = descrNode.GetString("curtain_panel_choose_female_header_term", "");
            ConfirmDialogHeaderTerm = descrNode.GetString("confirm_dialog_header_term", "");
            RewardsInfoDialogView = descrNode.GetString("rewards_info_dialog_view", "");
            ShopCategory = descrNode.GetString("shop_category", "");
            ChooseCatTerm = descrNode.GetString("choose_cat_term", "");
            TutorialId = descrNode.GetString("tutorial_id", "");
            CatCurtainPanelSortRule = new CatsSortRuleDescription(descrNode.GetNode("cat_curtain_panel_sort_rule"));
        }
    }
}
