// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.JumpAttackIsPossibleBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class JumpAttackIsPossibleBehaviourNodeCondition : BehaviourNodeCondition<JumpAttackIsPossibleBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c2d38
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            CharacterModel target = GetTarget(player, location, behaviourOwner);
            if (target == null)
            {
                return false;
            }

            if (behaviourOwner.Context.References.LocationActions[behaviourOwner.Weapon.AttackAction] is JumpWeaponAttackLocationActionDescription jumpDescription)
            {
                return JumpAttackFeasibilityHelper.CanStart(jumpDescription, player, location, behaviourOwner);
            }

            return true;
        }

        // PORTED_RVA: 0x46c2ef0
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46c2e44
        private CharacterModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.TargetPlayer)
            {
                return player.Character;
            }

            string targetIndex = behaviourOwner.TargetIndex;
            if (string.IsNullOrEmpty(targetIndex))
            {
                return null;
            }

            return location.Characters.GetItem(targetIndex);
        }

        // PORTED_RVA: 0x46c2ef4
        public JumpAttackIsPossibleBehaviourNodeCondition()
        {
        }
    }
}
