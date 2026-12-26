// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CreateLyingObjectReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CreateLyingObjectReward : Reward
    {
        private readonly string _objectId;
        private readonly KeyValuePair<string, object>[] _set;
        private readonly ILabel _relativeToPointOfInterestId;
        private readonly ILabel _setPositionToPointOfInterestEntranceSlot;

        // PORTED_RVA: 0x46e1d90
        public CreateLyingObjectReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _objectId = descrNode.GetString("object_id", "");
            _set = RawNodeSnapshot.Snapshot(descrNode.GetNode("set"));
            _relativeToPointOfInterestId = BuildTyped<ILabel>(descrNode.GetValue("relative_to_point_of_interest_id", ""));
            _setPositionToPointOfInterestEntranceSlot = BuildTyped<ILabel>(descrNode.GetValue("set_position_to_point_of_interest_entrance_slot", ""));
        }

        // PORTED_RVA: 0x46e1fc8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)entity;
            LocationObjectDescription description = location.Context.References.LocationObjectDescriptions[_objectId];
            string pointOfInterestId = _relativeToPointOfInterestId.GetLabel(location, arguments);
            Dictionary<string, object> setNode = RawNodeSnapshot.BuildMutableDictionary(_set);
            Vector3 position = GetLyingObjectPosition(location, arguments, pointOfInterestId, setNode);
            float rotation = location.AdjustRotationRelativeToPointOfInterest(setNode.GetVector3("rotation").y, pointOfInterestId);
            string uId = location.LocationObjects.GetNewUniqueIndex();
            LyingObjectModel lyingObject = new LyingObjectModel(uId, location.Context, description, setNode, position, new Vector3(0f, rotation, 0f));
            location.LocationObjects.AddItem(lyingObject, lyingObject.UId, setNode);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46e2390
        private Vector3 GetLyingObjectPosition(LocationModel locationModel, IArguments arguments, string relativeToPointOfInterestId, IDictionary<string, object> setNode)
        {
            string entranceSlot = _setPositionToPointOfInterestEntranceSlot.GetLabel(locationModel, arguments);
            if (!string.IsNullOrEmpty(entranceSlot))
            {
                return locationModel.ActiveMajorMinorPointsOfInterests[relativeToPointOfInterestId].EntranceSlots[entranceSlot];
            }

            Vector3 position = setNode.GetVector3("position");
            if (!string.IsNullOrEmpty(relativeToPointOfInterestId))
            {
                if (locationModel.ActiveMajorMinorPointsOfInterests.TryGetValue(relativeToPointOfInterestId, out MajorMinorPointOfInterestModel majorMinor))
                {
                    position = majorMinor.AdjustPosition(position);
                }
                else if (locationModel.ActiveUltraMinorPointsOfInterests.TryGetValue(relativeToPointOfInterestId, out UltraMinorPointOfInterestModel ultraMinor))
                {
                    position = ultraMinor.AdjustPosition(position);
                }
            }
            return position;
        }
    }
}
