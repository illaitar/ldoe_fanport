// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.HealerCompleteRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Healer;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class HealerCompleteRequirement : Requirement
    {
        // PORTED_RVA: 0x4763690
        public HealerCompleteRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47636f8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<IPlayerHealerModel>("healer").Completed;
        }
    }
}
