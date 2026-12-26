// PORTED_CLASS: Assets.Core.Models.Resources.Description.ExpiringResourceDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Resources.Description
{
    public class ExpiringResourceDescription : ResourceDescription
    {
        // PORTED_RVA: 0x5c3f104
        public ITimeSpanDescription TimeSpan { get; }

        // PORTED_RVA: 0x5c3f10c
        public ExpiringResourceDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TimeSpan = BuildTypedDescription<ITimeSpanDescription>(descrNode.GetNode("timespan"));
        }
    }
}
