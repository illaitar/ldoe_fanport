// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.CheckVarLesserTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class CheckVarLesserTreeNode : WrappedBehaviourTreeNode<CheckVarLesserTreeNodeDescription>
    {
        // PORTED_RVA: 0x46815a4
        public CheckVarLesserTreeNode()
        {
        }

        // PORTED_RVA: 0x4681458
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (behaviourOwner.GetVar(_description.Key) >= _description.Amount.Generate(behaviourOwner))
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            return Node.Run(player, location, behaviourOwner, context);
        }
    }
}
