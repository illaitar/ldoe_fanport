// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.CellsControllers.InteractableCellRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons.CellsControllers
{
    [RequireComponent(typeof(CellRewardItemContainer))]
    public class InteractableCellRewardController : BaseCellRewardItem<CellRewardItemContainer>
    {
        private bool _interactable;

        // PORTED_RVA: 0x4fc54c0
        protected override bool IsCallClicked()
        {
            return _interactable;
        }

        // PORTED_RVA: 0x4fc54c8
        public void SetInteractable(bool isAvailable)
        {
            _interactable = isAvailable;
        }

        // PORTED_RVA: 0x4fc54d0
        protected override void InnerDispose()
        {
            base.InnerDispose();
            _interactable = false;
        }

        // PORTED_RVA: 0x4fc5520
        public InteractableCellRewardController()
        {
        }
    }
}
