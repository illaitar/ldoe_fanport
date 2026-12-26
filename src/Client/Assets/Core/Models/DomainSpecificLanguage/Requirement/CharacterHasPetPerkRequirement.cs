// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterHasPetPerkRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CharacterHasPetPerkRequirement : Requirement
    {
        private readonly string _perk;

        // PORTED_RVA: 0x4754424
        public CharacterHasPetPerkRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _perk = descrNode.GetString("perk", "");
        }

        // PORTED_RVA: 0x47544d8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = entity.TryGet<IInventories>("inventories");
            if (inventories == null)
            {
                return false;
            }
            foreach (IInventory part in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack is PetInventoryStack petStack && petStack.ContainsPerk(_perk))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
