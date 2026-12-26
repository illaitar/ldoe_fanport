// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.HasPointNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class HasPointNodeCondition : BehaviourNodeCondition<HasPointConditionDescription>
    {
        // PORTED_RVA: 0x46c0e48
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.CheckPointOfInterest(_description.PointId);
        }

        // PORTED_RVA: 0x46c0e70
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c0e74
        public HasPointNodeCondition()
        {
        }
    }
}
