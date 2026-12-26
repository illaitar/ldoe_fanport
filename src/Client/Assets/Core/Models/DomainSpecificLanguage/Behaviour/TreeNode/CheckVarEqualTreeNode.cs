// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.CheckVarEqualTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class CheckVarEqualTreeNode : WrappedBehaviourTreeNode<CheckVarEqualTreeNodeDescription>
    {
        // PORTED_RVA: 0x4681324
        public CheckVarEqualTreeNode()
        {
        }

        // PORTED_RVA: 0x4681260
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (behaviourOwner.GetVar(_description.Key) != _description.Value)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            return Node.Run(player, location, behaviourOwner, context);
        }
    }
}
