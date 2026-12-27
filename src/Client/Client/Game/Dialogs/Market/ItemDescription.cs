// PORTED_CLASS: Client.Game.Dialogs.Market.ItemDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Client.Game.Dialogs.Market
{
    public abstract class ItemDescription : Description, IBlackMarketItemDescription
    {
        // PORTED_RVA: 0x0
        public abstract IReward BuyReward { get; }

        // PORTED_RVA: 0x5126118
        public string BuyGameEvent { get; }

        // PORTED_RVA: 0x5126120
        public IRequirement AvailableRequirement { get; }

        // PORTED_RVA: 0x5126128
        public double RandomWeight { get; }

        // PORTED_RVA: 0x5126130
        public int NextRewardIndex { get; }

        // PORTED_RVA: 0x5126138
        public string GroupId { get; }

        // PORTED_RVA: 0x5126140
        public int PriorityInGroup { get; }

        // PORTED_RVA: 0x5126148
        public IRequirement GroupRequirement { get; }

        // PORTED_RVA: 0x5126150
        public string RewardCustomId { get; }

        // PORTED_RVA: 0x5126158
        public bool ShowCountGradient { get; }

        // PORTED_RVA: 0x5126160
        protected ItemDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            BuyGameEvent = descrNode.GetString("buy_game_event", string.Empty);
            AvailableRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("available_requirement"));
            RandomWeight = descrNode.GetDouble("random_weight", 0.0);
            NextRewardIndex = descrNode.GetInt("next_reward_index", -1);
            GroupId = descrNode.GetString("group_id", string.Empty);
            PriorityInGroup = descrNode.GetInt("priority_in_group", 0);
            GroupRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("group_requirement"));
            RewardCustomId = descrNode.GetString("reward_custom_id", string.Empty);
            ShowCountGradient = descrNode.GetBool("show_count_gradient", false);
        }

        // PORTED_RVA: 0x0
        public abstract double GetPrice(GameManager manager);

        // PORTED_RVA: 0x51263d0
        public SingleRewardInfo GetRewardInfo(GameManager manager)
        {
            return BuyReward.GetInfo(manager).First();
        }

        // PORTED_RVA: 0x5126448
        public string GetTrackingId(GameManager manager)
        {
            return !string.IsNullOrEmpty(RewardCustomId)
                ? RewardCustomId
                : GetRewardInfo(manager).Id;
        }

        // PORTED_RVA: 0x5126494
        public bool CheckGroupRequirement(GameManager manager)
        {
            return GroupRequirement.Check(manager.Player, manager.EntityContext.Arguments);
        }
    }
}
