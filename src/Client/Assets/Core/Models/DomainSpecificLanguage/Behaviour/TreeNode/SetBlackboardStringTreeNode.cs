// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetBlackboardStringTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetBlackboardStringTreeNode : BehaviourTreeNode<SetBlackboardStringTreeNodeDescription>
    {
        // PORTED_RVA: 0x4680698
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.SetBlackboardValue(_description.Key, _description.Value.GetLabel(behaviourOwner));
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x4680784
        public SetBlackboardStringTreeNode()
        {
        }
    }
}
