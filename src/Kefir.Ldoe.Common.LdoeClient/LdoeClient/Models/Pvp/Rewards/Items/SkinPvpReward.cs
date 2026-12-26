// PORTED_CLASS: LdoeClient.Models.Pvp.Rewards.Items.SkinPvpReward
using LdoeClient.Models.BattlePass;
using Models.Model.Skin;
using Models.Model.SkinGroup;

namespace LdoeClient.Models.Pvp.Rewards.Items
{
    public class SkinPvpReward : IPvpRewardItemModel
    {
        // PORTED_RVA: 0x897e238
        public ISkinGroupDescription SkinGroup { get; }

        // PORTED_RVA: 0x897e240
        public ISkinDescription Skin { get; }

        // PORTED_RVA: 0x897e248
        public RewardType RewardType => RewardType.Skin;

        // PORTED_RVA: 0x897c004
        public SkinPvpReward(ISkinGroupDescription skinGroup, ISkinDescription skin)
        {
            SkinGroup = skinGroup;
            Skin = skin;
        }
    }
}
