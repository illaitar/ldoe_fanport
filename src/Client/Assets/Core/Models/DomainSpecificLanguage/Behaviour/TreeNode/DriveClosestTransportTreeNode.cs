// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DriveClosestTransportTreeNode
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DriveClosestTransportTreeNode : BehaviourTreeNode<GetOnClosestTransportTreeNodeDescription>
    {
        private bool _actionCreated;

        // PORTED_RVA: 0x46857f4
        public DriveClosestTransportTreeNode()
        {
        }

        // PORTED_RVA: 0x4685244
        protected override void OnInit()
        {
            _actionCreated = false;
        }

        // PORTED_RVA: 0x468524c
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_actionCreated)
            {
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            TransportModel transport = FindTransport(player, location, behaviourOwner);
            ILocationAction sitAction = GetSitAction(transport, behaviourOwner, context);
            if (sitAction == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            location.Actions.AddAction(sitAction);
            _actionCreated = true;
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x46852d0
        private TransportModel FindTransport(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            foreach (TransportModel transport in location.LocationTransports)
            {
                if (transport.Id == _description.Transport)
                {
                    return transport;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4685560
        public ILocationAction GetSitAction(TransportModel transportModel, CharacterModel behaviourOwner, BattleContext context)
        {
            if (transportModel == null)
            {
                return null;
            }

            string actionId;
            if (transportModel.TransportType == "motorcycle")
            {
                actionId = "sit_on_bike";
            }
            else if (transportModel.TransportType == "atv")
            {
                actionId = "get_on_atv";
            }
            else
            {
                return null;
            }

            LocationActionDescriptionBase descr = context.References.LocationActions[actionId];
            return FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, behaviourOwner, transportModel);
        }
    }
}
