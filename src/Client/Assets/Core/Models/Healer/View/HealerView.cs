// PORTED_CLASS: Assets.Core.Models.Healer.View.HealerView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Healer.View
{
    public class HealerView : Description.Description
    {
        // PORTED_RVA: 0x5dc455c
        // PORTED_RVA: 0x5dc4564
        public double Duration { get; private set; }

        // PORTED_RVA: 0x5dc456c
        // PORTED_RVA: 0x5dc4574
        public List<HealerItemView> Items { get; private set; }

        // PORTED_RVA: 0x5dc457c
        public HealerView(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Duration = descrNode.GetDouble("duration");
            Items = new List<HealerItemView>();
            foreach (IDictionary<string, object> itemNode in descrNode.GetNodeList("items"))
            {
                Items.Add(new HealerItemView(itemNode));
            }
        }
    }
}
