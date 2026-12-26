// PORTED_CLASS: Assets.Core.Models.Loot.LootFillItem
namespace Assets.Core.Models.Loot
{
    public readonly struct LootFillItem
    {
        public readonly string StackId;
        public readonly int Amount;
        public readonly float Durability;
        public readonly float Price;

        // PORTED_RVA: 0x5cd6cc0
        public LootFillItem(string stackId, int amount, float durability, float price)
        {
            StackId = stackId;
            Amount = amount;
            Durability = durability;
            Price = price;
        }
    }
}
