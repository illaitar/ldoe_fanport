// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.OkNotifyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class OkNotifyDialog : ModalDialogController
    {
        protected Action<bool> OnOkClick;

        // PORTED_RVA: 0x4f12b7c
        protected override void OnConfirmButtonClick()
        {
            base.OnConfirmButtonClick();
            OnOkClick?.Invoke(true);
            OnOkClick = null;
        }

        // PORTED_RVA: 0x4f14398
        protected override void OnBackgroundButtonClick()
        {
            base.OnBackgroundButtonClick();
            OnOkClick?.Invoke(false);
            OnOkClick = null;
        }

        // PORTED_RVA: 0x4f143d8
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4f143e0
        public void AddOnConfirm(Action<bool> onOkClick)
        {
            OnOkClick += onOkClick;
        }

        // PORTED_RVA: 0x4f14488
        public async IAwaiter<bool> WaitAnswer()
        {
            bool answer = false;
            bool waiting = true;
            AddOnConfirm(result =>
            {
                answer = result;
                waiting = false;
            });
            await AsyncExtensions.WaitForConditionAsync(() => !waiting);
            return answer;
        }

        // PORTED_RVA: 0x4f14554
        public override void Dispose()
        {
            OnOkClick = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4f14578
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f14604
        public OkNotifyDialog()
        {
        }
    }
}
