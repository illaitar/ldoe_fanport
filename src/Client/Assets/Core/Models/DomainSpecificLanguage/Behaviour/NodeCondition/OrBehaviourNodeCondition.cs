// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.OrBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class OrBehaviourNodeCondition : CompositeBehaviourNodeCondition<OrBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c5530
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            foreach (IBehaviourNodeCondition condition in _conditions)
            {
                if (condition.Check(player, location, behaviourOwner))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x46c5724
        public OrBehaviourNodeCondition()
        {
        }
    }
}
