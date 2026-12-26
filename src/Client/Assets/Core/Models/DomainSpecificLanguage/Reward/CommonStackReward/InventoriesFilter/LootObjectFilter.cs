// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter.LootObjectFilter
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter
{
    public abstract class LootObjectFilter : IInventoriesFilter
    {
        // PORTED_RVA: 0x474a588
        public bool Check(ref CommonInventoriesContext context)
        {
            if (context.Type == InventoriesContextTypes.LootObjectInventories)
            {
                return CheckByLoot(ref context);
            }
            return true;
        }

        protected abstract bool CheckByLoot(ref CommonInventoriesContext context);

        // PORTED_RVA: 0x474a5a8
        protected LootObjectFilter()
        {
        }
    }
}
