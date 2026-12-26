// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.WarningMessageDialog.WarningMessageDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Any.Tween;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.WarningMessageDialog
{
    public sealed class WarningMessageDialog : ModalDialogController
    {
        [SerializeField]
        private WarningMessageDialogContainer _container;

        // PORTED_RVA: 0x4f27bd4
        protected override void OnShow()
        {
            string term = _description.Params.GetString("term", string.Empty);
            string warningState = _description.Params.GetString("warning_state", string.Empty);
            WarningMessageDialogContainer.WarningState state = warningState switch
            {
                "error" => WarningMessageDialogContainer.WarningState.Error,
                "warning" => WarningMessageDialogContainer.WarningState.Warning,
                "info" => WarningMessageDialogContainer.WarningState.Info,
                _ => throw new ArgumentOutOfRangeException(),
            };
            _container.SetMessage(term, state);
            _container.PlayAnimation(OnAnimationFinished);
        }

        // PORTED_RVA: 0x4f27eb4
        private void OnAnimationFinished(TweenAnimation _)
        {
            Hide();
        }

        // PORTED_RVA: 0x4f27ebc
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f27ec4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f27f58
        public WarningMessageDialog()
        {
        }
    }
}
