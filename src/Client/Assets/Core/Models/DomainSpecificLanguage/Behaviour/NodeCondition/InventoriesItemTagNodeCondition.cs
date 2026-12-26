// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.InventoriesItemTagNodeCondition
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class InventoriesItemTagNodeCondition : BehaviourNodeCondition<InventoriesItemTagNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c1240
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return CheckInventory(behaviourOwner.Get<IInventories>(_description.Inventories));
        }

        // PORTED_RVA: 0x46c12ac
        private bool CheckInventory(IInventories inventories)
        {
            foreach (string tag in _description.Tag)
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
            }

            return false;
        }

        // PORTED_RVA: 0x46c1918
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c191c
        public InventoriesItemTagNodeCondition()
        {
        }
    }
}
