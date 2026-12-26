// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.MobileRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class MobileRequirement : Requirement
    {
        // PORTED_RVA: 0x476aba8
        public MobileRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x476ac0c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return true;
        }
    }
}
