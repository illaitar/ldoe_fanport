// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetAnimationTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetAnimationTreeNode : BehaviourTreeNode<SetAnimationTreeNodeDescription>
    {
        // PORTED_RVA: 0x469e420
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.CallAnimation(_description.Animation, _description.Index, _description.Sound, _description.Fx);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469e460
        public SetAnimationTreeNode()
        {
        }
    }
}
