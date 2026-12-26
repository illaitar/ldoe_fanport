// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SimplePathLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SimplePathLocationActionDescription : LocationActionDescriptionBase
    {
        public float Indent
        {
            // PORTED_RVA: 0x45e3380
            get;
        }

        // PORTED_RVA: 0x45de760
        public SimplePathLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Indent = descrNode.GetFloat("indent", 0.5f);
        }
    }
}
