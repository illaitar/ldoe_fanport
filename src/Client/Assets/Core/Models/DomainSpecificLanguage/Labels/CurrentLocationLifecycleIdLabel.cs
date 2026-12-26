// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.CurrentLocationLifecycleIdLabel
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class CurrentLocationLifecycleIdLabel : ILabel
    {
        // PORTED_RVA: 0x4670530
        public CurrentLocationLifecycleIdLabel(IDictionary<string, object> descrNode)
        {
        }

        // PORTED_RVA: 0x4670538
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            return entity.Context.Location != null ? entity.Context.Location.LifecycleId : string.Empty;
        }
    }
}
