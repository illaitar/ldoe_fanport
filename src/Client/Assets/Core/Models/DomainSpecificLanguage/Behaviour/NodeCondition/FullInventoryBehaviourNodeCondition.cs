// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.FullInventoryBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class FullInventoryBehaviourNodeCondition : BehaviourNodeCondition<FullInventoryBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c0474
        public override bool Check(Player player, LocationModel location, CharacterModel owner)
        {
            return CheckIsFull(owner.Inventories);
        }

        // PORTED_RVA: 0x46c0594
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c0488
        private bool CheckIsFull(IInventories inventories)
        {
            return inventories.OccupiedCellsCount() == inventories.CellsCount();
        }

        // PORTED_RVA: 0x46c0598
        public FullInventoryBehaviourNodeCondition()
        {
        }
    }
}
