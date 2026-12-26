// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.GlobalMapEventRequirement
using System.Collections.Generic;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class GlobalMapEventRequirement : Requirement
    {
        private readonly string _event;
        private readonly string _location;

        // PORTED_RVA: 0x47615e0
        public string Event => _event;

        // PORTED_RVA: 0x47615e8
        public string Location => _location;

        // PORTED_RVA: 0x47614f4
        public GlobalMapEventRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _event = descrNode.GetString("event", "");
            _location = descrNode.GetString("location", "");
        }

        // PORTED_RVA: 0x47615f0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            GlobalMapMovement globalMap = entity.Get<GlobalMapMovement>("global_map");
            IGlobalMapEvent mapEvent = globalMap.Events[_event];
            if (mapEvent.MapLocation != globalMap.GlobalMapDescription.Locations[_location])
            {
                return false;
            }
            return mapEvent.IsVisible;
        }
    }
}
