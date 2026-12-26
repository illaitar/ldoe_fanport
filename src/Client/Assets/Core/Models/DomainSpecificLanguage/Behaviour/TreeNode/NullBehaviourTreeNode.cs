// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.NullBehaviourTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class NullBehaviourTreeNode : BehaviourTreeNode<NullBehaviourTreeNodeDescription>
    {
        // PORTED_RVA: 0x4699034
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469903c
        public NullBehaviourTreeNode()
        {
        }
    }
}
