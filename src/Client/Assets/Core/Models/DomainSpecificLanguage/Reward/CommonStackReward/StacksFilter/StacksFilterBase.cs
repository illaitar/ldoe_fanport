// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter.StacksFilterBase
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Identified;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.StacksFilter
{
    public abstract class StacksFilterBase : TypedDescription, IStacksFilter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x4740580
        protected StacksFilterBase(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x4741ebc
        // PORTED_RVA: 0x4742038
        public IEnumerable<InventoryStackContext> GetStacks(IEnumerable<CommonInventoriesContext> inventories)
        {
            foreach (CommonInventoriesContext inventory in inventories)
            {
                foreach (InventoryStackContext stack in inventory.GetStacks())
                {
                    InventoryStackContext copy = stack;
                    if (Check(ref copy))
                    {
                        yield return stack;
                    }
                }
            }
        }

        public abstract bool Check(ref InventoryStackContext cellStack);
    }
}
