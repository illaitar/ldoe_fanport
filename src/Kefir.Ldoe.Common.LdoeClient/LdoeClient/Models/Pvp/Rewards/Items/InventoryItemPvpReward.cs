// PORTED_CLASS: LdoeClient.Models.Pvp.Rewards.Items.InventoryItemPvpReward
using LdoeClient.Models.BattlePass;
using Models.Model.InventoryItem;

namespace LdoeClient.Models.Pvp.Rewards.Items
{
    public class InventoryItemPvpReward : IPvpRewardItemModel
    {
        // PORTED_RVA: 0x897e208
        public IInventoryItemDescription Description { get; }

        // PORTED_RVA: 0x897e210
        public int Count { get; }

        // PORTED_RVA: 0x897e218
        public RewardType RewardType => RewardType.Item;

        // PORTED_RVA: 0x897be2c
        public InventoryItemPvpReward(IInventoryItemDescription description, int count)
        {
            Description = description;
            Count = count;
        }
    }
}
