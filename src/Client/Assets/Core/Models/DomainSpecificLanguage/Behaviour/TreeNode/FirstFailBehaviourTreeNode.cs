// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FirstFailBehaviourTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class FirstFailBehaviourTreeNode : FirstBehaviourTreeNode<FirstFailBehaviourTreeNodeDescription>
    {
        // PORTED_RVA: 0x4689f5c
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                EBehaviourTreeNodeResult result = _nodes[i].Run(player, location, behaviourOwner, context);
                if (result == EBehaviourTreeNodeResult.FAIL)
                {
                    return result;
                }
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x468a154
        public FirstFailBehaviourTreeNode()
        {
        }
    }
}
