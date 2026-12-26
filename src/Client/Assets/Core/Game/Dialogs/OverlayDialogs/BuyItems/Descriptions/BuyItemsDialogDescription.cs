// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BuyItems.Descriptions.BuyItemsDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.BuyItems.Descriptions
{
    public class BuyItemsDialogDescription
    {
        // PORTED_RVA: 0x4fa4d3c
        public string ResourceId { get; }

        // PORTED_RVA: 0x4fa4d44
        public string ShopPackId { get; }

        // PORTED_RVA: 0x4fa4d4c
        public string CurrencyNotifyDialogId { get; }

        // PORTED_RVA: 0x4fa4d54
        public List<BuyItemsDialogItemDescription> Items { get; }

        // PORTED_RVA: 0x4fa3524
        public BuyItemsDialogDescription(IDictionary<string, object> node)
        {
            ResourceId = node.GetString("resource_id", string.Empty);
            ShopPackId = node.GetString("shop_pack_id", string.Empty);
            CurrencyNotifyDialogId = node.GetString("currency_notify_dialog_id", string.Empty);
            IList<IDictionary<string, object>> items = node.GetNodeList("items");
            Items = new List<BuyItemsDialogItemDescription>(items.Count);
            foreach (IDictionary<string, object> item in items)
            {
                Items.Add(new BuyItemsDialogItemDescription(item, ResourceId));
            }
        }
    }
}
