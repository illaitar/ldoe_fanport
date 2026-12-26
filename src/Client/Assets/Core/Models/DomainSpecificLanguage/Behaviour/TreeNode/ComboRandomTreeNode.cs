// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ComboRandomTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ComboRandomTreeNode : BehaviourTreeNode<ComboRandomTreeNodeDescription>
    {
        // PORTED_RVA: 0x46821b8
        public ComboRandomTreeNode()
        {
        }

        // PORTED_RVA: 0x46821b0
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
