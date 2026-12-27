// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.PauseMenuConfirmModalDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.Dialogs.PcVersion.Descriptions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class PauseMenuConfirmModalDialogController : ModalDialogController
    {
        [SerializeField]
        private CustomText _titleText;
        [SerializeField]
        private CustomText _mainDescriptionText;
        [SerializeField]
        private CustomText _cancelButtonText;
        [SerializeField]
        private CustomText _confirmButtonText;
        private PauseMenuConfirmModalDialogDescription _description;
        private Action _onConfirmAction;

        // PORTED_RVA: 0x4efffd8
        public void Setup(PauseMenuConfirmModalDialogDescription description, Action onConfirmAction)
        {
            _description = description;
            _onConfirmAction = onConfirmAction;
            Localize();
        }

        // PORTED_RVA: 0x4f0001c
        protected override void Localize()
        {
            _titleText.text = LocalizationManager.GetTermTranslation(_description.TitleDescription);
            _mainDescriptionText.text = LocalizationManager.GetTermTranslation(_description.MainDescription);
            _cancelButtonText.text = LocalizationManager.GetTermTranslation(_description.CancelButtonDescription);
            _confirmButtonText.text = LocalizationManager.GetTermTranslation(_description.ConfirmButtonDescription);
        }

        // PORTED_RVA: 0x4f00198
        protected override void OnConfirmButtonClick()
        {
            base.OnConfirmButtonClick();
            _onConfirmAction?.Invoke();
        }

        // PORTED_RVA: 0x4f001cc
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f001d4
        protected override void OnDispose()
        {
            _onConfirmAction = null;
        }

        // PORTED_RVA: 0x4f001e0
        protected override IAwaiter<ValueTuple<bool, object>> GetResult()
        {
            return CompletedAwaiter.Default<ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x4f00274
        public PauseMenuConfirmModalDialogController()
        {
        }
    }
}
