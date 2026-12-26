// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.CharacterRequirementBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class CharacterRequirementBehaviourNodeCondition : WrappedRequirementBehaviourNodeCondition<CharacterRequirementBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46bb690
        protected override IEntity GetEntity(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner;
        }

        // PORTED_RVA: 0x46bb698
        public CharacterRequirementBehaviourNodeCondition()
        {
        }
    }
}
