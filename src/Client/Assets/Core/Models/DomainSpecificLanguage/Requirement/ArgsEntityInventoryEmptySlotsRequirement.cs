// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ArgsEntityInventoryEmptySlotsRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ArgsEntityInventoryEmptySlotsRequirement : InventoryEmptySlotsRequirementBase
    {
        // PORTED_RVA: 0x474e59c
        public ArgsEntityInventoryEmptySlotsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x474e5a4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            int countFreeCells = GetCountFreeCells(entity);
            int countNecessaryFreeCells = 0;
            if (arguments != null && arguments.ContainsKey("inventory_stacks"))
            {
                IEnumerable<IInventoryStack> stacks = (IEnumerable<IInventoryStack>)arguments.GetObject("inventory_stacks");
                countNecessaryFreeCells = GetCountNecessaryFreeCells(entity, stacks);
            }
            return countFreeCells >= countNecessaryFreeCells;
        }

        // PORTED_RVA: 0x474e76c
        protected override IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IInventories>(_inventory);
        }
    }
}
