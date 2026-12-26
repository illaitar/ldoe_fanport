// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter.LootObjectTagFilter
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesFilter
{
    public class LootObjectTagFilter : LootObjectFilter
    {
        private readonly HashSet<string> _tags;
        private readonly bool _isBlacklist;

        // PORTED_RVA: 0x474a698
        public LootObjectTagFilter(IDictionary<string, object> descrNode)
        {
            _tags = descrNode.GetHashSetString("tags");
            _isBlacklist = descrNode.GetBool("is_blacklist", false);
        }

        // PORTED_RVA: 0x474a740
        protected override bool CheckByLoot(ref CommonInventoriesContext context)
        {
            return context.LootObjectModel.LootDescription.ContainsAnyTag(_tags) != _isBlacklist;
        }
    }
}
