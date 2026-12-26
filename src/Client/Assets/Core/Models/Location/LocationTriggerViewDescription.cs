// PORTED_CLASS: Assets.Core.Models.Location.LocationTriggerViewDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public class LocationTriggerViewDescription
    {
        // PORTED_RVA: 0x5d0ccf4
        public string LocationTriggerViewId { get; }
        // PORTED_RVA: 0x5d0ccfc
        public string TriggerId { get; }
        // PORTED_RVA: 0x5d0cd04
        public string RequirementId { get; }
        // PORTED_RVA: 0x5d0cd0c
        public string PlayerRequirementId { get; }
        // PORTED_RVA: 0x5d0cd14
        public Vector3 Position { get; }

        // PORTED_RVA: 0x5d0cd20
        public LocationTriggerViewDescription(IDictionary<string, object> descrNode)
        {
            LocationTriggerViewId = descrNode.GetString("location_trigger_view_id", string.Empty);
            TriggerId = descrNode.GetString("trigger_id", string.Empty);
            RequirementId = descrNode.GetString("requirement_id", string.Empty);
            PlayerRequirementId = descrNode.GetString("player_requirement_id", string.Empty);
            Position = descrNode.GetVector3("position", Vector3.zero);
        }
    }
}
