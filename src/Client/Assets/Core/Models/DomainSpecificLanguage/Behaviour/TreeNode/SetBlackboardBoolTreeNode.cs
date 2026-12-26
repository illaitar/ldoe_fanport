// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetBlackboardBoolTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetBlackboardBoolTreeNode : BehaviourTreeNode<SetBlackboardBoolTreeNodeDescription>
    {
        // PORTED_RVA: 0x467feb4
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.SetBlackboardValue(_description.Key, _description.Value);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x467ff20
        public SetBlackboardBoolTreeNode()
        {
        }
    }
}
