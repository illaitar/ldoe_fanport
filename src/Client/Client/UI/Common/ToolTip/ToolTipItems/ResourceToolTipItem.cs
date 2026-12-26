// PORTED_CLASS: Client.UI.Common.ToolTip.ToolTipItems.ResourceToolTipItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager.ModelViews;
using UnityEngine;

namespace Client.UI.Common.ToolTip.ToolTipItems
{
    public class ResourceToolTipItem : IToolTipItem
    {
        private readonly string _resourceId;

        // PORTED_RVA: 0x48ecf18
        public ResourceToolTipItem(string resourceId)
        {
            _resourceId = resourceId;
        }

        // PORTED_RVA: 0x48ed26c
        public void ShowToolTip(TooltipModelView tooltipModelView, Vector3 position, Vector3 offset)
        {
            tooltipModelView.ShowResourceTooltip(_resourceId, position, offset);
        }
    }
}
