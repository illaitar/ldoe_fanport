// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ClearActionsBehaviourTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ClearActionsBehaviourTreeNode : BehaviourTreeNode<ClearActionsBehaviourTreeNodeDescription>
    {
        // PORTED_RVA: 0x468191c
        public ClearActionsBehaviourTreeNode()
        {
        }

        // PORTED_RVA: 0x46817e4
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            CharacterStateChangeLocationActionDescription descr = (CharacterStateChangeLocationActionDescription)player.References.LocationActions["cancel_character_action"];
            CharacterStateActivateLocationAction action = new CharacterStateActivateLocationAction(descr, context, behaviourOwner, null);
            location.Actions.AddAction(action);
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
