// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.GetOffTransportTreeNode
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class GetOffTransportTreeNode : BehaviourTreeNode<GetOffTransportTreeNodeDescription>
    {
        private bool _actionCreated;

        // PORTED_RVA: 0x468cc78
        protected override void OnInit()
        {
            _actionCreated = false;
        }

        // PORTED_RVA: 0x468cc80
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_actionCreated)
            {
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            if (behaviourOwner.Transport == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            LocationActionDescriptionBase descr = player.References.LocationActions[_description.ActionId];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, new object[] { descr, context, behaviourOwner, behaviourOwner.Transport });
            location.Actions.AddAction(action);
            _actionCreated = true;
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x468cec0
        public GetOffTransportTreeNode()
        {
        }
    }
}
