// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LocationTransportRequirement
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class LocationTransportRequirement : Requirement
    {
        private readonly string _transport;
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x4769a68
        public LocationTransportRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
            _transport = descrNode.GetString("transport", "motorcycle");
        }

        // PORTED_RVA: 0x4769c68
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return _requirement.Check(entity.Context.Location.LocationTransports[_transport].First(), arguments);
        }
    }
}
