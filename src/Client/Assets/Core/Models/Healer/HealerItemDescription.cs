// PORTED_CLASS: Assets.Core.Models.Healer.HealerItemDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Healer
{
    public class HealerItemDescription
    {
        // PORTED_RVA: 0x5dc2958
        public float Weight { get; }

        // PORTED_RVA: 0x5dc2960
        public string ActionId { get; }

        // PORTED_RVA: 0x5dc2968
        public string BuffName { get; }

        // PORTED_RVA: 0x5dc2860
        public HealerItemDescription(IDictionary<string, object> descrNode)
        {
            Weight = descrNode.GetFloat("weight");
            ActionId = descrNode.GetString("actionId");
            BuffName = descrNode.GetString("buff_name");
        }
    }
}
