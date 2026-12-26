// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ToolCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ToolCondition : BehaviourNodeCondition<ToolConditionDescription>
    {
        // PORTED_RVA: 0x46cb134
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return CheckInventory(behaviourOwner.Equip) || CheckInventory(behaviourOwner.Inventories);
        }

        // PORTED_RVA: 0x46cb17c
        private bool CheckInventory(IInventories inventories)
        {
            foreach (IInventory inventory in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.Id == _description.Tool)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x46cb690
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46cb694
        public ToolCondition()
        {
        }
    }
}
