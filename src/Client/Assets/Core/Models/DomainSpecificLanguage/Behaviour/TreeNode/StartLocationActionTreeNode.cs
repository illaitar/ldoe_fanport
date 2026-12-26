// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.StartLocationActionTreeNode
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class StartLocationActionTreeNode : BehaviourTreeNode<StartLocationActionTreeNodeDescription>
    {
        // PORTED_RVA: 0x46a3288
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            LocationActionDescriptionBase descr = context.References.LocationActions.Get<LocationActionDescriptionBase>(_description.ActionId);
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, new object[] { descr, context, behaviourOwner, behaviourOwner });
            location.Actions.AddAction(action);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46a3494
        public StartLocationActionTreeNode()
        {
        }
    }
}
