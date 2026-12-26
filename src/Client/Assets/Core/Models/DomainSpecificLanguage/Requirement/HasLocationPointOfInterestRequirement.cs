// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.HasLocationPointOfInterestRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class HasLocationPointOfInterestRequirement : Requirement
    {
        private readonly string _pointId;

        // PORTED_RVA: 0x47628e0
        public HasLocationPointOfInterestRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _pointId = descrNode.GetString("point_id", "");
        }

        // PORTED_RVA: 0x4762994
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.Location == null)
            {
                return false;
            }
            return entity.Context.Location.CheckPointOfInterest(_pointId);
        }
    }
}
