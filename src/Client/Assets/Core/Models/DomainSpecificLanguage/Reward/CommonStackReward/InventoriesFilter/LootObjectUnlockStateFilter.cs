// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter.LootObjectUnlockStateFilter
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter
{
    public class LootObjectUnlockStateFilter : LootObjectFilter
    {
        private readonly bool _unlockState;

        // PORTED_RVA: 0x474a780
        public LootObjectUnlockStateFilter(IDictionary<string, object> descrNode)
        {
            _unlockState = descrNode.GetBool("unlock_state", false);
        }

        // PORTED_RVA: 0x474a7f4
        protected override bool CheckByLoot(ref CommonInventoriesContext context)
        {
            return context.LootObjectModel.UnlockModel.IsUnlocked == _unlockState;
        }
    }
}
