// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.CatsListDialogDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Cats.Playpen
{
    public class CatsListDialogDescription : Description
    {
        // PORTED_RVA: 0x5287298, 0x52872a0
        public string CatsListItemPrefab { get; private set; }

        // PORTED_RVA: 0x52872a8, 0x52872b0
        public string RandomRewardTooltipHeader { get; private set; }

        // PORTED_RVA: 0x52872b8, 0x52872c0
        public string RandomRewardTooltipBody { get; private set; }

        // PORTED_RVA: 0x52872c8, 0x52872d0
        public string CatSkipPriceId { get; private set; }

        // PORTED_RVA: 0x52872d8, 0x52872e0
        public string CatSkipByAdsActionId { get; private set; }

        // PORTED_RVA: 0x52872e8, 0x52872f0
        public string ExperienceTerm { get; private set; }

        // PORTED_RVA: 0x52872f8, 0x5287300
        public string CatsCountTerm { get; private set; }

        // PORTED_RVA: 0x5287308, 0x5287310
        public ConfirmRemoveCatOptionsDescription ConfirmRemoveCatOptions { get; private set; }

        // PORTED_RVA: 0x5287318
        public IList<CatsSortRuleDescription> CatsSortRules { get; }

        // PORTED_RVA: 0x5287320, 0x5287328
        public string RewardsInfoDialogView { get; private set; }

        // PORTED_RVA: 0x5287330, 0x5287338
        public string ShopCategory { get; private set; }

        // PORTED_RVA: 0x5287340, 0x5287348
        public string SyncResource { get; private set; }

        // PORTED_RVA: 0x528525c, 0x52874c4
        public CatsListDialogDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            CatsListItemPrefab = descrNode.GetString("cats_list_item_prefab", "");
            RandomRewardTooltipHeader = descrNode.GetString("random_reward_tooltip_header", "");
            RandomRewardTooltipBody = descrNode.GetString("random_reward_tooltip_body", "");
            CatSkipPriceId = descrNode.GetString("cat_skip_price_id", "");
            CatSkipByAdsActionId = descrNode.GetString("cat_skip_by_ads_action_id", "");
            ExperienceTerm = descrNode.GetString("experience_term", "");
            CatsCountTerm = descrNode.GetString("cats_count_term", "");
            ConfirmRemoveCatOptions = new ConfirmRemoveCatOptionsDescription(descrNode.GetNode("confirm_remove_cat_options"));
            CatsSortRules = CreateDescriptionList(descrNode.GetNodeList("cats_sort_rules"), node => new CatsSortRuleDescription(node));
            RewardsInfoDialogView = descrNode.GetString("rewards_info_dialog_view", "");
            ShopCategory = descrNode.GetString("shop_category", "");
            SyncResource = descrNode.GetString("sync_resource", "");
        }
    }
}
