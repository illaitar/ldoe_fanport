// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetVarTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetVarTreeNode : BehaviourTreeNode<SetVarTreeNodeDescription>
    {
        // PORTED_RVA: 0x46a02ec
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            behaviourOwner.SetVar(_description.Key, _description.Value.Generate(behaviourOwner));
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46a03d8
        public SetVarTreeNode()
        {
        }
    }
}
