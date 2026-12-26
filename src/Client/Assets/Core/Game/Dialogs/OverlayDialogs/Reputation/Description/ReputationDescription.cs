// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description.ReputationDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Client.Models.Users.EventModel;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description
{
    public sealed class ReputationDescription : EventModelDescription
    {
        // PORTED_RVA: 0x4f6ba6c
        public int MaxLevel => RegularRewards.Count;

        // PORTED_RVA: 0x4f6bb0c
        public string ReputationExperienceResource { get; }

        // PORTED_RVA: 0x4f6bb14
        public string TitleTerm { get; }

        // PORTED_RVA: 0x4f6bb1c
        public string NextBestRewardCaptionTerm { get; }

        // PORTED_RVA: 0x4f6bb24
        public string LevelCaptionTerm { get; }

        // PORTED_RVA: 0x4f6bb2c
        public string TitleIcon { get; }

        // PORTED_RVA: 0x4f6bb34
        public string PortraitIcon { get; }

        // PORTED_RVA: 0x4f6bb3c
        public string BackgroundIcon { get; }

        // PORTED_RVA: 0x4f6bb44
        public IDictionary<int, ReputationRegularRewardDescription> RegularRewards { get; }

        // PORTED_RVA: 0x4f6bb4c
        public IDictionary<int, ReputationSpecialRewardDescription> SpecialRewards { get; }

        // PORTED_RVA: 0x4f6bb54
        public IDictionary<int, ReputationBestRewardDescription> BestRewards { get; }

        // PORTED_RVA: 0x4f6bb5c
        public ReputationInfiniteRewardDescription InfiniteReward { get; }

        // PORTED_RVA: 0x4f6bb64
        public ILabel RegularCommentLabel { get; }

        // PORTED_RVA: 0x4f6bb6c
        public ILabel NotEnoughReputationLabel { get; }

        // PORTED_RVA: 0x4f6bb74
        public string ClaimAllTerm { get; }

        // PORTED_RVA: 0x4f6bb7c
        public string GetRewardsDialogTitleTerm { get; }

        // PORTED_RVA: 0x4f6bb84
        public ReputationPremiumVariantDescription InitialPremiumVariant { get; }

        // PORTED_RVA: 0x4f6bb8c
        public ReputationPremiumVariantDescription UnlockedPremiumVariant { get; }

        // PORTED_RVA: 0x4f6bb94
        public ReputationLastCallDescription LastCall { get; }

        // PORTED_RVA: 0x4f6bb9c
        public float ExperienceAnimationDuration { get; }

        // PORTED_RVA: 0x4f6bba4
        public float BestRewardAnimationDuration { get; }

        // PORTED_RVA: 0x4f6bbac
        public string ReputationExperienceKey { get; }

        // PORTED_RVA: 0x4f6bbb4
        public bool FirstRewardIsFree { get; }

        // PORTED_RVA: 0x4f6bbbc
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x4f6bbc4
        public string TutorialAnalyticsAction { get; }

        // PORTED_RVA: 0x4f6bbcc
        public string ClaimAnalyticsAction { get; }

        // PORTED_RVA: 0x4f6bbd4
        public bool SendLevelUpAnalytics { get; }

        // PORTED_RVA: 0x4f6bbdc
        public bool TutorialDialogButtonActive { get; }

        // PORTED_RVA: 0x4f6bbe4
        public string TutorialDialogContentView { get; }

        // PORTED_RVA: 0x4f6bbec
        public bool HasRegularPremiumRewards { get; }

        // PORTED_RVA: 0x4f6bbf4
        public bool AutoResetPremium { get; }

        // PORTED_RVA: 0x4f6bbfc
        public bool SendUnclaimedRewardsToInboxOnReset { get; }

        // PORTED_RVA: 0x4f6bc04
        public string PremiumPurchasedTerm { get; }

        // PORTED_RVA: 0x4f6bc0c
        public string AdsRewardAdUnit { get; }

        // PORTED_RVA: 0x4f6bc14
        public PaymentDescription AdsRewardPayment { get; }

        // PORTED_RVA: 0x4f6bc1c
        public int AdsRewardDailyLimit { get; }

        // PORTED_RVA: 0x4f6bc24
        public ReputationDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ReputationExperienceResource = descrNode.GetString("reputation_experience_resource", string.Empty);
            TitleTerm = descrNode.GetString("title_term", string.Empty);
            LevelCaptionTerm = descrNode.GetString("level_caption_term", "ui_inventory_character_lvl");
            NextBestRewardCaptionTerm = descrNode.GetString("next_best_reward_caption_term", "ui_inventory_reputation_label");
            TitleIcon = descrNode.GetString("title_icon", string.Empty);
            PortraitIcon = descrNode.GetString("portrait_icon", string.Empty);
            BackgroundIcon = descrNode.GetString("background_icon", string.Empty);
            RegularRewards = new Dictionary<int, ReputationRegularRewardDescription>();
            SpecialRewards = new Dictionary<int, ReputationSpecialRewardDescription>();
            BestRewards = new Dictionary<int, ReputationBestRewardDescription>();
            InfiniteReward = new ReputationInfiniteRewardDescription(descrNode.GetNode("infinite_reward"));
            RegularCommentLabel = BuildTypedDescription<ILabel>(descrNode.GetValue<object>("regular_comment_label"));
            NotEnoughReputationLabel = BuildTypedDescription<ILabel>(descrNode.GetValue<object>("not_enough_reputation_label"));
            ClaimAllTerm = descrNode.GetString("claim_all_term", string.Empty);
            GetRewardsDialogTitleTerm = descrNode.GetString("get_rewards_dialog_title_term", string.Empty);
            (InitialPremiumVariant, UnlockedPremiumVariant) = TryGetPremiumVariants(id, descrNode);
            LastCall = descrNode.ContainsKey("last_call") ? new ReputationLastCallDescription(descrNode.GetNode("last_call")) : null;
            ExperienceAnimationDuration = descrNode.GetFloat("experience_animation_duration", 1f);
            BestRewardAnimationDuration = descrNode.GetFloat("best_reward_animation_duration", 1f);
            ReputationExperienceKey = descrNode.GetString("reputation_experience_key", string.Empty);
            FirstRewardIsFree = descrNode.GetBool("first_reward_is_free", true);
            AnalyticsCategory = descrNode.GetString("analytics_category", "reputation_dialog");
            TutorialAnalyticsAction = descrNode.GetString("tutorial_analytics_action", "window_open");
            ClaimAnalyticsAction = descrNode.GetString("claim_analytics_action", "reputation");
            SendLevelUpAnalytics = descrNode.GetBool("send_level_up_analytics", false);
            TutorialDialogButtonActive = descrNode.GetBool("tutorial_dialog_button_active", false);
            TutorialDialogContentView = descrNode.GetString("tutorial_dialog_content_view", string.Empty);
            AutoResetPremium = descrNode.GetBool("auto_reset_premium", true);
            SendUnclaimedRewardsToInboxOnReset = descrNode.GetBool("send_unclaimed_rewards_to_inbox_on_reset", false);
            PremiumPurchasedTerm = descrNode.GetString("premium_purchased_term", "calendar_contract_got_premium_window_name");
            AdsRewardAdUnit = descrNode.GetString("ads_reward_ad_unit", string.Empty);
            AdsRewardPayment = descrNode.ContainsKey("ads_reward_payment")
                ? BuildTypedDescription<PaymentDescription>(descrNode.GetNode("ads_reward_payment"))
                : null;
            AdsRewardDailyLimit = descrNode.GetInt("ads_reward_daily_limit", 0);

            foreach (KeyValuePair<string, object> pair in descrNode.TryGetNode("regular_rewards"))
            {
                ReputationRegularRewardDescription reward = new ReputationRegularRewardDescription(pair.Value as IDictionary<string, object>);
                RegularRewards.Add(Convert.ToInt32(pair.Key), reward);
            }

            HasRegularPremiumRewards = RegularRewards.Values.Any(reward => reward.IsPremium);

            foreach (KeyValuePair<string, object> pair in descrNode.TryGetNode("special_rewards"))
            {
                ReputationSpecialRewardDescription reward = new ReputationSpecialRewardDescription(pair.Value as IDictionary<string, object>);
                SpecialRewards.Add(Convert.ToInt32(pair.Key), reward);
            }

            foreach (IDictionary<string, object> node in descrNode.GetNodeList("best_rewards"))
            {
                ReputationBestRewardDescription bestReward = new ReputationBestRewardDescription(node);
                BestRewards.Add(bestReward.Level, bestReward);
            }
        }

        // PORTED_RVA: 0x4f6d2fc
        private static ValueTuple<ReputationPremiumVariantDescription, ReputationPremiumVariantDescription> TryGetPremiumVariants(string id, IDictionary<string, object> descrNode)
        {
            if (descrNode.IsNode("premium_variants"))
            {
                IDictionary<string, object> node = descrNode.GetNode("premium_variants");
                if (node.ContainsKey("initial"))
                {
                    ReputationPremiumVariantDescription initial = new ReputationPremiumVariantDescription(id, node.GetNode("initial"));
                    ReputationPremiumVariantDescription unlocked = node.ContainsKey("unlocked_premium")
                        ? new ReputationPremiumVariantDescription(id, node.GetNode("unlocked_premium"))
                        : null;
                    return (initial, unlocked);
                }
            }

            return (null, null);
        }

        // PORTED_RVA: 0x4f6dbbc
        public override IEventModel CreateModel(EventModelContext context, IDictionary<string, object> initNode)
        {
            return new ReputationModel(context, initNode, this);
        }
    }
}
