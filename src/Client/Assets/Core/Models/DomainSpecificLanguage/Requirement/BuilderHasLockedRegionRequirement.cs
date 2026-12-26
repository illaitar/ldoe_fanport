// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BuilderHasLockedRegionRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BuilderHasLockedRegionRequirement : Requirement
    {
        // PORTED_RVA: 0x4752038
        public string LocationId { get; }

        // PORTED_RVA: 0x4752040
        public BuilderHasLockedRegionRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            LocationId = descrNode.GetString("location_id", "home");
        }

        // PORTED_RVA: 0x47520f4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.GlobalMap.TryGetLocation(LocationId, out LocationModel location) && location.BuilderModel != null)
            {
                return location.BuilderModel.HasLockedRegion();
            }
            return false;
        }
    }
}
