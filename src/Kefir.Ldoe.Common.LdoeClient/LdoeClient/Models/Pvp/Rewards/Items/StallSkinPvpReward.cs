// PORTED_CLASS: LdoeClient.Models.Pvp.Rewards.Items.StallSkinPvpReward
using LdoeClient.Models.BattlePass;
using Models.Model.StallSkins;

namespace LdoeClient.Models.Pvp.Rewards.Items
{
    public class StallSkinPvpReward : IPvpRewardItemModel
    {
        // PORTED_RVA: 0x897e250
        public IStallSkinDescription StallSkin { get; }

        // PORTED_RVA: 0x897e258
        public RewardType RewardType => RewardType.StallSkin;

        // PORTED_RVA: 0x897c0f8
        public StallSkinPvpReward(IStallSkinDescription stallSkin)
        {
            StallSkin = stallSkin;
        }
    }
}
