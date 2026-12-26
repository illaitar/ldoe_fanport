// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.WarningMessageDialog.WarningMessageDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.WarningMessageDialog
{
    public sealed class WarningMessageDialogContainer : MonoBehaviour
    {
        public enum WarningState
        {
            Error = 0,
            Warning = 1,
            Info = 2,
        }

        [SerializeField]
        private CustomText _message;

        [SerializeField]
        private StateElementBase _warningState;

        [SerializeField]
        private AlphaAnimation _animation;

        // PORTED_RVA: 0x4f27da8
        public void SetMessage(string term, WarningState state)
        {
            _message.text = LocalizationManager.GetTermTranslation(term, true);
            _warningState.State = (int)state;
        }

        // PORTED_RVA: 0x4f27e68
        public void PlayAnimation(Action<TweenAnimation> finishedCallback)
        {
            _animation.Play();
            _animation.AddOnFinish(finishedCallback);
        }

        // PORTED_RVA: 0x4f27f60
        public WarningMessageDialogContainer()
        {
        }
    }
}
