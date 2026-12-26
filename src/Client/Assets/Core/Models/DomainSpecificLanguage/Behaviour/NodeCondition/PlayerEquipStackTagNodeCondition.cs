// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerEquipStackTagNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerEquipStackTagNodeCondition : BehaviourNodeCondition<PlayerEquipStackTagNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c5d74
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            foreach (IInventory inventory in player.Character.Equip.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell is TagInventoryCell tagCell && _description.CellsTags.Contains(tagCell.Tag))
                    {
                        foreach (string tag in _description.StackTags)
                        {
                            if (cell.Stack.GetDescription().Tags.Contains(tag))
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x46c6480
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c6484
        public PlayerEquipStackTagNodeCondition()
        {
        }
    }
}
