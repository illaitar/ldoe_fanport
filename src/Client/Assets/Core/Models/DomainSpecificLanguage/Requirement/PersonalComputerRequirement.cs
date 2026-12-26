// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PersonalComputerRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PersonalComputerRequirement : Requirement
    {
        // PORTED_RVA: 0x476cf78
        public PersonalComputerRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x476cfdc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return false;
        }
    }
}
