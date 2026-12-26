// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TriggerLocationRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TriggerLocationRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _triggerId;

        // PORTED_RVA: 0x477d820
        public TriggerLocationRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _triggerId = global::Extensions.RawNodeExtension.GetString(descrNode, "trigger_id", string.Empty);
        }

        // PORTED_RVA: 0x477db20
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Users.LocationModel location = entity as global::Assets.Core.Models.Users.LocationModel ?? entity.Context.Location;
            if (location == null)
            {
                return false;
            }
            return location.CheckTrigger(GetTriggerId(location, entity, arguments));
        }

        // PORTED_RVA: 0x477dc40
        protected virtual string GetTriggerId(global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments)
        {
            return _triggerId;
        }
    }
}
