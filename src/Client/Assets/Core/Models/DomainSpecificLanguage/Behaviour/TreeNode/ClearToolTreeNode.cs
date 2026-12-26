// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ClearToolTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ClearToolTreeNode : BehaviourTreeNode<ClearToolTreeNodeDescription>
    {
        // PORTED_RVA: 0x468204c
        public ClearToolTreeNode()
        {
        }

        // PORTED_RVA: 0x4682024
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.CallSetTool(null);
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
