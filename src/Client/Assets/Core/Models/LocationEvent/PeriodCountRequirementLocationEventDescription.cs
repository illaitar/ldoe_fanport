// PORTED_CLASS: Assets.Core.Models.LocationEvent.PeriodCountRequirementLocationEventDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public class PeriodCountRequirementLocationEventDescription : PeriodRequirementLocationEventDescription
    {
        private readonly IAmount _count;

        // PORTED_RVA: 0x5ce95f8
        public IAmount Count => _count;

        // PORTED_RVA: 0x5ce93e8
        public PeriodCountRequirementLocationEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _count = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("count", (object)0) });
        }
    }
}
