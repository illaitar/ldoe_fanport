// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.UseGeneratorPlacerLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class UseGeneratorPlacerLocationActionDescription : DelayLocationActionDescription
    {
        public string TriggerId
        {
            // PORTED_RVA: 0x45e6de8
            get;
        }

        // PORTED_RVA: 0x45e6df0
        public UseGeneratorPlacerLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TriggerId = descrNode.GetString("trigger_id");
        }
    }
}
