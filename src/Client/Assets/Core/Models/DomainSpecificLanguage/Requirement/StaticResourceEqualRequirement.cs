// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.StaticResourceEqualRequirement
using System;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class StaticResourceEqualRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.ResourceRequirement
    {
        // PORTED_RVA: 0x4779674
        public StaticResourceEqualRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4779678
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Resources.IResource resource = GetResource(entity, arguments);
            return Math.Abs(resource.GetAmount() - _amount.GetValue()) < 0.01f;
        }
    }
}
