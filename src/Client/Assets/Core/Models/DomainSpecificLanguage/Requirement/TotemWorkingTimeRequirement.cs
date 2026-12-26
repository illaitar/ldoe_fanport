// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TotemWorkingTimeRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TotemWorkingTimeRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly double _time;

        // PORTED_RVA: 0x477c33c
        public TotemWorkingTimeRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _time = global::Extensions.RawNodeExtension.GetDouble(descrNode, "time");
        }

        // PORTED_RVA: 0x477c3d0
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Builder.Workbench.TotemWorkbench workbench = (global::Assets.Core.Models.Builder.Workbench.TotemWorkbench)entity;
            return workbench.WorkingTime >= _time;
        }
    }
}
