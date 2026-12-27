// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxItemGroupDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxItemGroupDescription : TypedDescription
    {
        public int MaxAmount { get; private set; }
        public bool CanMerge { get; }
        public int TakeSize { get; private set; }
        public int ExpiringTime { get; private set; }
        public IReward TakeReward { get; private set; }

        // PORTED_RVA: 0x5bd051c
        public ShopInboxItemGroupDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MaxAmount = descrNode.GetInt("max_amount", 0);
            CanMerge = descrNode.GetBool("can_merge", false);
            TakeSize = descrNode.GetInt("take_size", 0);
            ExpiringTime = descrNode.GetInt("expiring_time", 0);
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("take_reward");
            TakeReward = rewardNode != null ? BuildTypedDescription<IReward>(rewardNode) : null;
        }
    }
}
