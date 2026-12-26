// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.FalseRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class FalseRequirement : Requirement
    {
        // PORTED_RVA: 0x475f2c0
        public FalseRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x475f328
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return false;
        }
    }
}
