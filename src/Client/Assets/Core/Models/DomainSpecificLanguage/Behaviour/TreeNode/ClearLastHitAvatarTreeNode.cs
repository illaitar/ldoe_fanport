// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ClearLastHitAvatarTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ClearLastHitAvatarTreeNode : BehaviourTreeNode<ClearLastHitAvatarTreeNodeDescription>
    {
        // PORTED_RVA: 0x4681ec0
        public ClearLastHitAvatarTreeNode()
        {
        }

        // PORTED_RVA: 0x4681e9c
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.ClearLastHitCharacter();
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
