// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TargetRequirementBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TargetRequirementBehaviourNodeCondition : BehaviourNodeCondition<TargetRequirementBehaviourNodeConditionDescription>
    {
        private global::Assets.Core.Models.Arguments.Arguments _arguments;

        // PORTED_RVA: 0x46ca580
        protected override void OnInit()
        {
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
        }

        // PORTED_RVA: 0x46ca5e0
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            CharacterModel target = GetTarget(player, location, behaviourOwner);
            _arguments.Set("source", behaviourOwner);
            _arguments.Set("target", target);
            if (target == null)
            {
                return false;
            }
            return _description.Requirement.Check(target, _arguments);
        }

        // PORTED_RVA: 0x46ca840
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46ca794
        private CharacterModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.TargetPlayer)
            {
                return player.Character;
            }
            if (!string.IsNullOrEmpty(behaviourOwner.TargetIndex))
            {
                return location.Characters.GetItem(behaviourOwner.TargetIndex);
            }
            return null;
        }

        // PORTED_RVA: 0x46ca844
        public TargetRequirementBehaviourNodeCondition()
        {
        }
    }
}
