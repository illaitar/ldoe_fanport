// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CreateLocationObjectReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public abstract class CreateLocationObjectReward : Reward
    {
        protected readonly Dictionary<string, object> SetNode;
        protected readonly ILabel RelativeToPointOfInterestId;
        protected readonly ILabel SetPositionToPointOfInterestEntranceSlot;

        // PORTED_RVA: 0x46e0314
        protected CreateLocationObjectReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            SetNode = RawNodeSnapshot.BuildMutableDictionary(RawNodeSnapshot.Snapshot(descrNode.GetNode("set")));
            RelativeToPointOfInterestId = BuildTyped<ILabel>(descrNode.GetValue("relative_to_point_of_interest_id", ""));
            SetPositionToPointOfInterestEntranceSlot = BuildTyped<ILabel>(descrNode.GetValue("set_position_to_point_of_interest_entrance_slot", ""));
        }

        // PORTED_RVA: 0x46e06f0
        protected Vector3 GetLocationObjectPosition(LocationModel locationModel, IArguments arguments, string relativeToPointOfInterestId)
        {
            string entranceSlot = SetPositionToPointOfInterestEntranceSlot.GetLabel(locationModel, arguments);
            if (!string.IsNullOrEmpty(entranceSlot))
            {
                return locationModel.ActiveMajorMinorPointsOfInterests[relativeToPointOfInterestId].EntranceSlots[entranceSlot];
            }

            Vector3 position = SetNode.GetVector3("position");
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
