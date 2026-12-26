// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.DayRequirement
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class DayRequirement : Requirement
    {
        // PORTED_RVA: 0x475811c
        public DayRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4758184
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return GameManager.Instance.DayNightTimeManager.CurrentState == DayNightState.Day;
        }
    }
}
