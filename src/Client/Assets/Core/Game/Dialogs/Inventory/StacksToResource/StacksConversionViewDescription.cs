// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StacksToResource.StacksConversionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.StacksToResource
{
    public class StacksConversionViewDescription
    {
        // PORTED_RVA: 0x50993a0
        public string HeaderCaption { get; }

        // PORTED_RVA: 0x50993a8
        public string HeaderImage { get; }

        // PORTED_RVA: 0x50993b0
        public string PointsCounterLabel { get; }

        // PORTED_RVA: 0x50993b8
        public string ActionId { get; }

        // PORTED_RVA: 0x50993c0
        public string ResourceId { get; }

        // PORTED_RVA: 0x50993c8
        public string ConverterGroupId { get; }

        // PORTED_RVA: 0x50993d0
        public List<string> PriceStackIds { get; }

        // PORTED_RVA: 0x50993d8
        public StacksConversionViewDescription(IDictionary<string, object> descrNode)
        {
            HeaderCaption = descrNode.GetString("header_caption", string.Empty);
            HeaderImage = descrNode.GetString("header_image", string.Empty);
            PointsCounterLabel = descrNode.GetString("points_counter_label", string.Empty);
            ActionId = descrNode.GetString("action_id", string.Empty);
            ResourceId = descrNode.GetString("resource_id", string.Empty);
            ConverterGroupId = descrNode.GetString("converter_group_id", string.Empty);
            PriceStackIds = descrNode.GetStringList("price_stack_ids");
        }
    }
}
