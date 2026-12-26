// PORTED_CLASS: LdoeClient.Models.Pvp.Rewards.Items.ResourcePvpReward
using Framework.Legacy.Ecs.Resource;
using LdoeClient.Models.BattlePass;

namespace LdoeClient.Models.Pvp.Rewards.Items
{
    public class ResourcePvpReward : IPvpRewardItemModel
    {
        // PORTED_RVA: 0x897e220
        public IResourceDescription Resource { get; }

        // PORTED_RVA: 0x897e228
        public int Count { get; }

        // PORTED_RVA: 0x897e230
        public RewardType RewardType => RewardType.Resource;

        // PORTED_RVA: 0x897bf18
        public ResourcePvpReward(IResourceDescription resource, int count)
        {
            Resource = resource;
            Count = count;
        }
    }
}
