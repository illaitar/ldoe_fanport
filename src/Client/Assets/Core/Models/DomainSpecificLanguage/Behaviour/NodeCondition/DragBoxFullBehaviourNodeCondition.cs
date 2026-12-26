// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DragBoxFullBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DragBoxFullBehaviourNodeCondition : BehaviourNodeCondition<DragBoxFullBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46bf964
        public override bool Check(Player player, LocationModel location, CharacterModel owner)
        {
            int cellsCount = owner.DragBox.CellsCount();
            if (cellsCount <= 0)
            {
                return false;
            }

            return owner.DragBox.OccupiedCellsCount() >= cellsCount;
        }

        // PORTED_RVA: 0x46bfa90
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bfa94
        public DragBoxFullBehaviourNodeCondition()
        {
        }
    }
}
