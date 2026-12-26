// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RemoveFromLocationTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RemoveFromLocationTreeNode : BehaviourTreeNode<RemoveFromLocationTreeNodeDescription>
    {
        // PORTED_RVA: 0x469d610
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (context.LocationModel.Characters.Contains(behaviourOwner))
            {
                context.LocationModel.Characters.TryRemoveAvatar(behaviourOwner);
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469d694
        public RemoveFromLocationTreeNode()
        {
        }
    }
}
