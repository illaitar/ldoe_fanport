// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.FailRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class FailRequirement : Requirement
    {
        // PORTED_RVA: 0x475f1d8
        public FailRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x475f240
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return ((Player)entity).IsNHats;
        }
    }
}
