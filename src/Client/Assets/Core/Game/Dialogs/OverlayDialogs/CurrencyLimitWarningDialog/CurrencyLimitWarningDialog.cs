// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog.CurrencyLimitWarningDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog.Descriptions;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog
{
    public sealed class CurrencyLimitWarningDialog : YesNowNotifyDialog
    {
        [SerializeField]
        private CurrencyLimitWarningDialogContainer _container;

        // PORTED_RVA: 0x4fa20d0
        // PORTED_RVA: 0x4fa20d8
        public CurrencyLimitWarningDialogDescription Description { get; private set; }

        // PORTED_RVA: 0x4fa20e0
        protected override void OnInit()
        {
            base.OnInit();
            Description = new CurrencyLimitWarningDialogDescription(_manager.References.OverlayDialogs["currency_limit_warning"].Params);
        }

        // PORTED_RVA: 0x4fa2364
        protected override void OnShow()
        {
            base.OnShow();
            string resourceId = GetParam<string>("resource_id");
            double amount = GetParam<double>("amount");
            bool probably = GetParam<bool>("probably");
            bool dontNotifyAvailable = GetParam<bool>("dont_notify_available");
            int? customSortingOrder = GetParam<int?>("custom_sorting_order");

            ResourceViewDescription resourceView = _manager.References.ResourceViewDescriptions[resourceId];
            _container.SetTitle(Description.TitleTerm);
            if (customSortingOrder.HasValue)
            {
                _container.SetSortingOrder(customSortingOrder.Value);
            }

            _container.SetLostResource(
                (probably ? Description.ProbablyLostResourceLabelTerm : Description.LostResourceLabelTerm, amount),
                (Description.LostResourceDescriptionTerm, resourceView.Name));
            _container.LostResourceRewardCell.Dispose();
            _container.LostResourceRewardCell.Init(_manager, resourceView.AsSingleRewardInfo());
            _container.LostResourceRewardCell.Draw();
            _container.SetCheckboxVisible(!dontNotifyAvailable);
            _container.SetCheckboxLabel(Description.DontNotifyLabelTerm);
            Attach();
        }

        // PORTED_RVA: 0x4fa0cb0
        public async IAwaiter<(bool, bool)> WaitAnswerWithAdditionalResult()
        {
            bool answer = await WaitAnswer();
            return (answer, _container.IsCheckboxActive);
        }

        // PORTED_RVA: 0x4fa2a9c
        protected override void OnHide()
        {
            base.OnHide();
            Detach();
        }

        // PORTED_RVA: 0x4fa2a04
        private void Attach()
        {
            _container.CheckboxButton.onClick.AddListener(OnCheckboxButtonClicked);
        }

        // PORTED_RVA: 0x4fa2b50
        private void OnCheckboxButtonClicked()
        {
            _container.ToggleCheckboxActive();
        }

        // PORTED_RVA: 0x4fa2ab8
        private void Detach()
        {
            _container.CheckboxButton.onClick.RemoveListener(OnCheckboxButtonClicked);
        }

        // PORTED_RVA: 0x4fa2b98
        protected override void OnDispose()
        {
            base.OnDispose();
            Detach();
            _container.LostResourceRewardCell.Dispose();
        }

        // PORTED_RVA: 0x4fa2bd4
        public CurrencyLimitWarningDialog()
        {
        }
    }
}
