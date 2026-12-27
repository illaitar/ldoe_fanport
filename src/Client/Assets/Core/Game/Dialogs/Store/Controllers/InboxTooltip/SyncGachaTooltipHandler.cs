// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip.SyncGachaTooltipHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;
using Models.Model.Gacha;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Store.Controllers.InboxTooltip
{
    public class SyncGachaTooltipHandler : IInboxItemTooltipHandler
    {
        private readonly GameManager _manager;
        private readonly RectTransform _tooltipTransform;
        private readonly IGachaDescription _gachaDescription;

        // PORTED_RVA: 0x4e272bc
        public SyncGachaTooltipHandler(GameManager manager, RectTransform tooltipTransform, SyncGachaInboxItemControllerDataProvider dataProvider)
        {
            _manager = manager;
            _tooltipTransform = tooltipTransform;
            _gachaDescription = dataProvider.Gacha.Description;
        }

        // PORTED_RVA: 0x4e27b70
        public void ShowTooltip()
        {
            _manager.ModelView.TooltipModelView.ShowGachaTooltip(_gachaDescription, _tooltipTransform.position, Vector3.zero, true);
        }

        // PORTED_RVA: 0x4e27c28
        public void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }
    }
}
