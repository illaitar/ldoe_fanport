// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.InventoryEmptySlotsRequirementBase
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public abstract class InventoryEmptySlotsRequirementBase : Requirement
    {
        protected readonly string _inventory;

        // PORTED_RVA: 0x4764f7c
        protected InventoryEmptySlotsRequirementBase(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
        }

        // PORTED_RVA: 0x47650b8
        protected int GetCountNecessaryFreeCells(IEntity entity, IEnumerable<IInventoryStack> stacks)
        {
            IInventories inventories = GetInventories(entity);
            int count = 0;
            foreach (IInventoryStack stack in stacks)
            {
                count += InventoriesHelper.GetCountNecessaryFreeCellsForStack(entity, inventories, stack.Id, stack.GetAmount());
            }
            return count;
        }

        // PORTED_RVA: 0x47654a0
        protected int GetCountFreeCells(IEntity entity)
        {
            return GetInventories(entity).FreeCellsCount();
        }

        // PORTED_RVA: 0x476555c
        public IInventories ResolveInventories(IEntity entity)
        {
            return GetInventories(entity);
        }

        protected abstract IInventories GetInventories(IEntity entity);
    }
}
