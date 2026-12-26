// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BaseTutorialSubDialogView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class BaseTutorialSubDialogView : MonoBehaviour, ITutorialSubDialogView
    {
        // PORTED_RVA: 0x4f1c2f4
        // PORTED_RVA: 0x4f1c2fc
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x4f1c304
        // PORTED_RVA: 0x4f1c30c
        [field: SerializeField]
        public Localize SubTitle { get; private set; }

        // PORTED_RVA: 0x4f1c314
        // PORTED_RVA: 0x4f1c31c
        [field: SerializeField]
        public Localize BottomTip { get; private set; }

        // PORTED_RVA: 0x4f1c324
        // PORTED_RVA: 0x4f1c32c
        [field: SerializeField]
        public StateRectTransform BottomTipState { get; private set; }

        // PORTED_RVA: 0x4f1c334
        public virtual void UpdatePage(GameManager manager, ITutorialSubDialogPageDescription page)
        {
            UpdateSubtitle(page);
            UpdateBottomTip(page);
        }

        // PORTED_RVA: 0x4f1c4c4
        private void UpdateBottomTip(ITutorialSubDialogPageDescription page)
        {
            bool isEmpty = string.IsNullOrEmpty(page.BottomTip);
            BottomTip.gameObject.SetSafeActive(!isEmpty);
            BottomTipState.State = !isEmpty ? 1 : 0;
            if (!isEmpty)
            {
                BottomTip.SetTerm(page.BottomTip);
            }
        }

        // PORTED_RVA: 0x4f1c360
        private void UpdateSubtitle(ITutorialSubDialogPageDescription page)
        {
            bool isEmpty = string.IsNullOrEmpty(page.Subtitle);
            SubTitle.gameObject.SetSafeActive(!isEmpty);
            if (!isEmpty)
            {
                SubTitle.SetTerm(page.Subtitle);
            }
        }

        // PORTED_RVA: 0x4f1c640
        public BaseTutorialSubDialogView()
        {
        }
    }
}
