// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RewardWithChoiceRewardInfo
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
    public sealed class RewardWithChoiceRewardInfo : RewardInfo<RewardWithChoiceReward>
    {
        public const string RewardWithChoiceDialogId = "reward_with_choice_dialog";
        public const string RewardWithChoiceRewardKey = "reward_with_choice_reward";
        public const string RewardWithChoiceRewardsKey = "reward_with_choice_rewards";
        public const string SelectedOptionIdKey = "reward_with_choice_selected_option_id";
        private const string _placeholderSpriteKey = "choice_reward_sprite";
        private const string _placeholderNameKey = "choice_reward_name";
        private const string _placeholderDescriptionKey = "choice_reward_description";
        private const string _rarityStateKey = "rarity_state";
        private const string _weightKey = "weight";
        private const string _isGlowKey = "is_glow";

        // PORTED_RVA: 0x48cef94
        public RewardWithChoiceRewardInfo(GameManager manager, RewardWithChoiceReward reward, IArguments arguments = default)
            : base(manager, reward, arguments)
        {
        }

        // PORTED_RVA: 0x48cf004
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            if (_manager == null || _manager.Player == null)
            {
                return;
            }

            if (_reward.TryGetSelectedReward(_manager.Player, out IReward selectedReward))
            {
                IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(selectedReward.Type, _manager, selectedReward, innerArguments);
                foreach (SingleRewardInfo rewardInfo in info.ExctractInfo(unfold))
                {
                    string selectedOptionId = _manager.Player.RewardsWithChoice.GetSelectedOptionId(_reward);
                    MarkAsRewardWithChoice(rewardInfo, _reward, selectedOptionId);
                    _rewardInfo.Add(rewardInfo);
                }

                return;
            }

            if (!_reward.TryGetTemplate(_manager.References, out RewardWithChoiceTemplateDescription template))
            {
                return;
            }

            List<SingleRewardInfo> optionInfos = BuildOptionRewardInfos(template, innerArguments, unfold);
            SingleRewardInfo first = optionInfos.FirstOrDefault();
            if (first == null)
            {
                return;
            }

            string spriteId = _reward.AdditionalData.GetString(_placeholderSpriteKey, first.SpriteId);
            string name = _reward.AdditionalData.GetString(_placeholderNameKey, first.Name);
            string description = _reward.AdditionalData.GetString(_placeholderDescriptionKey, first.Description);
            SingleRewardInfo placeholder = new SingleRewardInfo(_reward.Uid, spriteId, 1.0, name, description, null, true, null, null, optionInfos);
            placeholder.SetRarity(template.RarityState);
            placeholder.SetWeight(_reward.AdditionalData.GetInt(_weightKey, first.Weight));
            placeholder.SetGlow(_reward.AdditionalData.GetBool(_isGlowKey, first.IsGlow));
            MarkAsRewardWithChoice(placeholder, _reward, string.Empty);
            _rewardInfo.Add(placeholder);
        }

        // PORTED_RVA: 0x48d00b4
        public static bool TryGetRewardWithChoice(SingleRewardInfo rewardInfo, out RewardWithChoiceReward reward)
        {
            reward = null;
            if (rewardInfo != null
                && rewardInfo.AdditionalData != null
                && rewardInfo.AdditionalData.TryGetValue(RewardWithChoiceRewardKey, out object value))
            {
                reward = value as RewardWithChoiceReward;
                return reward != null;
            }

            return false;
        }

        // PORTED_RVA: 0x48cf8ac
        public static void MarkAsRewardWithChoice(SingleRewardInfo rewardInfo, RewardWithChoiceReward reward, string selectedOptionId)
        {
            if (rewardInfo == null || reward == null)
            {
                return;
            }

            Dictionary<string, object> data = rewardInfo.AdditionalData == null
                ? new Dictionary<string, object>()
                : new Dictionary<string, object>(rewardInfo.AdditionalData);
            data[RewardWithChoiceRewardKey] = reward;
            data[SelectedOptionIdKey] = selectedOptionId ?? string.Empty;
            rewardInfo.SetAdditionalData(data);
        }

        // PORTED_RVA: 0x48cfa00
        private List<SingleRewardInfo> BuildOptionRewardInfos(RewardWithChoiceTemplateDescription template, IArguments innerArguments, bool unfold)
        {
            List<SingleRewardInfo> result = new List<SingleRewardInfo>(template.Options.Count);
            foreach (RewardWithChoiceOptionDescription option in template.Options)
            {
                IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(option.Reward.Type, _manager, option.Reward, innerArguments);
                SingleRewardInfo first = info.ExctractInfo(unfold).FirstOrDefault();
                if (first != null)
                {
                    result.Add(first);
                }
            }

            return result;
        }
    }
}
