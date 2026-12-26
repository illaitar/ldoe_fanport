// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.NightRequirement
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class NightRequirement : Requirement
    {
        // PORTED_RVA: 0x476af64
        public NightRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x476afc8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return GameManager.Instance.DayNightTimeManager.CurrentState == DayNightState.Night;
        }
    }
}
