// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DetectTransportDragBoxBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DetectTransportDragBoxBehaviourNodeCondition : BehaviourNodeCondition<DetectTransportDragBoxBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46bdedc
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (_description.Radius <= 0f || behaviourOwner.DragBox.IsEmpty())
            {
                return false;
            }

            float radius = _description.Radius;
            foreach (TransportModel transport in player.Transport.GetAllTransport())
            {
                if (!string.IsNullOrEmpty(_description.TransportType) && transport.TransportType != _description.TransportType)
                {
                    continue;
                }

                if (transport.TransportDragBoxModel != null && (location.LocationTransports.Contains(transport) || transport.IsSpawnedOnLocation) && CanPlaceAnyCarriedBox(behaviourOwner, transport))
                {
                    if ((behaviourOwner.Position - transport.TransportDragBoxModel.Position).sqrMagnitude <= radius * radius)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46be3bc
        private static bool CanPlaceAnyCarriedBox(CharacterModel behaviourOwner, TransportModel transportModel)
        {
            foreach (IInventoryCell cell in behaviourOwner.DragBox.Cells)
            {
                if (!cell.IsEmpty() && transportModel.CanPlaceCarriedDragBox(cell.Stack))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46be7fc
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46be800
        public DetectTransportDragBoxBehaviourNodeCondition()
        {
        }
    }
}
