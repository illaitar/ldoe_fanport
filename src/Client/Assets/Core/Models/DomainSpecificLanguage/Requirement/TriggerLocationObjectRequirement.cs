// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TriggerLocationObjectRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TriggerLocationObjectRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TriggerLocationRequirement
    {
        private readonly string _componentId;

        // PORTED_RVA: 0x477d794
        public TriggerLocationObjectRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _componentId = global::Extensions.RawNodeExtension.GetString(descrNode, "component_id", string.Empty);
        }

        // PORTED_RVA: 0x477d8d0
        protected override string GetTriggerId(global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            if (arguments != null && arguments.ContainsKey("location_object"))
            {
                global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject = (global::Assets.Core.Models.Users.LocationObject.LocationObjectModel)arguments.GetObject("location_object");
                return locationObject.Description.Components.Get<global::Assets.Core.Models.Users.ObjectComponents.ITriggerComponentDescription>(_componentId).GetTriggerId(location, locationObject);
            }

            return base.GetTriggerId(location, entity, arguments);
        }
    }
}
