// PORTED_CLASS: Models.Rewards.InventoryItemReward
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.Inbox;
using Models.RewardResult;

namespace Models.Rewards
{
    public class InventoryItemReward : SyncReward
    {
        // PORTED_RVA: 0x8aef2d8
        public string ItemId { get; }

        // PORTED_RVA: 0x8aef2e0
        public int Amount { get; }

        // PORTED_RVA: 0x8ad5b4c
        public InventoryItemReward(IDescriptionReader reader)
            : base(reader)
        {
            ItemId = reader.TryGetNode("item").AsString();
            Amount = reader.GetNode("amount").AsInt();
        }

        // PORTED_RVA: 0x8aef2e8
        public override IRewardResult Award(IEntityContext context)
        {
            Inbox inbox = context.Entity.Get<Inbox>("inbox");
            inbox.AddItem(ItemId, context.Entity.Context.Timers.Now + inbox.Description.ItemLifetime, Amount);
            return EmptyRewardResult.Successul;
        }
    }
}
