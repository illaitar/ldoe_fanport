// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.DurabilityPercentsInStackFromArgumentsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class DurabilityPercentsInStackFromArgumentsAmount : Amount
    {
        // PORTED_RVA: 0x47cfa1c
        public DurabilityPercentsInStackFromArgumentsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47cfa20
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            (bool found, IDurabilityInventoryStack stack) = arguments.TryGet<IDurabilityInventoryStack>("inventory_stack");
            if (found)
            {
                return stack.Durability * 100f / stack.GetMaximumDurability();
            }
            return 0.0;
        }
    }
}
