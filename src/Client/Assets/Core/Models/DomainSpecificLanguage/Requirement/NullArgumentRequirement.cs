// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.NullArgumentRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class NullArgumentRequirement : Requirement
    {
        // PORTED_RVA: 0x476b2b4
        public NullArgumentRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x476b318
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return arguments == null;
        }
    }
}
