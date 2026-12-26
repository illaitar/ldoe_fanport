// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BestRewards.BestRewardsViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.BestRewards
{
    public class BestRewardsViewDescription
    {
        // PORTED_RVA: 0x4fa933c
        public string HeaderCaption { get; }

        // PORTED_RVA: 0x4fa9344
        public List<BestRewardsItemViewDescription> Items { get; }

        // PORTED_RVA: 0x4fa87bc
        public BestRewardsViewDescription(IDictionary<string, object> node)
        {
            HeaderCaption = node.GetString("header_caption", string.Empty);
            IList<IDictionary<string, object>> items = node.GetNodeList("items");
            Items = new List<BestRewardsItemViewDescription>();
            foreach (IDictionary<string, object> item in items)
            {
                Items.Add(new BestRewardsItemViewDescription(item));
            }
        }
    }
}
