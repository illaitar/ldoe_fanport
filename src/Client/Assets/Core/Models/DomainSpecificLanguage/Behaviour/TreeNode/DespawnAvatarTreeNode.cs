// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DespawnAvatarTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public sealed class DespawnAvatarTreeNode : BehaviourTreeNode<DespawnAvatarTreeNodeDescription>
    {
        // PORTED_RVA: 0x4683e90
        public DespawnAvatarTreeNode()
        {
        }

        // PORTED_RVA: 0x4683e64
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            location.Characters.TryRemoveAvatar(behaviourOwner);
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
