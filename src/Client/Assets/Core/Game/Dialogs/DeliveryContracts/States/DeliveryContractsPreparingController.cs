// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.States.DeliveryContractsPreparingController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Resources;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.DeliveryContracts.States
{
    public class DeliveryContractsPreparingController : DeliveryContractsDialogStateBase
    {
        private DeliveryContractCurrentPrepareController _currentContract;
        private IRequirementObserver _startRequirementObserver;

        // PORTED_RVA: 0x51fe1d0
        public DeliveryContractsPreparingController(GameManager manager, DeliveryContractsDialogContainer container, DeliveryViewDescription viewDescription, DeliveryContractsViewModel viewModel)
            : base(manager, container, viewDescription, viewModel)
        {
        }

        // PORTED_RVA: 0x5204774
        protected override void OnInit()
        {
            UpdateInsuranceButtonAmount();
        }

        // PORTED_RVA: 0x5204958
        private void UpdatePackingPanelDescription()
        {
            _container.PackinngPanelDescription.SetTerm(_viewDescription.PackingPanelDescriptionTerm);
        }

        // PORTED_RVA: 0x5204778
        private void UpdateInsuranceButtonAmount()
        {
            int amount = (int)_viewModel.GetInsuranceAction().SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            _container.InsuranceButtonAmount.text = amount == 0 ? string.Empty : amount.ToString();
        }

        // PORTED_RVA: 0x5204988
        protected override void OnActivate()
        {
            DeliveryContractViewDescription contract = _viewDescription.Contracts[_viewModel.CurrentContract];
            _currentContract = new DeliveryContractCurrentPrepareController(_manager, _viewModel, contract, _container.CurrentItem);
            _currentContract.Init();
            _startRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(contract.StartRequirement.Type, _manager.Player, contract.StartRequirement);
            UpdateInsuranceButtonAmount();
            UpdatePackingPanelDescription();
            UpdateReputationLevel();
            for (int i = 0; i < _viewDescription.CargoSlots.Count; i++)
            {
                _container.CargoSlots[i].Init(_manager, _viewModel, _viewDescription.CargoSlots[i], _viewDescription.CargoBox[contract.CargoAssociations[i]]);
            }
            ManageAdditionalRewardVisibility();
            UpdateStartButton();
            bool insuranceIsAvailable = InsuranceIsAvailable();
            UpdateInsuranceButtonAvailability(insuranceIsAvailable && _viewModel.CanStart());
            UpdateInsuranceText(insuranceIsAvailable);
        }

        // PORTED_RVA: 0x5204d6c
        private void UpdateReputationLevel()
        {
            IExperienceResource reputation = _manager.Player.Resources.Get<IExperienceResource>(_viewDescription.ReputationResourceId);
            string format = LocalizationManager.GetTermTranslation(_viewDescription.ReputationLevelTerm, true) ?? string.Empty;
            _container.ReputationLevelLabel.text = string.Format(format, reputation.CurrentLevelIndex + 1);
        }

        // PORTED_RVA: 0x5204f90
        private void ManageAdditionalRewardVisibility()
        {
            _container.CurrentItem.RewardsQuantityGroup.State = _viewDescription.Contracts[_viewModel.CurrentContract].AdditionalRewardAmountLabel != 0 ? 1 : 0;
        }

        // PORTED_RVA: 0x52051b0
        protected override void OnDeactivate()
        {
            _currentContract.Dispose();
            foreach (DeliveryContractCargoSlotController slot in _container.CargoSlots)
            {
                slot.Dispose();
            }
        }

        // PORTED_RVA: 0x520502c
        private void UpdateStartButton()
        {
            _container.StartButton.interactable = _viewModel.CanStart() && _viewModel.CheckStartRequirement();
        }

        // PORTED_RVA: 0x5205088
        private bool InsuranceIsAvailable()
        {
            return _viewModel.GetInsuranceAction().CheckRequirement(_manager.Player);
        }

        // PORTED_RVA: 0x5205158
        private void UpdateInsuranceButtonAvailability(bool insuranceIsAvailable)
        {
            _container.InsuranceButton.interactable = insuranceIsAvailable;
        }

        // PORTED_RVA: 0x5205180
        private void UpdateInsuranceText(bool insuranceIsAvailable)
        {
            _container.InsuranceTextState.State = !insuranceIsAvailable ? 1 : 0;
        }

        // PORTED_RVA: 0x520522c
        private void OnStartButtonClick()
        {
            _viewModel.StartDelivery();
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
        }

        // PORTED_RVA: 0x5205294
        private void OnInsuranceButtonClick()
        {
            ISyncPriceAction action = _viewModel.GetInsuranceAction();
            if (action.SyncPrice.CheckPriceIsFree(_manager.Player))
            {
                OnConfirmDonate(true, action);
                return;
            }
            ConfirmDonateDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
            dialog.SetText(_viewDescription.ConfirmPaymentDialogContentViewId, action.SyncPrice.GetAmount(_manager.Player, _manager.Player.Context.Arguments).ToString());
            dialog.SetResource(action.SyncPrice.ResourceId);
            dialog.AddOnConfirm(result => OnConfirmDonate(result, action));
            dialog.Show();
        }

        // PORTED_RVA: 0x5205700
        private void OnConfirmDonate(bool result, ISyncPriceAction action)
        {
            if (!result)
            {
                return;
            }
            if (!action.Check(_manager.Player))
            {
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", new Dictionary<string, object>
                {
                    { "category", "money" }
                });
                return;
            }
            if (!_manager.Player.ServerCommandModel.IsEmpty)
            {
                return;
            }
            UpdateInsuranceButtonAvailability(false);
            _manager.SoundManager.PlaySound("audio_sounds_season12_genesis_token");
            double amountDouble = action.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            int insuranceAmount = double.IsPositiveInfinity(amountDouble) ? int.MinValue : (int)amountDouble;
            action.Make(action.Id, _manager.Player, () => OnInsuranceServerRequestFinished(insuranceAmount), () => OnInsuranceServerRequestFinished(insuranceAmount));
        }

        // PORTED_RVA: 0x5205c8c
        private void OnInsuranceServerRequestFinished(int insuranceAmount)
        {
            bool insuranceIsAvailable = InsuranceIsAvailable();
            UpdateInsuranceButtonAvailability(insuranceIsAvailable && _viewModel.CanStart());
            UpdateInsuranceText(insuranceIsAvailable);
            DeliveryContractViewDescription contract = _viewDescription.Contracts[_viewModel.CurrentContract];
            ISyncPriceAction action = _viewModel.GetInsuranceAction();
            _manager.AnalyticsManager.CustomTrack(true, true, action.SyncPrice.ResourceId, "deliveries_insurance", contract.Id, insuranceAmount, _viewModel.ViewDescription.AnalyticsCategory);
        }

        // PORTED_RVA: 0x5205ea8
        private void OnUpdateSlots()
        {
            UpdateStartButton();
            UpdateInsuranceButtonAvailability(InsuranceIsAvailable() && _viewModel.CanStart());
        }

        // PORTED_RVA: 0x5205ee8
        protected override void Attach()
        {
            _viewModel.SlotsChanged += OnUpdateSlots;
            if (_startRequirementObserver != null)
            {
                _startRequirementObserver.Attach();
                _startRequirementObserver.Changed += OnStartRequirementChanged;
            }
            _container.StartButton.onClick.AddListener(OnStartButtonClick);
            _container.InsuranceButton.onClick.AddListener(OnInsuranceButtonClick);
        }

        // PORTED_RVA: 0x520615c
        protected override void Detach()
        {
            _viewModel.SlotsChanged -= OnUpdateSlots;
            if (_startRequirementObserver != null)
            {
                _startRequirementObserver.Detach();
                _startRequirementObserver.Changed -= OnStartRequirementChanged;
            }
            _container.StartButton.onClick.RemoveListener(OnStartButtonClick);
            _container.InsuranceButton.onClick.RemoveListener(OnInsuranceButtonClick);
        }

        // PORTED_RVA: 0x52063d0
        private void OnStartRequirementChanged(IRequirementObserver observer)
        {
            UpdateStartButton();
        }

        // PORTED_RVA: 0x52063d4
        protected override void OnDispose()
        {
        }
    }
}
