// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.SelectedBuildingRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class SelectedBuildingRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly global::System.Collections.Generic.HashSet<string> _buildings;

        // PORTED_RVA: 0x4777438
        public SelectedBuildingRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _buildings = global::Extensions.RawNodeExtension.GetHashSetString(descrNode, "buildings");
        }

        // PORTED_RVA: 0x47774d0
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Builder.Building.IBuilding building = entity.Context.ModelView.BuilderModeModelView.SelectedBuilding.Item;
            return building != null && _buildings.Contains(building.Id);
        }
    }
}
