// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.WrappedRequirementBehaviourNodeCondition`1
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public abstract class WrappedRequirementBehaviourNodeCondition<T> : BehaviourNodeCondition<T>
        where T : class, IBehaviourNodeConditionDescription, IRequirementBehaviourNodeConditionDescription
    {
        private static global::Assets.Core.Models.Arguments.Arguments _arguments;

        // PORTED_RVA: 0x810efd0
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            _arguments.AddEntity("player", player);
            _arguments.AddEntity("location", location);
            _arguments.AddEntity("character", behaviourOwner);
            bool result = _description.Requirement.Check(GetEntity(player, location, behaviourOwner), _arguments);
            _arguments.Clear();
            return result;
        }

        protected abstract IEntity GetEntity(Player player, LocationModel location, CharacterModel behaviourOwner);

        // PORTED_RVA: 0x810f2ac
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x810f2b0
        protected WrappedRequirementBehaviourNodeCondition()
        {
        }

        // PORTED_RVA: 0x810f2c0
        static WrappedRequirementBehaviourNodeCondition()
        {
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
        }
    }
}
