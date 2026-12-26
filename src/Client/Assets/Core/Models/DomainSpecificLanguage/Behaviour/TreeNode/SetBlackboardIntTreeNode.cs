// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetBlackboardIntTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetBlackboardIntTreeNode : BehaviourTreeNode<SetBlackboardIntTreeNodeDescription>
    {
        // PORTED_RVA: 0x468036c
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.SetBlackboardValue(_description.Key, (int)_description.Value.Generate(behaviourOwner));
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x468046c
        public SetBlackboardIntTreeNode()
        {
        }
    }
}
