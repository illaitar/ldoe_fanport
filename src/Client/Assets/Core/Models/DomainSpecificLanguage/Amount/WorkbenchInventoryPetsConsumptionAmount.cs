// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.WorkbenchInventoryPetsConsumptionAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class WorkbenchInventoryPetsConsumptionAmount : InventoryPetsConsumptionAmount
    {
        // PORTED_RVA: 0x47ec618
        public WorkbenchInventoryPetsConsumptionAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47ec61c
        protected override IInventories GetInventories(IEntity entity, IArguments arguments)
        {
            return arguments.GetEntity("workbench").Get<IInventories>("inventories");
        }
    }
}
