using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Client.Models.References;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class ConsumeInventoryItemBehaviour : InventoryItemBehaviour
    {
        public ConsumeInventoryItemBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        public override void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack)
        {
            int amount = stack.GetAmount();
            stack.ChangeAmount(-1);
            if (amount - 1 <= 0 && FindStack(inventories, stack, out int inventoryIndex, out int cellIndex))
            {
                inventories.RemoveStack(inventoryIndex, cellIndex);
            }
        }

        private bool FindStack(IInventories inventories, IInventoryStack stack, out int inventoryIndex, out int cellIndex)
        {
            inventoryIndex = -1;
            cellIndex = -1;
            for (int i = 0; i < inventories.InventoryParts.Count; i++)
            {
                var cells = inventories.InventoryParts[i].Cells;
                for (int j = 0; j < cells.Count; j++)
                {
                    if (cells[j].Stack == stack)
                    {
                        inventoryIndex = i;
                        cellIndex = j;
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
