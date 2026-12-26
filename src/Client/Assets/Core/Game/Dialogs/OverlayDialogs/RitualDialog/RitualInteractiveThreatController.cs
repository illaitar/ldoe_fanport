// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.RitualInteractiveThreatController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public sealed class RitualInteractiveThreatController : BaseInteractiveDialogItem, IRitualInteractiveItem, IInteractiveDialogItem
    {
        [SerializeField]
        private StateGroup _threatGroup;

        private bool _isInteractable;

        // PORTED_RVA: 0x4f40920
        public void SetInteractable(bool isAvailable)
        {
            _isInteractable = isAvailable;
        }

        // PORTED_RVA: 0x4f40928
        public void SetEmptyItem()
        {
            _threatGroup.State = 2;
            Dispose();
        }

        // PORTED_RVA: 0x4f40958
        protected override void OnInit(params object[] args)
        {
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
        }

        // PORTED_RVA: 0x4f40974
        protected override bool IsCallClicked()
        {
            return _isInteractable && !string.IsNullOrEmpty(Id);
        }

        // PORTED_RVA: 0x4f4099c
        protected override void OnItemSelected(bool isSelected)
        {
            _threatGroup.State = string.IsNullOrEmpty(Id) ? 2 : (isSelected ? 0 : 1);
        }

        // PORTED_RVA: 0x4f409f4
        protected override void InnerOnPointerDown()
        {
        }

        // PORTED_RVA: 0x4f409f8
        protected override void InnerOnPointerUp()
        {
        }

        // PORTED_RVA: 0x4f409fc
        protected override void InnerOnPointerClick()
        {
        }

        // PORTED_RVA: 0x4f40a00
        protected override void InnerDispose()
        {
            gameObject.SetSafeActive(false);
            _isInteractable = false;
        }

        // PORTED_RVA: 0x4f40a28
        public RitualInteractiveThreatController()
        {
        }
    }
}
