// PORTED_CLASS: Assets.Core.Game.Dialogs.BirthdayWindow.BirthdayDialogModelView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;

namespace Assets.Core.Game.Dialogs.BirthdayWindow
{
    public sealed class BirthdayDialogModelView
    {
        public event Action OpenButtonClicked;
        public event Action SkinDialogHidden;
        public event Action ItemsReset;
        public event Action RerollButtonClicked;
        public event Action ShuffleAnimationEnded;
        public event Action TimerReset;
        public event Action<BirthdayDialogCard> OnItemClicked;
        public event Action FirstStageAnimationEnded;
        public event Action RerollAnimationEnded;
        public event Action<BirthdayDialogCard> RefreshedItemsHalfAnimated;

        // PORTED_RVA: 0x529e760
        public void CallOpenButtonClicked()
        {
            OpenButtonClicked?.Invoke();
        }

        // PORTED_RVA: 0x529e600
        public void CallRerollButtonClicked()
        {
            RerollButtonClicked?.Invoke();
        }

        // PORTED_RVA: 0x5298cdc
        public void CallItemClicked(BirthdayDialogCard item)
        {
            OnItemClicked?.Invoke(item);
        }

        // PORTED_RVA: 0x529e348
        public void CallResetTimer()
        {
            TimerReset?.Invoke();
        }

        // PORTED_RVA: 0x5298708
        public void CallShuffleAnimationEnded()
        {
            ShuffleAnimationEnded?.Invoke();
        }

        // PORTED_RVA: 0x52a34ac
        public void CallItemsReset()
        {
            ItemsReset?.Invoke();
        }

        // PORTED_RVA: 0x52a5194
        public void CallSkinDialogHidden()
        {
            SkinDialogHidden?.Invoke();
        }

        // PORTED_RVA: 0x5298f10
        public void CallFirstStageAnimationEnded()
        {
            FirstStageAnimationEnded?.Invoke();
        }

        // PORTED_RVA: 0x52986c0
        public void CallRerollAnimationEnded()
        {
            RerollAnimationEnded?.Invoke();
        }

        // PORTED_RVA: 0x5298530
        public void CallRefreshedItemsHalfAnimated(BirthdayDialogCard card)
        {
            RefreshedItemsHalfAnimated?.Invoke(card);
        }

        // PORTED_RVA: 0x529f470
        public BirthdayDialogModelView()
        {
        }
    }
}
