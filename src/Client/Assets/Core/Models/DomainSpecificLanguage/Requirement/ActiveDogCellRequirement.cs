// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ActiveDogCellRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ActiveDogCellRequirement : Requirement
    {
        // PORTED_RVA: 0x474cbdc
        public ActiveDogCellRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x474cc44
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (((IInventoryCell)arguments?.GetObject("cell"))?.Description is PetInventoryCellDescription petCellDescription)
            {
                return !string.IsNullOrEmpty(petCellDescription.Perk);
            }
            return false;
        }
    }
}
