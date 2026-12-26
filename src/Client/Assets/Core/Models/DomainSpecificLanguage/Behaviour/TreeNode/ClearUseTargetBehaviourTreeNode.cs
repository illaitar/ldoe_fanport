// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ClearUseTargetBehaviourTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ClearUseTargetBehaviourTreeNode : BehaviourTreeNode<ClearUseTargetBehaviourTreeNodeDescription>
    {
        // PORTED_RVA: 0x4682110
        public ClearUseTargetBehaviourTreeNode()
        {
        }

        // PORTED_RVA: 0x46820ec
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.ClearUseTarget();
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
