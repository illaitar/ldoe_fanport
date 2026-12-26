// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ThereAreBuildingsOnLocationRequirement
using System.Linq;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ThereAreBuildingsOnLocationRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly global::System.Collections.Generic.HashSet<string> _buildings;

        // PORTED_RVA: 0x477b4e4
        public string Location { get; }

        // PORTED_RVA: 0x477b4ec
        public ThereAreBuildingsOnLocationRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Location = global::Extensions.RawNodeExtension.GetString(descrNode, "location", "home");
            _buildings = global::Extensions.RawNodeExtension.GetHashSetString(descrNode, "buildings");
        }

        // PORTED_RVA: 0x477b5d0
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (entity.Context.GlobalMap.TryGetLocation(Location, out global::Assets.Core.Models.Users.LocationModel location) && location.BuilderModel != null)
            {
                return location.BuilderModel.IterateBuildings().Any(building => _buildings.Contains(building.Id));
            }
            return false;
        }
    }
}
