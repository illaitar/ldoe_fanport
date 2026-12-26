// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.GachaPreviewRewardCellDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class GachaPreviewRewardCellDescription
    {
        public string TitleTerm { get; }
        public string Description { get; }
        public string StackId { get; }
        public string Icon { get; }
        public int Count { get; }
        public int RarityState { get; }

        public GachaPreviewRewardCellDescription(IDictionary<string, object> node)
        {
            TitleTerm = node.GetString("title", string.Empty);
            Description = node.GetString("description", string.Empty);
            StackId = node.GetString("stack", string.Empty);
            Icon = node.GetString("icon", string.Empty);
            Count = node.GetInt("count", 0);
            RarityState = node.GetInt("rarity_state", 0);
        }
    }
}
