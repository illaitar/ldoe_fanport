// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip.SyncRewardsBoxesTooltipHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;
using Assets.Core.Models.Sync;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip
{
    public class SyncRewardsBoxesTooltipHandler : IInboxItemTooltipHandler
    {
        private readonly GameManager _manager;
        private readonly RectTransform _tooltipTransform;
        private readonly string _boxesDescriptionId;

        // PORTED_RVA: 0x4e273b4
        public SyncRewardsBoxesTooltipHandler(GameManager manager, RectTransform tooltipTransform, SyncRewardsBoxesControllerDataProvider dataProvider)
        {
            _manager = manager;
            _tooltipTransform = tooltipTransform;
            _boxesDescriptionId = dataProvider.Model.Description.Id;
        }

        // PORTED_RVA: 0x4e27f04
        public void ShowTooltip()
        {
            SyncRewardsBoxesViewDescription viewDescription = _manager.References.SyncRewardsBoxesViewDescriptions[_boxesDescriptionId];
            _manager.ModelView.TooltipModelView.ShowTooltip(viewDescription.Name, viewDescription.Description, _tooltipTransform.position, Vector3.zero);
        }

        // PORTED_RVA: 0x4e28020
        public void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }
    }
}
