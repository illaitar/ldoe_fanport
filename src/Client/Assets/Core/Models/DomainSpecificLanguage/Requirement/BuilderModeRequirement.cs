// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BuilderModeRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BuilderModeRequirement : Requirement
    {
        // PORTED_RVA: 0x475265c
        public BuilderModeRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47526c4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.ModelView.BuilderModeModelView.IsBuilderMode;
        }
    }
}
