// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryPetsConsumptionAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public abstract class InventoryPetsConsumptionAmount : Amount
    {
        private readonly string _stackTag;

        // PORTED_RVA: 0x47d5b48
        protected InventoryPetsConsumptionAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stackTag = descrNode.GetString("stack_tag", string.Empty);
        }

        // PORTED_RVA: 0x47d5bd8
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double consumption = 0.0;
            foreach (IInventoryStack stack in GetInventories(entity, arguments).GetStacksByTag<IInventoryStack>(_stackTag))
            {
                consumption += ((PetInventoryStackDescription)stack.GetDescription()).Consumption;
            }
            return consumption;
        }

        protected abstract IInventories GetInventories(IEntity entity, IArguments arguments);
    }
}
