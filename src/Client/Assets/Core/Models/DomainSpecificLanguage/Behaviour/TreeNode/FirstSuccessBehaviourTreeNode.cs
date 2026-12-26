// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FirstSuccessBehaviourTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class FirstSuccessBehaviourTreeNode : FirstBehaviourTreeNode<FirstSuccessBehaviourTreeNodeDescription>
    {
        // PORTED_RVA: 0x468a588
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                EBehaviourTreeNodeResult result = _nodes[i].Run(player, location, behaviourOwner, context);
                if (result != EBehaviourTreeNodeResult.FAIL)
                {
                    return result;
                }
            }

            return EBehaviourTreeNodeResult.FAIL;
        }

        // PORTED_RVA: 0x468a780
        public FirstSuccessBehaviourTreeNode()
        {
        }
    }
}
