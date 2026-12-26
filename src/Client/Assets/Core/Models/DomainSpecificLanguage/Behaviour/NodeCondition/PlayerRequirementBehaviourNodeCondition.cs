// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerRequirementBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerRequirementBehaviourNodeCondition : WrappedRequirementBehaviourNodeCondition<PlayerRequirementBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c71f8
        protected override IEntity GetEntity(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return player;
        }

        // PORTED_RVA: 0x46c7200
        public PlayerRequirementBehaviourNodeCondition()
        {
        }
    }
}
