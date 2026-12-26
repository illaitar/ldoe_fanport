// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ContinuousLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ContinuousLocationActionDescription : LocationActionDescriptionBase
    {
        public virtual float Duration
        {
            // PORTED_RVA: 0x45da990
            get;
        }

        // PORTED_RVA: 0x45da998
        public ContinuousLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Duration = descrNode.GetFloat("duration");
        }
    }
}
