// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.AvailableLootCorpseBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class AvailableLootCorpseBehaviourNodeCondition : BehaviourNodeCondition<AvailableLootCorpseBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46b87d0
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            foreach (CharacterModel character in location.Characters.Values)
            {
                if (!character.IsDead)
                {
                    continue;
                }

                if (!_description.CheckAvatar(character.AvatarDescription.Id))
                {
                    continue;
                }

                if (Vector3.Distance(character.Position, behaviourOwner.Position) > _description.Radius)
                {
                    continue;
                }

                if (!character.Inventories.IsEmpty() && CheckLoot(character.Inventories, behaviourOwner.Inventories))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46b8d14
        private bool CheckLoot(IInventories characterModelInventories, IInventories behaviourOwnerInventories)
        {
            if (CheckFoFreeCells(behaviourOwnerInventories))
            {
                return true;
            }

            foreach (IInventory inventory in characterModelInventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && behaviourOwnerInventories.CanPlaceAll(cell.Stack))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46b920c
        private bool CheckFoFreeCells(IInventories behaviourOwnerInventories)
        {
            for (int i = 0; i < behaviourOwnerInventories.InventoryParts.Count; i++)
            {
                IInventory inventory = behaviourOwnerInventories.InventoryParts[i];
                if (_description.Inventories.Contains(inventory.Id) && behaviourOwnerInventories.FreeCellsCount(i) > 0)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46b9498
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46b949c
        public AvailableLootCorpseBehaviourNodeCondition()
        {
        }
    }
}
