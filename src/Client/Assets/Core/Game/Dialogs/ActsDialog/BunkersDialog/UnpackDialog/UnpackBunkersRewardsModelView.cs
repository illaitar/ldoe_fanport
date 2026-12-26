// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog.UnpackBunkersRewardsModelView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog
{
    public class UnpackBunkersRewardsModelView
    {
        // PORTED_RVA: 0x52f827c
        // PORTED_RVA: 0x52f8798
        public event Action RewardsHide;

        // PORTED_RVA: 0x52f8cc8
        // PORTED_RVA: 0x52f8e64
        public event Action<bool> EnableStateChange;

        // PORTED_RVA: 0x52f8d64
        // PORTED_RVA: 0x52f8f00
        public event Action CardsOpened;

        // PORTED_RVA: 0x52f8e00
        // PORTED_RVA: 0x52f8f9c
        public event Action CardsClaimed;

        // PORTED_RVA: 0x52f8ffc
        public void CallRewardsHide()
        {
            RewardsHide?.Invoke();
        }

        // PORTED_RVA: 0x52f9018
        public void ChangeLockState(bool state)
        {
            EnableStateChange?.Invoke(state);
        }

        // PORTED_RVA: 0x52f9038
        public void CallCardsOpened()
        {
            CardsOpened?.Invoke();
        }

        // PORTED_RVA: 0x52f9054
        public void CallCardsClaimed()
        {
            CardsClaimed?.Invoke();
        }

        // PORTED_RVA: 0x52f834c
        public UnpackBunkersRewardsModelView()
        {
        }
    }
}
