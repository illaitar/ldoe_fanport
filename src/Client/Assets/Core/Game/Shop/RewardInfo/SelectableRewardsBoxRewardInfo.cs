// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.SelectableRewardsBoxRewardInfo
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
    public class SelectableRewardsBoxRewardInfo : RewardInfo<SelectableRewardsBoxReward>
    {
        private readonly IArguments _arguments;

        // PORTED_RVA: 0x48d1454
        public SelectableRewardsBoxRewardInfo(GameManager manager, SelectableRewardsBoxReward reward, IArguments innerArguments = default)
            : base(manager, reward, innerArguments)
        {
        }

        // PORTED_RVA: 0x48d14c4
        // PORTED_RVA: 0x48d1a50
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            IDictionary<string, object> views = _manager.References.ContentViews["seasons_battle_pass"].ParamsNode.GetNode("selectable_rewards_box_views");
            if (!views.ContainsKey(_reward.Rarity))
            {
                return;
            }

            int infinityRewardIndex = innerArguments?.Get<SelectableRewardsBoxRewardInfoContext>("context")?.InfinityRewardIndex ?? 0;
            (IReadOnlyList<IReward> rewards, string variantId) = _reward.GetRewards(_manager.Player, _manager.EntityContext.Arguments, infinityRewardIndex, _manager);
            IDictionary<string, object> boxNode = views.GetNode(_reward.Rarity);
            string id = boxNode.GetString("id", string.Empty);
            string sprite = boxNode.GetString("sprite", string.Empty);
            string name = boxNode.GetString("name", string.Empty);
            string description = boxNode.GetString("description", string.Empty);

            IEnumerable<SingleRewardInfo> nestedRewards = rewards.SelectMany(reward =>
            {
                IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _manager, reward);
                GameManager.Instance.Player.RandomModels.ActivateTempState();
                IEnumerable<SingleRewardInfo> result = rewardInfo.ExctractInfo();
                GameManager.Instance.Player.RandomModels.DeactivateTempState();
                return result;
            });

            SingleRewardInfo info = new SingleRewardInfo(id, sprite, 1.0, name, description, null, true, null, null, nestedRewards);
            info.SetViewId(_reward.Rarity);
            Dictionary<string, object> additionalData = new Dictionary<string, object>();
            additionalData.Add("variant_id", variantId);
            additionalData.Add("rewards_selection_type", _reward.RewardsSelectionType);
            info.SetAdditionalData(additionalData);
            _rewardInfo.Add(info);
        }
    }
}
