// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FollowTargetBehaviourTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class FollowTargetBehaviourTreeNode : FollowTargetBehaviourTreeNodeBase<FollowTargetBehaviourTreeNodeDescription>
    {
        // PORTED_RVA: 0x468af2c
        protected override LocationObjectModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.TargetPlayer)
            {
                return player.Character;
            }

            if (string.IsNullOrEmpty(behaviourOwner.TargetIndex))
            {
                return null;
            }

            return location.Characters.GetItem(behaviourOwner.TargetIndex);
        }

        // PORTED_RVA: 0x468afd8
        public FollowTargetBehaviourTreeNode()
        {
        }
    }
}
