// PORTED_CLASS: Assets.Core.Game.Battle.WorkbenchItemAmountRequirement
namespace Assets.Core.Game.Battle
{
    public class WorkbenchItemAmountRequirement
    {
        public string ItemId;
        public int Amount;

        // PORTED_RVA: 0x4a488e4
        public WorkbenchItemAmountRequirement()
        {
        }

        // PORTED_RVA: 0x4a488ec
        public WorkbenchItemAmountRequirement(string itemId, int amount)
        {
            ItemId = itemId;
            Amount = amount;
        }
    }
}
