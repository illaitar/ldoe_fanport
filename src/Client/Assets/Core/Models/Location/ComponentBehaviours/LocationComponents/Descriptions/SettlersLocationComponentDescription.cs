// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions.SettlersLocationComponentDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions
{
    public class SettlersLocationComponentDescription : LocationComponentDescriptionBase
    {
        // PORTED_RVA: 0x5d3e148
        public int SettlersMaxAmount { get; }

        // PORTED_RVA: 0x5d3e150
        public SettlersLocationComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SettlersMaxAmount = descrNode.GetInt("settlers_max_amount", 0);
        }
    }
}
