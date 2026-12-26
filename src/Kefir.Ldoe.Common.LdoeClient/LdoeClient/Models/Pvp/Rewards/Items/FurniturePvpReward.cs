// PORTED_CLASS: LdoeClient.Models.Pvp.Rewards.Items.FurniturePvpReward
using LdoeClient.Models.BattlePass;
using Models.Model.FurnitureDescription;

namespace LdoeClient.Models.Pvp.Rewards.Items
{
    public class FurniturePvpReward : IPvpRewardItemModel
    {
        // PORTED_RVA: 0x897e1e0
        public IFurnitureDescription Furniture { get; }

        // PORTED_RVA: 0x897e1e8
        public int Count { get; }

        // PORTED_RVA: 0x897e1f0
        public RewardType RewardType => RewardType.Furniture;

        // PORTED_RVA: 0x897c2c4
        public FurniturePvpReward(IFurnitureDescription furniture, int count)
        {
            Furniture = furniture;
            Count = count;
        }
    }
}
