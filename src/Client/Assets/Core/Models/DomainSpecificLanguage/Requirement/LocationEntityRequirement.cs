// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LocationEntityRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class LocationEntityRequirement : Requirement, IWrappedRequirement, IRequirement, ITyped
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x4768890
        public LocationEntityRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
        }

        // PORTED_RVA: 0x476894c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return _requirement.Check(GetEntity(entity, arguments), arguments);
        }

        // PORTED_RVA: 0x4768b60
        public IRequirement GetWrappedRequirement(IArguments arguments = null)
        {
            return _requirement;
        }

        // PORTED_RVA: 0x4768a14
        public IEntity GetEntity(IEntity entity, IArguments arguments = null)
        {
            return arguments?.GetEntity("location") ?? entity.Context.LocationsManager.Current;
        }
    }
}
