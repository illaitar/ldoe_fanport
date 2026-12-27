// PORTED_CLASS: Assets.Core.Game.Dialogs.GenesisReputation.Controllers.GenesisRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.GenesisReputation.Containers;
using Assets.Core.Manager.ModelViews;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.GenesisReputation.Controllers
{
    public class GenesisRewardController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private GenesisRewardContainer _container;
        private bool _isToolTipOpen;
        private string _toolTipCaption;
        private string _toolTipDescription;
        private TooltipModelView _tooltipModelView;

        // PORTED_RVA: 0x5174f78
        public void Init(TooltipModelView tooltipModelView)
        {
            _tooltipModelView = tooltipModelView;
        }

        // PORTED_RVA: 0x5174ddc
        public void SetReward(Sprite sprite, string caption, string description)
        {
            _toolTipCaption = caption;
            _toolTipDescription = description;
            _container.RewardImage.sprite = sprite;
        }

        // PORTED_RVA: 0x5174f80
        public void OnPointerDown(PointerEventData eventData)
        {
            ShowTooltip();
        }

        // PORTED_RVA: 0x51750a0
        public void OnPointerUp(PointerEventData eventData)
        {
            HideTooltip();
        }

        // PORTED_RVA: 0x5174f84
        private void ShowTooltip()
        {
            _tooltipModelView.ShowTooltip(
                _toolTipCaption,
                _toolTipDescription,
                _container.RectForToolTip.position,
                _container.RectForToolTip.rect.width * 0.5f * Vector3.right);
            _isToolTipOpen = true;
        }

        // PORTED_RVA: 0x51750a4
        private void HideTooltip()
        {
            _tooltipModelView.HideTooltip();
            _isToolTipOpen = false;
        }

        // PORTED_RVA: 0x51750cc
        public override void Dispose()
        {
            if (_isToolTipOpen)
            {
                HideTooltip();
            }
        }

        // PORTED_RVA: 0x51750dc
        public GenesisRewardController()
        {
        }
    }
}
