// PORTED_CLASS: Assets.Core.Ecs.System.UseDurabilitySystem
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Ecs.System
{
    public class UseDurabilitySystem : RateSystem<CharacterModel>
    {
        private readonly HashSet<string> _tags;

        // PORTED_RVA: 0x5b67f4c
        public UseDurabilitySystem(HashSet<string> tags)
            : base("use_durability", 0.25f)
        {
            _tags = tags;
        }

        // PORTED_RVA: 0x5b67fd0
        protected override void Update(CharacterModel character, double deltaTime)
        {
            for (int i = 0; i < character.Equip.InventoryParts.Count; i++)
            {
                IInventory inventory = character.Equip.InventoryParts[i];
                for (int j = 0; j < inventory.Cells.Count; j++)
                {
                    IInventoryCell inventoryCell = inventory.Cells[j];
                    if (inventoryCell.IsEmpty())
                    {
                        continue;
                    }
                    TagInventoryCell tagInventoryCell = (TagInventoryCell)inventoryCell;
                    if (_tags.Contains(tagInventoryCell.Tag) && inventoryCell.Stack is UseDurabilityInventoryStack useDurabilityInventoryStack)
                    {
                        UseDurabilityInventoryStackDescription useDurabilityInventoryStackDescription = (UseDurabilityInventoryStackDescription)useDurabilityInventoryStack.Description;
                        useDurabilityInventoryStack.ChangeDurability(-useDurabilityInventoryStackDescription.Dot);
                    }
                }
            }
        }
    }
}
