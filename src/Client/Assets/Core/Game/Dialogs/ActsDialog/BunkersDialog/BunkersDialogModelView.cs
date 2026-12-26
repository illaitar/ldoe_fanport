// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.BunkersDialogModelView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog
{
    public class BunkersDialogModelView
    {
        // PORTED_RVA: 0x52efa84
        // PORTED_RVA: 0x52efd80
        public event Action ForceViewUpdate;

        // PORTED_RVA: 0x52f5e6c
        // PORTED_RVA: 0x52f5f08
        public event Action RewardsUnlocked;

        // PORTED_RVA: 0x52efb20
        // PORTED_RVA: 0x52efe1c
        public event Action UnpackDialogHidden;

        // PORTED_RVA: 0x52ef9d4
        // PORTED_RVA: 0x52efcd0
        public event Action<IList<int>, IList<int>> OnLevelUp;

        // PORTED_RVA: 0x52f37b0
        public void CallRewardsUnlocked()
        {
            RewardsUnlocked?.Invoke();
        }

        // PORTED_RVA: 0x52f5fa4
        public void CallForceViewUpdate()
        {
            ForceViewUpdate?.Invoke();
        }

        // PORTED_RVA: 0x52f5fc0
        public void CallUnpackDialogHidden()
        {
            UnpackDialogHidden?.Invoke();
        }

        // PORTED_RVA: 0x52f4b38
        public void CallLevelUp(IList<int> addedCards, IList<int> nextCards)
        {
            OnLevelUp?.Invoke(addedCards, nextCards);
        }

        // PORTED_RVA: 0x52f5fdc
        public BunkersDialogModelView()
        {
        }
    }
}
