// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter.FirstOfStacksFilter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter
{
    public class FirstOfStacksFilter : TypedDescription, IStacksFilter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IStacksFilter _filter;

        // PORTED_RVA: 0x4740958
        public FirstOfStacksFilter(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _filter = BuildTypedDescription<IStacksFilter>(descrNode.GetNode("filter"));
        }

        // PORTED_RVA: 0x4740a00
        // PORTED_RVA: 0x4740b98
        public IEnumerable<InventoryStackContext> GetStacks(IEnumerable<CommonInventoriesContext> inventories)
        {
            foreach (InventoryStackContext stack in _filter.GetStacks(inventories))
            {
                yield return stack;
                yield break;
            }
        }

        // PORTED_RVA: 0x4740ad0
        public bool Check(ref InventoryStackContext cellStack)
        {
            return _filter.Check(ref cellStack);
        }
    }
}
