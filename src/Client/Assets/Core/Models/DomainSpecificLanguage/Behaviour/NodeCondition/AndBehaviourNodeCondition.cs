// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.AndBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class AndBehaviourNodeCondition : CompositeBehaviourNodeCondition<AndBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46b8534
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            for (int i = 0; i < _conditions.Count; i++)
            {
                if (!_conditions[i].Check(player, location, behaviourOwner))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x46b8728
        public AndBehaviourNodeCondition()
        {
        }
    }
}
