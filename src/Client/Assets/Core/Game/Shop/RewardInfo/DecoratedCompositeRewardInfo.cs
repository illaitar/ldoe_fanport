// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.DecoratedCompositeRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class DecoratedCompositeRewardInfo : RewardInfo<CompositeReward>
    {
        // PORTED_RVA: 0x48c5a58
        public DecoratedCompositeRewardInfo(GameManager manager, CompositeReward reward, IArguments innerArguments = default)
            : base(manager, reward, innerArguments)
        {
        }

        // PORTED_RVA: 0x48c5ac8
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            if (unfold)
            {
                BuildUnfoldedInfo(innerArguments);
            }
            else
            {
                BuildFoldedInfo(innerArguments);
            }
        }

        // PORTED_RVA: 0x48c5ad4
        private void BuildUnfoldedInfo(IArguments innerArguments)
        {
            foreach (IReward reward in _reward.Rewards)
            {
                IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _manager, reward, innerArguments);
                _rewardInfo.AddRange(info.ExctractInfo(true));
            }
        }

        // PORTED_RVA: 0x48c603c
        // PORTED_RVA: 0x48c6acc
        private void BuildFoldedInfo(IArguments innerArguments)
        {
            List<SingleRewardInfo> firstRewards = new List<SingleRewardInfo>(_reward.Rewards.Count);
            foreach (IReward reward in _reward.Rewards)
            {
                IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _manager, reward, innerArguments);
                SingleRewardInfo first = info.ExctractInfo(false).FirstOrDefault();
                if (first != null)
                {
                    firstRewards.Add(first);
                }
            }

            if (firstRewards.Count == 0)
            {
                return;
            }

            SingleRewardInfo head = firstRewards[0];
            string spriteId = _reward.AdditionalData.GetString("sprite", head.SpriteId);
            string tooltipData = _reward.AdditionalData.GetString("tooltip_data", "default_rewards_bundles_tooltip_description");
            SingleRewardInfo result = new SingleRewardInfo(head.Id, spriteId, 1.0, head.Name, head.Description);
            result.SetAnalyticsId(head.AnalyticsId);
            result.SetRewardType(RewardType.RewardsBundle);
            result.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));

            Dictionary<string, object> additionalData = new Dictionary<string, object>();
            additionalData.Add("tooltip_data", tooltipData);
            additionalData.Add("reward_names", firstRewards.Select(info => info.Name).ToList());
            result.SetAdditionalData(additionalData);

            _rewardInfo.Add(result);
        }
    }
}
