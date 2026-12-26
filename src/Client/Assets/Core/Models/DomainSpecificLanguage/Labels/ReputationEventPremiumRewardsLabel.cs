// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.ReputationEventPremiumRewardsLabel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class ReputationEventPremiumRewardsLabel : ILabel
    {
        // PORTED_RVA: 0x4672bf8
        public string ReputationId { get; }

        // PORTED_RVA: 0x4672c00
        public string GetRewardsNowTerm { get; }

        // PORTED_RVA: 0x4672c08
        public string GetRewardsLaterTerm { get; }

        // PORTED_RVA: 0x4672c10
        public int ForwardLevelOffset { get; }

        // PORTED_RVA: 0x4672c18
        public ReputationModel.PremiumRewardSelector RewardSelector { get; }

        // PORTED_RVA: 0x4672c20
        public ReputationEventPremiumRewardsLabel(IDictionary<string, object> descrNode)
        {
            ReputationId = descrNode.GetString("reputation_id");
            GetRewardsNowTerm = descrNode.GetString("get_rewards_now_term");
            GetRewardsLaterTerm = descrNode.GetString("get_rewards_later_term");
            ForwardLevelOffset = descrNode.GetInt("forward_level_offset", 0);
            string text = descrNode.GetString("reward_selector", "only_non_premium");
            if (text == "only_non_premium")
            {
                RewardSelector = ReputationModel.PremiumRewardSelector.OnlyNonPremium;
            }
            else if (text == "only_premium")
            {
                RewardSelector = ReputationModel.PremiumRewardSelector.OnlyPremium;
            }
            else if (text == "both")
            {
                RewardSelector = ReputationModel.PremiumRewardSelector.Both;
            }
            else
            {
                throw new ArgumentOutOfRangeException();
            }
        }

        // PORTED_RVA: 0x4672e50
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            ReputationModel model = entity.Context.Player.EventModelStorage.GetModel<ReputationModel>(ReputationId);
            return LocalizationManager.GetTermTranslation(
                model.GetRewards(0, model.ReputationLevelResource.AvailableLevelIndex + ForwardLevelOffset, RewardSelector, ReputationModel.RewardSelector.Both).Any()
                    ? GetRewardsNowTerm
                    : GetRewardsLaterTerm);
        }
    }
}
