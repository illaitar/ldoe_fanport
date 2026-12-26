// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerEquipCondition
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerEquipCondition : BehaviourNodeCondition<PlayerEquipConditionDescription>
    {
        // PORTED_RVA: 0x46c57cc
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            IList<IInventory> parts = player.Character.Equip.InventoryParts;
            for (int i = 0; i < parts.Count; i++)
            {
                IInventory inventory = parts[i];
                for (int j = 0; j < inventory.Cells.Count; j++)
                {
                    IInventoryCell cell = inventory.Cells[j];
                    if (!cell.IsEmpty() &&
                        cell is TagInventoryCell tagCell &&
                        !_description.IgnoreTags.Contains(tagCell.Tag) &&
                        cell.Stack.Id == _description.Stack)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x46c5c28
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c5c2c
        public PlayerEquipCondition()
        {
        }
    }
}
