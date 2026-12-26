// PORTED_CLASS: Client.UI.Common.ToolTip.ToolTipItems.SimpleStackToolTipItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager.ModelViews;
using UnityEngine;

namespace Client.UI.Common.ToolTip.ToolTipItems
{
    public class SimpleStackToolTipItem : IToolTipItem
    {
        private readonly string _stackId;

        // PORTED_RVA: 0x48ece6c
        public SimpleStackToolTipItem(string stackId)
        {
            _stackId = stackId;
        }

        // PORTED_RVA: 0x48ed2b0
        public void ShowToolTip(TooltipModelView tooltipModelView, Vector3 position, Vector3 offset)
        {
            tooltipModelView.ShowSimpleStackTooltip(_stackId, position, offset);
        }
    }
}
