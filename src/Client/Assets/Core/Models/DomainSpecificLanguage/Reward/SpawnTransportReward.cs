// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SpawnTransportReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SpawnTransportReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _transport;
        private readonly KeyValuePair<string, object>[] _node;
        private readonly string _locationObjectId;
        private readonly ILabel _relativeToPointOfInterestId;
        private readonly ILabel _setPositionToPointOfInterestEntranceSlot;

        // PORTED_RVA: 0x472cf5c
        public SpawnTransportReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _transport = descrNode.GetString("transport", string.Empty);
            _locationObjectId = descrNode.GetString("location_object_id", _transport);
            _node = RawNodeSnapshot.Snapshot(descrNode.GetNode("node"));
            _relativeToPointOfInterestId = BuildTyped<ILabel>(descrNode.GetValue("relative_to_point_of_interest_id", string.Empty));
            _setPositionToPointOfInterestEntranceSlot = BuildTyped<ILabel>(descrNode.GetValue("set_position_to_point_of_interest_entrance_slot", string.Empty));
        }

        // PORTED_RVA: 0x472d1d0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)entity;
            TransportDescription description = ((IEntity)location).Context.References.Transport[_transport];
            string relativeToPoiId = _relativeToPointOfInterestId.GetLabel(location, arguments);
            IDictionary<string, object> node = RawNodeSnapshot.BuildMutableDictionary(_node);
            Vector3 position = GetTransportPosition(location, arguments, relativeToPoiId, node);
            float rotationY = location.AdjustRotationRelativeToPointOfInterest(node.GetVector3("rotation", Vector3.zero).y, relativeToPoiId);
            TransportModel transport = new TransportModel(
                _locationObjectId,
                ((IEntity)location).Context.Player.Context,
                description,
                node,
                position,
                new Vector3(0f, rotationY, 0f),
                false);
            location.LocationTransports.AddItem(transport, string.Empty, node);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x472d590
        private Vector3 GetTransportPosition(LocationModel locationModel, IArguments arguments, string relativeToPointOfInterestId, IDictionary<string, object> node)
        {
            string entranceSlotId = _setPositionToPointOfInterestEntranceSlot.GetLabel(locationModel, arguments);
            if (string.IsNullOrEmpty(entranceSlotId))
            {
                return locationModel.AdjustPositionRelativeToPointOfInterest(node.GetVector3("position", Vector3.zero), relativeToPointOfInterestId, true);
            }

            return locationModel.GetPointOfInterestEntranceSlot(relativeToPointOfInterestId, entranceSlotId);
        }
    }
}
