// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OpenEnclosureDialogChecker
using System.Collections.Generic;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public abstract class OpenEnclosureDialogChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605fbd8
        public OpenEnclosureDialogChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60601bc
        protected bool HasAdultPets(BattleContext context, PetWorkbench petWorkbench)
        {
            foreach (IInventory inventory in petWorkbench.OutputInventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack is PetInventoryStack)
                    {
                        return true;
                    }
                }
            }

            IInventories walkAround = context.Player.PlayerInventories.Get("pets_walk_around");
            foreach (IInventory inventory in walkAround.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack is PetInventoryStack)
                    {
                        return true;
                    }
                }
            }

            IInventories withYou = context.Player.PlayerInventories.Get("pets_with_you");
            foreach (IInventory inventory in withYou.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack is PetInventoryStack)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x6060fb4
        protected bool HasChildPets(BattleContext context, PetWorkbench petWorkbench)
        {
            foreach (IInventory inventory in petWorkbench.OutputInventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack is ChildPetInventoryStack)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}
