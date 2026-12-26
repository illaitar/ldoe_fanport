// PORTED_CLASS: Assets.Core.Models.Healer.HealerDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.Healer
{
    public class HealerDescription : Description.Description, IHealerDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5dc2364
        public List<HealerItemDescription> Items { get; } = new List<HealerItemDescription>();

        // PORTED_RVA: 0x5dc236c
        public string SyncItemActionId { get; }

        // PORTED_RVA: 0x5dc2374
        public string SyncConverterId { get; }

        // PORTED_RVA: 0x5dc237c
        public string AdsId { get; }

        // PORTED_RVA: 0x5dc2384
        public int MaxOldItemsInReroll { get; }

        // PORTED_RVA: 0x5dc238c
        public HealerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            foreach (IDictionary<string, object> itemNode in descrNode.GetNodeList("items"))
            {
                Items.Add(new HealerItemDescription(itemNode));
            }
            SyncItemActionId = descrNode.GetString("sync_action_id");
            SyncConverterId = descrNode.GetString("sync_converter_id");
            AdsId = descrNode.GetString("ads_id");
            MaxOldItemsInReroll = descrNode.GetInt("max_old_items_in_reroll");
        }
    }
}
