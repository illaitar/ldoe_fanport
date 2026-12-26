// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BuyItems.Descriptions.BuyItemsDialogItemDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.BuyItems.Descriptions
{
    public class BuyItemsDialogItemDescription : Description
    {
        // PORTED_RVA: 0x4fa4f4c
        public string Speech { get; }

        // PORTED_RVA: 0x4fa4f54
        public string StackId { get; }

        // PORTED_RVA: 0x4fa4f5c
        public string ActionId { get; }

        // PORTED_RVA: 0x4fa4f64
        public string PriceLabel { get; }

        // PORTED_RVA: 0x4fa4f6c
        public string LockTerm { get; }

        // PORTED_RVA: 0x4fa4f74
        public string ResourceId { get; }

        // PORTED_RVA: 0x4fa4f7c
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x4fa4d5c
        public BuyItemsDialogItemDescription(IDictionary<string, object> node, string resourceId) : base(resourceId, node)
        {
            ResourceId = resourceId;
            Requirement = BuildTypedDescription<IRequirement>(node.TryGetNode("requirement"));
            Speech = node.GetString("speech", string.Empty);
            StackId = node.GetString("stack_id", string.Empty);
            ActionId = node.GetString("action_id", string.Empty);
            LockTerm = node.GetString("lock_term", string.Empty);
            PriceLabel = node.GetString("price_label", string.Empty);
        }
    }
}
