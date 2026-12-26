// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryAmount.TotalStacksInventoryAmount
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryAmount
{
    public sealed class TotalStacksInventoryAmount : TypedDescription, ICommonInventoryAmount, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x47eec94
        public TotalStacksInventoryAmount(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x47eecb8
        public double Generate(IEntity entity, IEnumerable<InventoryStackContext> stacks)
        {
            return stacks.Sum(stack => (long)stack.StackAmount);
        }
    }
}
