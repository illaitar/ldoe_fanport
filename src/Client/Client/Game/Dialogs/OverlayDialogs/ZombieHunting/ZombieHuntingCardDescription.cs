// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.ZombieHunting.ZombieHuntingCardDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Client.Game.Dialogs.OverlayDialogs.ZombieHunting
{
    public class ZombieHuntingCardDescription : Description
    {
        // PORTED_RVA: 0x5121a00
        public string ImageId { get; }

        // PORTED_RVA: 0x5121a08
        public string TitleTerm { get; }

        // PORTED_RVA: 0x5121a10
        public string ShopPackId { get; }

        // PORTED_RVA: 0x5121a18
        public ZombieHuntingSpecialRewardViewDescription SpecialRewardView { get; }

        // PORTED_RVA: 0x5121a20
        public string AllRewardsTitleTerm { get; }

        // PORTED_RVA: 0x5121a28
        public string AllRewardsDescriptionTerm { get; }

        // PORTED_RVA: 0x5121a30
        public HashSet<string> CurrencyIds { get; }

        // PORTED_RVA: 0x5121a38
        public string ClaimedRewardsTitleTerm { get; }

        // PORTED_RVA: 0x5121a40
        public string ClaimedRewardsFirstBlockTerm { get; }

        // PORTED_RVA: 0x5121a48
        public string ClaimedRewardsNotifyTerm { get; }

        // PORTED_RVA: 0x5121a50
        public string CurrencyShopPackId { get; }

        // PORTED_RVA: 0x5121a58
        // PORTED_RVA: 0x5121a60
        public string AnalyticsLabel { get; private set; }

        // PORTED_RVA: 0x5121a68
        public ZombieHuntingCardDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ImageId = descrNode.GetString("image_id", "");
            TitleTerm = descrNode.GetString("title_term", "");
            ShopPackId = descrNode.GetString("shop_pack_id", "");
            SpecialRewardView = new ZombieHuntingSpecialRewardViewDescription(string.Empty, descrNode.GetNode("special_reward_view"));
            AllRewardsTitleTerm = descrNode.GetString("all_rewards_title_term", "");
            AllRewardsDescriptionTerm = descrNode.GetString("all_rewards_description_term", "");
            CurrencyIds = descrNode.GetHashSetString("currency_ids");
            ClaimedRewardsTitleTerm = descrNode.GetString("claimed_rewards_title_term", "");
            ClaimedRewardsFirstBlockTerm = descrNode.GetString("claimed_rewards_first_block_term", "");
            ClaimedRewardsNotifyTerm = descrNode.GetString("claimed_rewards_notify_term", "");
            CurrencyShopPackId = descrNode.GetString("currency_shop_pack_id", "");
            AnalyticsLabel = descrNode.GetString("analytics_label", "");
        }
    }
}
