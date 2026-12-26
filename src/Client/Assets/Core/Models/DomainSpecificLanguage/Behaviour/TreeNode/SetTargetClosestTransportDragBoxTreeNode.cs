// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetTargetClosestTransportDragBoxTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetTargetClosestTransportDragBoxTreeNode : BehaviourTreeNode<SetTargetClosestTransportDragBoxTreeNodeDescription>
    {
        // PORTED_RVA: 0x469f378
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (behaviourOwner.Inventories.IsEmpty())
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            TransportUsePointModel closest = null;
            float minSqrDistance = float.MaxValue;
            foreach (TransportModel transport in player.Transport.GetAllTransport())
            {
                if (!string.IsNullOrEmpty(_description.TransportType) && transport.TransportType != _description.TransportType)
                {
                    continue;
                }

                if (transport.TransportDragBoxModel == null)
                {
                    continue;
                }

                if ((location.LocationTransports.Contains(transport) || transport.IsSpawnedOnLocation) && transport.HasFreeDragBoxSlot())
                {
                    float sqrDistance = (behaviourOwner.Position - transport.TransportDragBoxModel.Position).sqrMagnitude;
                    if (sqrDistance < minSqrDistance)
                    {
                        minSqrDistance = sqrDistance;
                        closest = transport.TransportDragBoxModel;
                    }
                }
            }

            if (closest == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            behaviourOwner.UseTarget.Item = closest;
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469f888
        public SetTargetClosestTransportDragBoxTreeNode()
        {
        }
    }
}
