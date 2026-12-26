// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LocationsRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class LocationsRequirement : Requirement
    {
        private readonly string _location1Argument;
        private readonly string _location2Argument;

        // PORTED_RVA: 0x4769de8
        public LocationsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _location1Argument = descrNode.GetString("location_1_argument", "");
            _location2Argument = descrNode.GetString("location_2_argument", "");
        }

        // PORTED_RVA: 0x4769ed0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return arguments.GetEntity(_location1Argument) == arguments.GetEntity(_location2Argument);
        }
    }
}
