// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.StartActionTreeNode
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class StartActionTreeNode : BehaviourTreeNode<StartActionTreeNodeDescription>
    {
        // PORTED_RVA: 0x46a30c0
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            ActionDescription actionDescription = context.References.Actions.Get<ActionDescription>(_description.ActionId);
            if (actionDescription.Check(behaviourOwner, context.StandardArguments))
            {
                actionDescription.Make(behaviourOwner, context.StandardArguments);
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46a318c
        public StartActionTreeNode()
        {
        }
    }
}
