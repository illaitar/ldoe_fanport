// PORTED_CLASS: LdoeClient.Models.BattlePass.ItemBattlePassReward
using Models.Model.BattlePass;
using Models.Model.DescriptionCounter;
using Models.Model.InventoryItem;

namespace LdoeClient.Models.BattlePass
{
    public class ItemBattlePassReward : BattlePassRewardModel
    {
        // PORTED_RVA: 0x89fb3a0
        public override bool IsSync => true;

        // PORTED_RVA: 0x89fb3a8
        public IInventoryItemDescription Item { get; }

        // PORTED_RVA: 0x89fb3b0
        public int Count { get; }

        // PORTED_RVA: 0x89fb3b8
        public override RewardType RewardType => RewardType.Item;

        // PORTED_RVA: 0x89fb254
        public ItemBattlePassReward(IDescriptionCounter<IInventoryItemDescription> reward, IBattlePass battlePass, bool isPremium, int level, BattlePassLevelModel battlePassLevel)
            : base(battlePass, isPremium, level, battlePassLevel)
        {
            Item = reward.Description;
            Count = reward.Count;
        }
    }
}
