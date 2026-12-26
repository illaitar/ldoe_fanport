// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.RitualInteractiveRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.CellsControllers;
using Assets.Core.Game.Dialogs.Midseasons.CellsControllers;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    [RequireComponent(typeof(RitualCellRewardItemContainer))]
    public sealed class RitualInteractiveRewardController : BaseCellRewardItem<RitualCellRewardItemContainer>, IRitualInteractiveItem, IInteractiveDialogItem
    {
        private bool _interactable;

        // PORTED_RVA: 0x4f4084c
        protected override void OnItemSelected(bool selected)
        {
            _container.SelectedState.State = selected ? 1 : 0;
        }

        // PORTED_RVA: 0x4f40878
        protected override bool IsCallClicked()
        {
            return _interactable;
        }

        // PORTED_RVA: 0x4f40880
        public void SetInteractable(bool isAvailable)
        {
            _interactable = isAvailable;
        }

        // PORTED_RVA: 0x4f40888
        protected override void InnerDispose()
        {
            base.InnerDispose();
            _interactable = false;
        }

        // PORTED_RVA: 0x4f408d8
        public RitualInteractiveRewardController()
        {
        }
    }
}
