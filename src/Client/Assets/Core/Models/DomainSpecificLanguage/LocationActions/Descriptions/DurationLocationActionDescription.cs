// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.DurationLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class DurationLocationActionDescription : LocationActionDescriptionBase
    {
        public float Duration
        {
            // PORTED_RVA: 0x45dbe80
            get;
            // PORTED_RVA: 0x45dbe88
            private set;
        }

        // PORTED_RVA: 0x45dbe90
        public DurationLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Duration = descrNode.GetFloat("duration");
        }
    }
}
