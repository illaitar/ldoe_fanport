// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter.LastOfStacksFilter
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter
{
    public class LastOfStacksFilter : TypedDescription, IStacksFilter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IStacksFilter _filter;

        // PORTED_RVA: 0x4741118
        public LastOfStacksFilter(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _filter = BuildTypedDescription<IStacksFilter>(descrNode.GetNode("filter"));
        }

        // PORTED_RVA: 0x47411c0
        // PORTED_RVA: 0x4741340
        public IEnumerable<InventoryStackContext> GetStacks(IEnumerable<CommonInventoriesContext> inventories)
        {
            InventoryStackContext last = _filter.GetStacks(inventories).LastOrDefault();
            if (last.Stack != null)
            {
                yield return last;
            }
        }

        // PORTED_RVA: 0x4741290
        public bool Check(ref InventoryStackContext cellStack)
        {
            return _filter.Check(ref cellStack);
        }
    }
}
