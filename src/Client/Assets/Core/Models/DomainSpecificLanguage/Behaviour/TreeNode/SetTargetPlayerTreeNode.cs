// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetTargetPlayerTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetTargetPlayerTreeNode : BehaviourTreeNode<SetTargetPlayerTreeNodeDescription>
    {
        // PORTED_RVA: 0x469fef4
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.SetPlayerTarget();
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469ff18
        public SetTargetPlayerTreeNode()
        {
        }
    }
}
