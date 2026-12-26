// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TrueRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TrueRequirement : Requirement
    {
        // PORTED_RVA: 0x477548c
        public TrueRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x477ea40
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return true;
        }
    }
}
