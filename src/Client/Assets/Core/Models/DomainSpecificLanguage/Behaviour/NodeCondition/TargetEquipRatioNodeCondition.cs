// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TargetEquipRatioNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;
using Client.Models.References;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TargetEquipRatioNodeCondition : BehaviourNodeCondition<TargetEquipRatioNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c99d4
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            CharacterModel target = GetTarget(player, location, behaviourOwner);
            if (target == null)
            {
                return false;
            }

            float targetValue = GetValue(target.Equip, player.References);
            float ownerValue = GetValue(behaviourOwner.Equip, player.References);
            return (double)(ownerValue / targetValue) > _description.Value;
        }

        // PORTED_RVA: 0x46ca064
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c9a78
        private CharacterModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.TargetPlayer)
            {
                return player.Character;
            }
            if (!string.IsNullOrEmpty(behaviourOwner.TargetIndex))
            {
                return location.Characters.GetItem(behaviourOwner.TargetIndex);
            }
            return null;
        }

        // PORTED_RVA: 0x46c9b14
        private float GetValue(IInventories inventories, References references)
        {
            float total = 0f;
            foreach (IInventory inventory in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        total += cell.Stack.GetDescription().Cost.Amount;
                    }
                }
            }
            return total;
        }

        // PORTED_RVA: 0x46ca068
        public TargetEquipRatioNodeCondition()
        {
        }
    }
}
