// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ContainTaggedStackNodeCondition
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class ContainTaggedStackNodeCondition : BehaviourNodeCondition<ContainTaggedStackNodeConditionDescription>
    {
        // PORTED_RVA: 0x46bb8b4
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            IInventories inventories = behaviourOwner.Get<IInventories>(_description.Inventories);
            foreach (IInventory inventory in inventories.InventoryParts)
            {
                if (!_description.InventoryIds.Contains(inventory.Description.Id))
                {
                    continue;
                }

                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.GetDescription().Tags.ContainsAny(_description.StackTags) && cell.Stack.GetAmount() > 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46bbfa8
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bbfac
        public ContainTaggedStackNodeCondition()
        {
        }
    }
}
