// PORTED_CLASS: Assets.Core.Models.Shop.View.ShopInboxItemViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInboxItem;
using Extensions;

namespace Assets.Core.Models.Shop.View
{
    public class ShopInboxItemViewDescription : Description.Description
    {
        // PORTED_RVA: 0x5bc8f2c
        public string CachedObjectName { get; }

        // PORTED_RVA: 0x5bc8f34
        public bool IsOnTop { get; }

        // PORTED_RVA: 0x5bc8f3c
        public bool ShowAmount { get; }

        // PORTED_RVA: 0x5bc8f44
        public int TopPriority { get; }

        // PORTED_RVA: 0x5bc8f4c
        public string DialogId { get; }

        // PORTED_RVA: 0x5bc8f54
        public bool IsHideExpiringTime { get; }

        // PORTED_RVA: 0x5bc8f5c
        public bool IsNullMaterial { get; }

        // PORTED_RVA: 0x5bc8f64
        public bool IsHideButton { get; }

        // PORTED_RVA: 0x5bc8f6c
        public ShopInboxItemViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CachedObjectName = descrNode.GetString("cached_object_name", string.Empty);
            IsOnTop = descrNode.GetBool("on_top", false);
            ShowAmount = descrNode.GetBool("show_amount", true);
            TopPriority = descrNode.GetInt("top_priority", 999);
            DialogId = descrNode.GetString("dialog", string.Empty);
            IsHideExpiringTime = descrNode.GetBool("hide_expiring_time", false);
            IsNullMaterial = descrNode.GetBool("null_material", false);
            IsHideButton = descrNode.GetBool("hide_button", false);
        }

        // PORTED_RVA: 0x5bc9174
        public ICollection<string> GetItemTags(GameManager manager)
        {
            ShopInboxItemDescription inboxItemDescription = manager.References.ShopInboxItemsDescription.Items[Id];
            if (manager.References.InventoryStacks.TryGetValue(inboxItemDescription.StackId, out InventoryStackDescription stackDescription))
            {
                return stackDescription.Tags;
            }

            if (inboxItemDescription.InboxFilterTags.Count > 0)
            {
                return inboxItemDescription.InboxFilterTags;
            }

            return new List<string> { "others" };
        }
    }
}
