// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.InsideLocationRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class InsideLocationRequirement : Requirement
    {
        // PORTED_RVA: 0x4763ecc
        public InsideLocationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4763f34
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<GlobalMapMovement>("global_map").IsInsideLocation;
        }
    }
}
