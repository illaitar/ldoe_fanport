// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AnimatorSetIntegerTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AnimatorSetIntegerTreeNode : BehaviourTreeNode<AnimatorSetIntegerTreeNodeDescription>
    {
        // PORTED_RVA: 0x467f24c
        public AnimatorSetIntegerTreeNode()
        {
        }

        // PORTED_RVA: 0x467f218
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.CallAnimatorSetInteger(_description.Animation, _description.Value);
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
