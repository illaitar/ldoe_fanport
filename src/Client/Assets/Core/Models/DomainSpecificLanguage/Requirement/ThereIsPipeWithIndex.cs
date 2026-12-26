// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ThereIsPipeWithIndex
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ThereIsPipeWithIndex : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly int _index;

        // PORTED_RVA: 0x477b8e4
        public string LocationId { get; }

        // PORTED_RVA: 0x477b8ec
        public string PipeLocationComponentId { get; }

        // PORTED_RVA: 0x477b8f4
        public ThereIsPipeWithIndex(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            LocationId = global::Extensions.RawNodeExtension.GetString(descrNode, "location_id", string.Empty);
            PipeLocationComponentId = global::Extensions.RawNodeExtension.GetString(descrNode, "pipe_location_component_id", string.Empty);
            _index = global::Extensions.RawNodeExtension.GetInt(descrNode, "index", 0);
        }

        // PORTED_RVA: 0x477ba14
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (!entity.Context.GlobalMap.TryGetLocation(LocationId, out global::Assets.Core.Models.Users.LocationModel location))
            {
                return false;
            }

            if (!location.LocationComponents.TryGetLocationComponent(PipeLocationComponentId, out global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.BuilderPipesLocationComponent component))
            {
                return false;
            }

            return component.GetPipeStatus(_index) == global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.PipeStatus.Exist;
        }
    }
}
