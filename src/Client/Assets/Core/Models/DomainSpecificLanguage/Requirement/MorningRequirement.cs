// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.MorningRequirement
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class MorningRequirement : Requirement
    {
        // PORTED_RVA: 0x476ac14
        public MorningRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x476ac78
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return GameManager.Instance.DayNightTimeManager.CurrentState == DayNightState.Morning;
        }
    }
}
