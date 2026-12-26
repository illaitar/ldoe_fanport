// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.EquipValueNodeCondition`1
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public abstract class EquipValueNodeCondition<T> : BehaviourNodeCondition<T> where T : class, IBehaviourNodeConditionDescription, IValueNodeConditionDescription
    {
        // PORTED_RVA: 0x6b3da6c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            IInventories inventories = GetInventories(player, location, behaviourOwner);
            float totalValue = 0f;
            foreach (IInventory inventory in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        totalValue += cell.Stack.GetDescription().Cost.Amount;
                    }
                }
            }

            return totalValue >= _description.Value;
        }

        protected abstract IInventories GetInventories(Player player, LocationModel location, CharacterModel behaviourOwner);

        // PORTED_RVA: 0x6b3e080
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x6b3e084
        protected EquipValueNodeCondition()
        {
        }
    }
}
