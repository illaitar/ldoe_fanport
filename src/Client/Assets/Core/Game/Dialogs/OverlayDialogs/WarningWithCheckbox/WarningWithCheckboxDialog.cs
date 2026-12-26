// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.WarningWithCheckbox.WarningWithCheckboxDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.WarningWithCheckbox
{
    public sealed class WarningWithCheckboxDialog : YesNowNotifyDialog
    {
        [SerializeField]
        private WarningWithCheckboxDialogContainer _container;

        // PORTED_RVA: 0x4f26ecc
        // PORTED_RVA: 0x4f26ed4
        private WarningWithCheckboxDialogDescription DialogDescription { get; set; }

        // PORTED_RVA: 0x4f26edc
        protected override void OnShow()
        {
            base.OnShow();
            DialogDescription = GetDescription();
            _container.SetTitle(DialogDescription.TitleTerm);
            _container.SetDescription(DialogDescription.DescriptionTerm);
            _container.SetCheckboxLabel(DialogDescription.DontNotifyLabelTerm);
            _container.SetOkButtonLabel(DialogDescription.OkButtonLabelTerm);
            Attach();
        }

        // PORTED_RVA: 0x4f26f80
        private WarningWithCheckboxDialogDescription GetDescription()
        {
            string key = GetParam<string>("description");
            IDictionary<string, object> node = !string.IsNullOrEmpty(key) && _description.Params.ContainsKey(key)
                ? _description.Params.GetNode(key)
                : _description.Params.GetNode("default");
            return new WarningWithCheckboxDialogDescription(node);
        }

        // PORTED_RVA: 0x4f27580
        public async IAwaiter<(bool, bool)> WaitAnswerWithAdditionalResult()
        {
            bool answer = await WaitAnswer();
            return (answer, _container.IsCheckboxActive);
        }

        // PORTED_RVA: 0x4f27648
        protected override void OnHide()
        {
            base.OnHide();
            Detach();
        }

        // PORTED_RVA: 0x4f27390
        private void Attach()
        {
            _container.CheckboxButton.onClick.AddListener(OnCheckboxButtonClicked);
        }

        // PORTED_RVA: 0x4f276fc
        private void OnCheckboxButtonClicked()
        {
            _container.ToggleCheckboxActive();
        }

        // PORTED_RVA: 0x4f27664
        private void Detach()
        {
            _container.CheckboxButton.onClick.RemoveListener(OnCheckboxButtonClicked);
        }

        // PORTED_RVA: 0x4f27744
        protected override void OnDispose()
        {
            base.OnDispose();
            Detach();
        }

        // PORTED_RVA: 0x4f27760
        public WarningWithCheckboxDialog()
        {
        }
    }
}
