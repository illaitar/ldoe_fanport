// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.CellsControllers.BaseCellRewardItem`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons.CellsControllers
{
    public abstract class BaseCellRewardItem<TContainer> : BaseInteractiveDialogItem where TContainer : CellRewardItemContainer
    {
        [SerializeField]
        protected TContainer _container;
        private IRewardCellView _cellView;

        // PORTED_RVA: 0x7bff8c0
        protected override void OnInit(params object[] args)
        {
            _cellView?.Clear();
            _cellView = BaseRewardCellView<TContainer>.BuildRewardCellView(_manager, _container, args);
            _cellView.Draw();
        }

        // PORTED_RVA: 0x7bffa0c
        protected override void InnerOnPointerDown()
        {
            if (_isInited && _cellView is ITooltipListener tooltipListener)
            {
                tooltipListener.ShowTooltip();
            }
        }

        // PORTED_RVA: 0x7bffad0
        protected override void InnerOnPointerUp()
        {
            if (_isInited && _cellView is ITooltipListener tooltipListener)
            {
                tooltipListener.HideTooltip();
            }
        }

        // PORTED_RVA: 0x7bffb98
        protected override bool IsCallClicked()
        {
            return false;
        }

        // PORTED_RVA: 0x7bffba0
        protected override void OnItemSelected(bool isSelected)
        {
        }

        // PORTED_RVA: 0x7bffba4
        protected override void InnerOnPointerClick()
        {
        }

        // PORTED_RVA: 0x7bffba8
        protected override void InnerDispose()
        {
            _cellView?.Clear();
            _container.gameObject.SetSafeActive(false);
        }

        // PORTED_RVA: 0x7bffc50
        public void Show()
        {
            _container.gameObject.SetSafeActive(true);
        }

        // PORTED_RVA: 0x7bffc78
        public void Hide()
        {
            _container.gameObject.SetSafeActive(false);
        }

        // PORTED_RVA: 0x7bffca0
        protected BaseCellRewardItem()
        {
        }
    }
}
