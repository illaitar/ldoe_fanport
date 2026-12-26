// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter.LootObjectIdsFilter
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter
{
    public class LootObjectIdsFilter : LootObjectFilter
    {
        private readonly HashSet<string> _ids;
        private readonly bool _isBlackList;

        // PORTED_RVA: 0x474a5b0
        public LootObjectIdsFilter(IDictionary<string, object> descrNode)
        {
            _ids = descrNode.GetHashSetString("ids");
        }

        // PORTED_RVA: 0x474a624
        protected override bool CheckByLoot(ref CommonInventoriesContext context)
        {
            return _ids.Contains(context.LootObjectModel.Id) != _isBlackList;
        }
    }
}
