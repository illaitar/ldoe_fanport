// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ItemTagNodeCondition
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ItemTagNodeCondition : BehaviourNodeCondition<ItemTagNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c26c0
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return CheckInventory(behaviourOwner.Equip) || CheckInventory(behaviourOwner.Inventories);
        }

        // PORTED_RVA: 0x46c2708
        private bool CheckInventory(IInventories inventories)
        {
            foreach (IInventory inventory in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.GetDescription().Tags.ContainsAny(_description.Tag))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46c2c48
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c2c4c
        public ItemTagNodeCondition()
        {
        }
    }
}
