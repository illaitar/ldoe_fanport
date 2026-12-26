// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerEquipTagValueNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerEquipTagValueNodeCondition : BehaviourNodeCondition<PlayerEquipTagValueNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c661c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            float sum = 0f;
            foreach (IInventory inventory in player.Character.Equip.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell is TagInventoryCell tagCell && _description.Tags.Contains(tagCell.Tag))
                    {
                        sum += cell.Stack.GetDescription().Cost.Amount;
                    }
                }
            }
            return sum >= _description.Value;
        }

        // PORTED_RVA: 0x46c6c50
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c6c54
        public PlayerEquipTagValueNodeCondition()
        {
        }
    }
}
