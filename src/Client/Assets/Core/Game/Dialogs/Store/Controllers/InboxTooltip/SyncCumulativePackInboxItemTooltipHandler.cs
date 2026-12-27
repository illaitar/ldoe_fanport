// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip.SyncCumulativePackInboxItemTooltipHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;
using Assets.Core.Models.Sync;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip
{
    public class SyncCumulativePackInboxItemTooltipHandler : IInboxItemTooltipHandler
    {
        private readonly GameManager _manager;
        private readonly RectTransform _tooltipTransform;
        private readonly SyncCumulativePackViewDescription _description;

        // PORTED_RVA: 0x4e27520
        public SyncCumulativePackInboxItemTooltipHandler(GameManager manager, RectTransform tooltipTransform, SyncCumulativePackInboxItemControllerDataProvider dataProvider)
        {
            _manager = manager;
            _tooltipTransform = tooltipTransform;
            _description = _manager.References.SyncCumulativePackViewDescriptions[dataProvider.Pack.Description.Id];
        }

        // PORTED_RVA: 0x4e27a7c
        public void ShowTooltip()
        {
            _manager.ModelView.TooltipModelView.ShowTooltip(_description.Name, _description.Description, _tooltipTransform.position, Vector3.zero);
        }

        // PORTED_RVA: 0x4e27b44
        public void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }
    }
}
