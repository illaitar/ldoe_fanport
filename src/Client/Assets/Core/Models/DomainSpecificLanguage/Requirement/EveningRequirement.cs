// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EveningRequirement
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class EveningRequirement : Requirement
    {
        // PORTED_RVA: 0x475c29c
        public EveningRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x475c304
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return GameManager.Instance.DayNightTimeManager.CurrentState == DayNightState.Evening;
        }
    }
}
