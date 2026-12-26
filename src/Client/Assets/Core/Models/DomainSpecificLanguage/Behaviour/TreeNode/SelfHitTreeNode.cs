// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SelfHitTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SelfHitTreeNode : BehaviourTreeNode<SelfHitTreeNodeDescription>
    {
        // PORTED_RVA: 0x469e208
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (behaviourOwner.IsDead)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            behaviourOwner.Hit(_description.Amount, behaviourOwner.Position, BaseElementalAttackDescription.Instance, behaviourOwner.CurrentDefaultWeaponDescription, 0, behaviourOwner, HitSource.Occasionally);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469e348
        public SelfHitTreeNode()
        {
        }
    }
}
