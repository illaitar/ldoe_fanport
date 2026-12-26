// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.FirstLocationEnterRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class FirstLocationEnterRequirement : Requirement
    {
        // PORTED_RVA: 0x475f510
        public FirstLocationEnterRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x475f578
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<GlobalMapMovement>("global_map").IsFirstLocationEnter;
        }
    }
}
