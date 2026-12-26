// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ItemNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ItemNodeCondition : BehaviourNodeCondition<ItemNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c1a64
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return CheckInventory(behaviourOwner.Equip) || CheckInventory(behaviourOwner.Inventories);
        }

        // PORTED_RVA: 0x46c1aac
        private bool CheckInventory(IInventories inventories)
        {
            foreach (IInventory inventory in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.Id == _description.Item)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46c1fc0
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c1fc4
        public ItemNodeCondition()
        {
        }
    }
}
