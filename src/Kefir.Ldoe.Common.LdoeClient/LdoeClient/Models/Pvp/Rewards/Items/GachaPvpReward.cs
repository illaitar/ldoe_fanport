// PORTED_CLASS: LdoeClient.Models.Pvp.Rewards.Items.GachaPvpReward
using LdoeClient.Models.BattlePass;
using Models.Model.Gacha;

namespace LdoeClient.Models.Pvp.Rewards.Items
{
    public class GachaPvpReward : IPvpRewardItemModel
    {
        // PORTED_RVA: 0x897e1f8
        public IGachaDescription Description { get; }

        public int Count { get; }

        // PORTED_RVA: 0x897e200
        public RewardType RewardType => RewardType.Gacha;

        // PORTED_RVA: 0x897c1d8
        public GachaPvpReward(IGachaDescription gacha, int count)
        {
            Description = gacha;
            Count = count;
        }
    }
}
