// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ClearTargetBehaviourTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ClearTargetBehaviourTreeNode : BehaviourTreeNode<ClearTargetBehaviourTreeNodeDescription>
    {
        // PORTED_RVA: 0x4681f84
        public ClearTargetBehaviourTreeNode()
        {
        }

        // PORTED_RVA: 0x4681f60
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.ClearTarget();
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
