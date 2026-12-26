// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetBlackboardDoubleTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetBlackboardDoubleTreeNode : BehaviourTreeNode<SetBlackboardDoubleTreeNodeDescription>
    {
        // PORTED_RVA: 0x4680058
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.SetBlackboardValue(_description.Key, _description.Value.Generate(behaviourOwner));
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x4680140
        public SetBlackboardDoubleTreeNode()
        {
        }
    }
}
