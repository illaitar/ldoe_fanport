// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetToolTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetToolTreeNode : BehaviourTreeNode<SetToolTreeNodeDescription>
    {
        // PORTED_RVA: 0x469ffb8
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.CallSetTool(_description.Tool);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469ffe8
        public SetToolTreeNode()
        {
        }
    }
}
