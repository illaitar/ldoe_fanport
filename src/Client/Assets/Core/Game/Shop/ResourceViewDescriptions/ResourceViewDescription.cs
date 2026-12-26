// PORTED_CLASS: Assets.Core.Game.Shop.ResourceViewDescriptions.ResourceViewDescription
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Shop.ResourceViewDescriptions
{
    public class ResourceViewDescription : Description
    {
        public string Icon { get; }
        public string IconSmall { get; }
        public string Material { get; }
        public string Name { get; }
        public string Description { get; }
        public string AmountFormatter { get; }
        public bool ShowInStatsDialog { get; }
        public string TooltipCaption { get; }
        public string TooltipDescription { get; }
        public string StatId { get; }
        public string StatType { get; }
        public bool IsInteger { get; }

        // PORTED_RVA: 0x48f7700
        public ResourceViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Icon = descrNode.GetString("icon", "");
            IconSmall = descrNode.GetString("icon_small", "");
            Material = descrNode.GetString("material", "");
            Name = descrNode.GetString("name", "");
            Description = descrNode.GetString("description", "");
            AmountFormatter = descrNode.GetString("amount_formatter", "");
            ShowInStatsDialog = descrNode.GetBool("show_in_stats_dialog", false);
            TooltipCaption = descrNode.GetString("tooltip_caption", "");
            TooltipDescription = descrNode.GetString("tooltip_description", "");
            StatId = descrNode.GetString("stat_id", "");
            StatType = descrNode.GetString("stat_type", "");
            IsInteger = descrNode.GetBool("is_integer", true);
        }

        // PORTED_RVA: 0x48f7a0c
        public SingleRewardInfo AsSingleRewardInfo(double? amount = null)
        {
            return new SingleRewardInfo(
                Id,
                Icon,
                amount.GetValueOrDefault(),
                Name,
                Description,
                null,
                amount.HasValue,
                null,
                null,
                null);
        }
    }
}
