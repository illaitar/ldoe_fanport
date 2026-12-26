// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TaggedInventorySlotIsEmptyNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TaggedInventorySlotIsEmptyNodeCondition : BehaviourNodeCondition<TaggedInventorySlotIsEmptyNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c92e0
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            IInventories inventories = behaviourOwner.Get<IInventories>(_description.Inventories);
            foreach (IInventory inventory in inventories.InventoryParts)
            {
                if (inventory.Description.Id == _description.Inventory)
                {
                    foreach (IInventoryCell cell in inventory.Cells)
                    {
                        if (cell is TagInventoryCell tagCell && tagCell.Tag == _description.CellTag)
                        {
                            return tagCell.IsEmpty() || tagCell.Stack.GetAmount() == 0;
                        }
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x46c983c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c9840
        public TaggedInventorySlotIsEmptyNodeCondition()
        {
        }
    }
}
