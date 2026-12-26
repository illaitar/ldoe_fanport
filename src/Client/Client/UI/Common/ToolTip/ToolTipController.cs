// PORTED_CLASS: Client.UI.Common.ToolTip.ToolTipController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager.ModelViews;
using Client.UI.Common.ClickHoldController;
using Client.UI.Common.ToolTip.ToolTipItems;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Client.UI.Common.ToolTip
{
    public class ToolTipController : BaseCoreController
    {
        private readonly TooltipModelView _tooltipModelView;
        private readonly GuiClickController _guiClickController;
        private readonly RectTransform _rectWithItemForToolTip;
        private IToolTipItem _toolTipItem;

        // PORTED_RVA: 0x48ecc60
        public ToolTipController(
            TooltipModelView tooltipModelView,
            GuiClickController guiClickController,
            RectTransform rectWithItemForToolTip,
            SingleRewardInfo rewardInfo = null)
        {
            _tooltipModelView = tooltipModelView;
            _guiClickController = guiClickController;
            _rectWithItemForToolTip = rectWithItemForToolTip;
            if (rewardInfo != null)
            {
                _toolTipItem = new RewardStackToolTipItem(rewardInfo);
            }
        }

        // PORTED_RVA: 0x48ecd74
        public void SetRewardInfo(SingleRewardInfo rewardInfo)
        {
            _toolTipItem = new RewardStackToolTipItem(rewardInfo);
        }

        // PORTED_RVA: 0x48ecdf0
        public void SetSimpleStackInfo(string stackId)
        {
            _toolTipItem = new SimpleStackToolTipItem(stackId);
        }

        // PORTED_RVA: 0x48ece9c
        public void SetResourceInfo(string resourceId)
        {
            _toolTipItem = new ResourceToolTipItem(resourceId);
        }

        // PORTED_RVA: 0x48ecf48
        protected override void OnActivate()
        {
            Attach();
        }

        // PORTED_RVA: 0x48ecf4c
        private void Attach()
        {
            _guiClickController.AddOnTapAction(OnTap);
        }

        // PORTED_RVA: 0x48ecfd8
        private void Detach()
        {
            _guiClickController.RemoveOnTapAction(OnTap);
        }

        // PORTED_RVA: 0x48ed064
        private void OnTap(PointerEventData _, bool pressed)
        {
            if (_toolTipItem == null)
            {
                return;
            }
            if (pressed)
            {
                _toolTipItem.ShowToolTip(
                    _tooltipModelView,
                    _rectWithItemForToolTip.position,
                    Vector3.up * _rectWithItemForToolTip.rect.height * 0.5f);
            }
            else
            {
                _tooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x48ed248
        protected override void OnDeactivate()
        {
            Detach();
            _tooltipModelView.HideTooltip();
        }
    }
}
